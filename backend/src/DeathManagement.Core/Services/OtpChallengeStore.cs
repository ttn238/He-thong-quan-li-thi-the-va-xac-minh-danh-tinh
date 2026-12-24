using System.Collections.Concurrent;
using System.Security.Cryptography;
using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Auth;
using DeathManagement.API.Entities;
using DeathManagement.API.Security;
using DeathManagement.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.API.Services;

/// <summary>
/// Quản lý vòng đời OTP (gửi, kiểm tra giới hạn sai, phát hành TempToken đặt lại mật khẩu / đăng nhập).
/// Dùng ConcurrentDictionary an toàn đa luồng với thời hạn TTL 180 giây cho OTP và 600 giây cho TempToken.
/// </summary>
public static class OtpChallengeStore
{
    public const int OtpExpirySeconds = 180;
    public const int TempTokenExpirySeconds = 600;
    public const int MaxOtpAttempts = 5;

    private sealed class OtpEntry
    {
        public string Code { get; init; } = "";
        public long MaTaiKhoan { get; init; }
        public DateTime ExpiresAtUtc { get; init; }
        public int FailedAttempts { get; set; }
    }

    private sealed record TempTokenEntry(long MaTaiKhoan, DateTime ExpiresAtUtc);

    private static readonly ConcurrentDictionary<long, OtpEntry> OtpByUser = new();
    private static readonly ConcurrentDictionary<string, TempTokenEntry> TempTokens = new(StringComparer.Ordinal);

    public static string IssueOtp(long maTaiKhoan)
    {
        CleanupExpired();
        var otp = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        OtpByUser[maTaiKhoan] = new OtpEntry
        {
            Code = otp,
            MaTaiKhoan = maTaiKhoan,
            ExpiresAtUtc = DateTime.UtcNow.AddSeconds(OtpExpirySeconds),
            FailedAttempts = 0
        };
        return otp;
    }

    public static (bool Valid, string Error) ValidateOtp(long maTaiKhoan, string inputOtp)
    {
        if (!OtpByUser.TryGetValue(maTaiKhoan, out var entry))
            return (false, "Mã OTP chưa được yêu cầu hoặc đã hết hạn. Vui lòng gửi lại mã mới.");

        if (DateTime.UtcNow > entry.ExpiresAtUtc)
        {
            OtpByUser.TryRemove(maTaiKhoan, out _);
            return (false, "Mã OTP đã hết hạn. Vui lòng gửi lại mã mới.");
        }

        if (!CryptographicOperations.FixedTimeEquals(
                System.Text.Encoding.UTF8.GetBytes(entry.Code),
                System.Text.Encoding.UTF8.GetBytes(inputOtp.Trim())))
        {
            entry.FailedAttempts++;
            if (entry.FailedAttempts >= MaxOtpAttempts)
            {
                OtpByUser.TryRemove(maTaiKhoan, out _);
                return (false, "Bạn đã nhập sai mã OTP quá 5 lần. Mã OTP đã bị hủy, vui lòng yêu cầu mã mới.");
            }
            return (false, $"Mã OTP không chính xác (còn {MaxOtpAttempts - entry.FailedAttempts} lần thử).");
        }

        OtpByUser.TryRemove(maTaiKhoan, out _);
        return (true, string.Empty);
    }

    public static string IssueTempToken(long maTaiKhoan)
    {
        CleanupExpired();
        var bytes = RandomNumberGenerator.GetBytes(32);
        var token = Convert.ToBase64String(bytes)
            .Replace('+', '-').Replace('/', '_').TrimEnd('=');
        TempTokens[token] = new TempTokenEntry(maTaiKhoan, DateTime.UtcNow.AddSeconds(TempTokenExpirySeconds));
        return token;
    }

    public static long? ConsumeTempToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;
        if (!TempTokens.TryRemove(token.Trim(), out var entry)) return null;
        if (DateTime.UtcNow > entry.ExpiresAtUtc) return null;
        return entry.MaTaiKhoan;
    }

    public static string MaskPhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) return "09******89";
        var p = phone.Trim();
        if (p.Length <= 4) return new string('*', p.Length);
        return string.Concat(p.AsSpan(0, 2), new string('*', p.Length - 4), p.AsSpan(p.Length - 2));
    }

    private static void CleanupExpired()
    {
        var now = DateTime.UtcNow;
        foreach (var kv in OtpByUser)
        {
            if (kv.Value.ExpiresAtUtc < now)
                OtpByUser.TryRemove(kv.Key, out _);
        }
        foreach (var kv in TempTokens)
        {
            if (kv.Value.ExpiresAtUtc < now)
                TempTokens.TryRemove(kv.Key, out _);
        }
    }
}

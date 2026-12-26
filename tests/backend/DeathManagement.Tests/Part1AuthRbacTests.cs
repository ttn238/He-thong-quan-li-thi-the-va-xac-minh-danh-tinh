using System.Reflection;
using DeathManagement.API.Controllers;
using DeathManagement.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeathManagement.Tests;

public class Part1AuthRbacTests
{
    [Fact]
    public void OtpChallengeStore_IssueAndValidate_SucceedsOnceAndInvalidatesAfterUse()
    {
        const long userId = 990001;
        var otp = OtpChallengeStore.IssueOtp(userId);

        Assert.Equal(6, otp.Length);
        Assert.True(otp.All(char.IsDigit));

        var (ok1, err1) = OtpChallengeStore.ValidateOtp(userId, otp);
        Assert.True(ok1, err1);

        // OTP chỉ dùng một lần
        var (ok2, _) = OtpChallengeStore.ValidateOtp(userId, otp);
        Assert.False(ok2);
    }

    [Fact]
    public void OtpChallengeStore_CancelsAfterFiveWrongAttempts()
    {
        const long userId = 990002;
        var otp = OtpChallengeStore.IssueOtp(userId);
        var wrong = otp == "000000" ? "111111" : "000000";

        for (var i = 0; i < OtpChallengeStore.MaxOtpAttempts; i++)
        {
            var (ok, _) = OtpChallengeStore.ValidateOtp(userId, wrong);
            Assert.False(ok);
        }

        // Sau 5 lần sai, kể cả nhập lại đúng OTP vẫn bị từ chối
        var (okAfterLimit, errAfterLimit) = OtpChallengeStore.ValidateOtp(userId, otp);
        Assert.False(okAfterLimit);
        Assert.Contains("gửi lại mã mới", errAfterLimit);
    }

    [Fact]
    public void OtpChallengeStore_TempToken_IsSingleUseAndMasksPhone()
    {
        var token = OtpChallengeStore.IssueTempToken(990003);
        Assert.False(string.IsNullOrWhiteSpace(token));

        Assert.Equal(990003, OtpChallengeStore.ConsumeTempToken(token));
        Assert.Null(OtpChallengeStore.ConsumeTempToken(token));

        Assert.Equal("09******89", OtpChallengeStore.MaskPhone("0912345689"));
    }

    [Fact]
    public void AuthController_ExposesOtpRequestVerifyAndSetPasswordWithAllowAnonymous()
    {
        var reqMethod = typeof(AuthController).GetMethod(nameof(AuthController.RequestOtp));
        var verMethod = typeof(AuthController).GetMethod(nameof(AuthController.VerifyOtp));
        var setMethod = typeof(AuthController).GetMethod(nameof(AuthController.SetPassword));

        Assert.NotNull(reqMethod);
        Assert.NotNull(verMethod);
        Assert.NotNull(setMethod);

        Assert.Equal("otp/request", reqMethod!.GetCustomAttribute<HttpPostAttribute>()?.Template);
        Assert.Equal("otp/verify", verMethod!.GetCustomAttribute<HttpPostAttribute>()?.Template);
        Assert.Equal("set-password", setMethod!.GetCustomAttribute<HttpPostAttribute>()?.Template);

        Assert.NotNull(reqMethod.GetCustomAttribute<AllowAnonymousAttribute>());
        Assert.NotNull(verMethod.GetCustomAttribute<AllowAnonymousAttribute>());
        Assert.NotNull(setMethod.GetCustomAttribute<AllowAnonymousAttribute>());
    }

    [Fact]
    public void FrmLogin_ForgotPassword_NoLongerShowsPlaceholderMessage()
    {
        var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", ".."));
        var frmLoginPath = Path.Combine(root, "backend", "src", "DeathManagement.WinForms", "Forms", "FrmLogin.cs");
        var code = File.ReadAllText(frmLoginPath);

        Assert.Contains("ShowForgotPasswordDialog()", code);
        Assert.DoesNotContain("lnk.LinkClicked += (_, _) => MessageBox.Show(this, \"Chức năng chưa được cập nhật.\"", code);
    }
}

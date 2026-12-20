using System.Security.Cryptography;
using System.Text;

namespace DeathManagement.API.Security;

/// <summary>
/// Mã hóa AES-256-GCM tại chỗ (Encryption at Rest) cho tệp ảnh nhạy cảm trong thư mục secure/.
/// Định dạng tệp: [4 byte magic "DMSE"] [12 byte nonce] [16 byte tag] [ciphertext].
/// Tương thích ngược: nếu tệp cũ không có header "DMSE", trả về nguyên dữ liệu gốc.
/// </summary>
public static class ImageCrypto
{
    private static readonly byte[] Magic = "DMSE"u8.ToArray();
    private const int NonceSize = 12;
    private const int TagSize = 16;

    private static byte[] DeriveKey()
    {
        var raw = AppRuntime.Config["Storage:EncryptionKey"];
        if (string.IsNullOrWhiteSpace(raw))
            raw = AppRuntime.Config["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(raw))
            raw = "DeathManagement_Default_Storage_Encryption_Key_Change_In_Prod!";

        return SHA256.HashData(Encoding.UTF8.GetBytes(raw));
    }

    public static byte[] Encrypt(byte[] plaintext)
    {
        var key = DeriveKey();
        var nonce = RandomNumberGenerator.GetBytes(NonceSize);
        var ciphertext = new byte[plaintext.Length];
        var tag = new byte[TagSize];

        using var aes = new AesGcm(key, TagSize);
        aes.Encrypt(nonce, plaintext, ciphertext, tag);

        var output = new byte[Magic.Length + NonceSize + TagSize + ciphertext.Length];
        Buffer.BlockCopy(Magic, 0, output, 0, Magic.Length);
        Buffer.BlockCopy(nonce, 0, output, Magic.Length, NonceSize);
        Buffer.BlockCopy(tag, 0, output, Magic.Length + NonceSize, TagSize);
        Buffer.BlockCopy(ciphertext, 0, output, Magic.Length + NonceSize + TagSize, ciphertext.Length);
        return output;
    }

    public static byte[] DecryptIfNeeded(byte[] data)
    {
        if (data.Length < Magic.Length + NonceSize + TagSize)
            return data;

        for (int i = 0; i < Magic.Length; i++)
        {
            if (data[i] != Magic[i])
                return data; // Tệp cũ chưa mã hóa
        }

        var key = DeriveKey();
        var nonce = data.AsSpan(Magic.Length, NonceSize);
        var tag = data.AsSpan(Magic.Length + NonceSize, TagSize);
        var ciphertext = data.AsSpan(Magic.Length + NonceSize + TagSize);
        var plaintext = new byte[ciphertext.Length];

        using var aes = new AesGcm(key, TagSize);
        aes.Decrypt(nonce, ciphertext, tag, plaintext);
        return plaintext;
    }
}


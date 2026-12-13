using DeathManagement.API.Security;

namespace DeathManagement.Tests;

public class ImageCryptoTests
{
    [Fact]
    public void EncryptAndDecrypt_RoundTripsIdenticalBytes()
    {
        var original = new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        var encrypted = ImageCrypto.Encrypt(original);

        Assert.NotEqual(original, encrypted);
        Assert.True(encrypted.Length > original.Length);
        Assert.Equal("DMSE"u8.ToArray(), encrypted[..4]);

        var decrypted = ImageCrypto.DecryptIfNeeded(encrypted);
        Assert.Equal(original, decrypted);
    }

    [Fact]
    public void DecryptIfNeeded_ReturnsLegacyPlaintextUntouched()
    {
        var legacy = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
        var result = ImageCrypto.DecryptIfNeeded(legacy);
        Assert.Equal(legacy, result);
    }
}


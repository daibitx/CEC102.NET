using System.Security.Cryptography;
using System.Text;

namespace CEC102.Core.Security;


public class Cec102Cryptography
{
    private readonly byte[] _key;
    private readonly byte[] _iv;

    public Cec102Cryptography(string dataSecret, string dataSecretIv)
    {
        if (dataSecret.Length != 16)
            throw new ArgumentException("DataSecret 必须为16字节", nameof(dataSecret));
        if (dataSecretIv.Length != 16)
            throw new ArgumentException("DataSecretIv 必须为16字节", nameof(dataSecretIv));

        _key = Encoding.UTF8.GetBytes(dataSecret);
        _iv = Encoding.UTF8.GetBytes(dataSecretIv);
    }


    public string Encrypt(string plainText)
    {
        using var aes = Aes.Create();
        aes.Key = _key;
        aes.IV = _iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var encryptor = aes.CreateEncryptor();
        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
        return Convert.ToBase64String(cipherBytes);
    }


    public string Decrypt(string cipherText)
    {
        using var aes = Aes.Create();
        aes.Key = _key;
        aes.IV = _iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var decryptor = aes.CreateDecryptor();
        var cipherBytes = Convert.FromBase64String(cipherText);
        var plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
        return Encoding.UTF8.GetString(plainBytes);
    }
}

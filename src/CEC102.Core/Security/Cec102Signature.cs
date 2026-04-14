using System.Security.Cryptography;
using System.Text;

namespace CEC102.Core.Security;

public class Cec102Signature
{
    private readonly byte[] _sigSecretBytes;

    public Cec102Signature(string sigSecret)
    {
        _sigSecretBytes = Encoding.UTF8.GetBytes(sigSecret);
    }


    public string Sign(string operatorId, string data, string timestamp, string seq)
    {
        var raw = $"{operatorId}{data}{timestamp}{seq}";
        return ComputeHmacMd5(raw);
    }

    public bool Verify(string operatorId, string data, string timestamp, string seq, string sig)
        => string.Equals(Sign(operatorId, data, timestamp, seq), sig, StringComparison.OrdinalIgnoreCase);


    public string SignResponse(string ret, string msg, string data)
    {
        var raw = $"{ret}{msg}{data}";
        return ComputeHmacMd5(raw);
    }

    private string ComputeHmacMd5(string raw)
    {
        using var hmac = new HMACMD5(_sigSecretBytes);
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return BitConverter.ToString(hash).Replace("-", "").ToUpper();
    }
}

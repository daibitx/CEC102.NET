namespace CEC102.Core;

/// <summary>
/// CEC102 协议配置（我方作为被调用方时使用的密钥）
/// </summary>
public class Cec102Options
{
    /// <summary>我方运营商ID（9字符组织机构代码）</summary>
    public string OperatorID { get; set; } = "";

    /// <summary>我方运营商密钥（对方调用 query_token 时用于验证）</summary>
    public string OperatorSecret { get; set; } = "";

    /// <summary>签名密钥（HMAC-MD5）</summary>
    public string SigSecret { get; set; } = "";

    /// <summary>数据加密密钥（AES-128，16字节）</summary>
    public string DataSecret { get; set; } = "";

    /// <summary>数据加密向量（AES-128，16字节）</summary>
    public string DataSecretIv { get; set; } = "";

    /// <summary>
    /// IP 白名单。为空时不限制；有内容时仅允许名单内 IP 访问。
    /// </summary>
    public List<string> IpWhiteList { get; set; } = new();

    /// <summary>是否验证请求签名（默认 true，测试时可关闭）</summary>
    public bool VerifySignature { get; set; } = true;
}

/// <summary>
/// CEC102 客户端配置
/// </summary>
public class Cec102ClientOptions
{
    /// <summary>我方运营商ID</summary>
    public string OperatorID { get; set; } = "";

    /// <summary>我方运营商密钥</summary>
    public string OperatorSecret { get; set; } = "";

    /// <summary>签名密钥（HMAC-MD5）</summary>
    public string SigSecret { get; set; } = "";

    /// <summary>数据加密密钥（AES-128，16字节）</summary>
    public string DataSecret { get; set; } = "";

    /// <summary>数据加密向量（AES-128，16字节）</summary>
    public string DataSecretIv { get; set; } = "";

    /// <summary>对方接口根地址，如 https://xxx.com/evcs/v1</summary>
    public string BaseUrl { get; set; } = "";
}

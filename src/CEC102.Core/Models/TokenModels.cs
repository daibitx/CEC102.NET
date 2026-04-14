namespace CEC102.Core.Models;

/// <summary>
/// 查询认证凭证请求（第四部分 6.4）
/// </summary>
public class TokenRequest
{
    public string OperatorID { get; set; } = "";
    public string OperatorSecret { get; set; } = "";
}

/// <summary>
/// 查询认证凭证响应
/// </summary>
public class TokenResponse
{
    public string OperatorID { get; set; } = "";
    /// <summary>0:成功 1:失败</summary>
    public int SuccStat { get; set; }
    public string AccessToken { get; set; } = "";
    /// <summary>Token有效期，单位秒</summary>
    public int TokenAvailableTime { get; set; }
    /// <summary>0:无 1:密钥错误 2:运营商ID不存在</summary>
    public int FailReason { get; set; }
}

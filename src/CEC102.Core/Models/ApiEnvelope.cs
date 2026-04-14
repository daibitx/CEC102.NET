namespace CEC102.Core.Models;

/// <summary>
/// 统一请求信封（第四部分 6.4）
/// </summary>
public class ApiRequest
{
    public string OperatorID { get; set; } = "";
    public string Data { get; set; } = "";
    public string TimeStamp { get; set; } = "";
    public string Seq { get; set; } = "";
    public string Sig { get; set; } = "";
}

/// <summary>
/// 统一响应信封
/// </summary>
public class ApiResponse
{
    public string Ret { get; set; } = "0";
    public string Msg { get; set; } = "成功";
    public string Sig { get; set; } = "";
    public string Data { get; set; } = "";
}

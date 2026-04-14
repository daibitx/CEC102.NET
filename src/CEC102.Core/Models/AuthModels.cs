namespace CEC102.Core.Models;

/// <summary>
/// 请求设备认证请求（第三部分 6.9）
/// </summary>
public class EquipAuthRequest
{
    public string EquipmentID { get; set; } = "";
    public string ConnectorID { get; set; } = "";
    /// <summary>充电卡ID（可选，扫码充电时为空）</summary>
    public string? CardID { get; set; }
}

/// <summary>
/// 请求设备认证响应
/// </summary>
public class EquipAuthResponse
{
    public string EquipmentID { get; set; } = "";
    public string ConnectorID { get; set; } = "";
    /// <summary>0:允许 1:不允许</summary>
    public int AuthResult { get; set; }
    /// <summary>0:无 1:设备不存在 2:设备维护 3:设备故障 4:其他</summary>
    public int FailReason { get; set; }
}

namespace CEC102.Core.Models;

// ========================
// 启动充电
// ========================

/// <summary>
/// 请求启动充电（第三部分 6.11）
/// </summary>
public class StartChargeRequest
{
    /// <summary>充电订单号，格式"运营商ID+唯一编号"，27字符</summary>
    public string StartChargeSeq { get; set; } = "";
    public string ConnectorID { get; set; } = "";
}

/// <summary>
/// 请求启动充电响应
/// </summary>
public class StartChargeResponse
{
    public string StartChargeSeq { get; set; } = "";
    public string ConnectorID { get; set; } = "";
    /// <summary>0:执行中 1:启动成功 2:启动失败</summary>
    public int StartChargeSeqStat { get; set; }
    /// <summary>0:无 1:连接器不存在 2:连接器状态不可用 3:其他</summary>
    public int FailReason { get; set; }
}

/// <summary>
/// 推送启动充电结果（notification_start_charge_result）
/// </summary>
public class StartChargeResultNotification
{
    public string StartChargeSeq { get; set; } = "";
    /// <summary>1:启动成功 2:启动失败</summary>
    public int StartChargeSeqStat { get; set; }
    public string ConnectorID { get; set; } = "";
    /// <summary>0:无 1:连接器不存在 2:连接器状态不可用 3:其他</summary>
    public int FailReason { get; set; }
}

/// <summary>
/// 推送启动充电结果响应（ACK）
/// </summary>
public class StartChargeResultAckResponse
{
    public string StartChargeSeq { get; set; } = "";
    /// <summary>0:成功 1:失败</summary>
    public int SuccStat { get; set; }
}

// ========================
// 充电状态
// ========================

/// <summary>
/// 查询充电状态请求（第三部分 6.12）
/// </summary>
public class EquipChargeStatusRequest
{
    public string StartChargeSeq { get; set; } = "";
}

/// <summary>
/// 充电状态信息（query_equip_charge_status 响应 / notification_equip_charge_status 推送内容）
/// </summary>
public class EquipChargeStatusInfo
{
    public string StartChargeSeq { get; set; } = "";
    /// <summary>0:启动中 1:充电中 2:停止充电 3:已完成 4:未知</summary>
    public int StartChargeSeqStat { get; set; }
    public string ConnectorID { get; set; } = "";
    /// <summary>0:离网 1:空闲 2:占用(未充电) 3:占用(充电中) 255:故障</summary>
    public int ConnectorStatus { get; set; }
    public float CurrentA { get; set; }
    public float VoltageA { get; set; }
    /// <summary>荷电状态 0~100</summary>
    public float Soc { get; set; }
    public string StartTime { get; set; } = "";
    public string EndTime { get; set; } = "";
    /// <summary>累计充电量（度）</summary>
    public float TotalPower { get; set; }
    public float ElecMoney { get; set; }
    public float ServiceMoney { get; set; }
    public float TotalMoney { get; set; }
    /// <summary>0:无 1:用户手动停止 2:设备故障 3:欠费 4:其他</summary>
    public int StopReason { get; set; }
}

/// <summary>
/// 推送充电中状态响应（ACK）
/// </summary>
public class ChargeStatusAckResponse
{
    public string StartChargeSeq { get; set; } = "";
    /// <summary>0:成功 1:失败</summary>
    public int SuccStat { get; set; }
}

// ========================
// 停止充电
// ========================

/// <summary>
/// 请求停止充电（第三部分 6.13）
/// </summary>
public class StopChargeRequest
{
    public string StartChargeSeq { get; set; } = "";
}

/// <summary>
/// 请求停止充电响应
/// </summary>
public class StopChargeResponse
{
    public string StartChargeSeq { get; set; } = "";
    public string ConnectorID { get; set; } = "";
    /// <summary>0:成功 1:失败</summary>
    public int SuccStat { get; set; }
    /// <summary>0:无 1:订单不存在 2:连接器不可操作 3:其他</summary>
    public int FailReason { get; set; }
}

/// <summary>
/// 推送停止充电结果（notification_stop_charge_result）
/// </summary>
public class StopChargeResultNotification
{
    public string StartChargeSeq { get; set; } = "";
    public string ConnectorID { get; set; } = "";
    /// <summary>0:停止成功 1:停止失败</summary>
    public int SuccStat { get; set; }
    /// <summary>0:无 1:订单不存在 2:其他</summary>
    public int FailReason { get; set; }
}

/// <summary>
/// 推送停止充电结果响应（ACK）
/// </summary>
public class StopChargeResultAckResponse
{
    public string StartChargeSeq { get; set; } = "";
    /// <summary>0:成功 1:失败</summary>
    public int SuccStat { get; set; }
}

// ========================
// 充电订单
// ========================

/// <summary>
/// 推送充电订单信息（notification_charge_order_info）
/// </summary>
public class ChargeOrderNotification
{
    public string StartChargeSeq { get; set; } = "";
    public string ConnectorID { get; set; } = "";
    public string StartTime { get; set; } = "";
    public string EndTime { get; set; } = "";
    public float TotalPower { get; set; }
    public float TotalElecMoney { get; set; }
    public float TotalServiceMoney { get; set; }
    public float TotalMoney { get; set; }
    /// <summary>0:无 1:用户手动停止 2:设备故障 3:欠费 4:其他</summary>
    public int StopReason { get; set; }
}

/// <summary>
/// 推送充电订单响应（ACK）
/// </summary>
public class ChargeOrderAckResponse
{
    public string StartChargeSeq { get; set; } = "";
    public string ConnectorID { get; set; } = "";
    /// <summary>0:确认 1:不确认</summary>
    public int ConfirmResult { get; set; }
}

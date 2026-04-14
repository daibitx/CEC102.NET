namespace CEC102.Core.Models;

/// <summary>
/// 请求降地锁（query_unLock_parking_lock）
/// </summary>
public class UnlockParkingLockRequest
{
    public string ConnectorID { get; set; } = "";
    public string StartChargeSeq { get; set; } = "";
}

/// <summary>
/// 请求降地锁响应
/// </summary>
public class UnlockParkingLockResponse
{
    public string ConnectorID { get; set; } = "";
    /// <summary>0:成功 1:失败</summary>
    public int SuccStat { get; set; }
    /// <summary>0:无 1:连接器不存在 2:地锁已降 3:其他</summary>
    public int FailReason { get; set; }
}

/// <summary>
/// 地锁状态变更推送（notification_parkingLock_status）
/// </summary>
public class ParkingLockStatusNotification
{
    public string ConnectorID { get; set; } = "";
    /// <summary>10:已解锁 50:已上锁</summary>
    public int LockStatus { get; set; }
    /// <summary>1:用户操作 2:设备上报</summary>
    public int OperateType { get; set; }
}

/// <summary>
/// 地锁状态变更推送响应（ACK）
/// </summary>
public class ParkingLockAckResponse
{
    public string ConnectorID { get; set; } = "";
    /// <summary>0:成功 1:失败</summary>
    public int SuccStat { get; set; }
}

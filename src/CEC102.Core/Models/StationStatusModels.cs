namespace CEC102.Core.Models;

/// <summary>
/// 查询设备状态请求（第三部分 6.7）
/// </summary>
public class QueryStationStatusRequest
{
    public List<string> StationIDs { get; set; } = new();
}

/// <summary>
/// 查询设备状态响应
/// </summary>
public class QueryStationStatusResponse
{
    public int Total { get; set; }
    public List<StationStatusInfo> StationStatusInfos { get; set; } = new();
}

public class StationStatusInfo
{
    public string StationID { get; set; } = "";
    public List<ConnectorStatusInfo> ConnectorStatusInfos { get; set; } = new();
}

public class ConnectorStatusInfo
{
    public string ConnectorID { get; set; } = "";
    /// <summary>0:离网 1:空闲 2:占用(未充电) 3:占用(充电中) 4:占用(预约锁定) 255:故障</summary>
    public int Status { get; set; }
    /// <summary>0:未知 10:空闲 50:占用</summary>
    public int ParkStatus { get; set; }
    /// <summary>0:未知 10:已解锁 50:已上锁</summary>
    public int LockStatus { get; set; }
}

/// <summary>
/// 设备状态变化推送（notification_stationStatus）
/// </summary>
public class StationStatusNotification
{
    public List<StationStatusInfo> StationStatusInfos { get; set; } = new();
}

/// <summary>
/// 设备状态变化推送响应
/// </summary>
public class StationStatusAckResponse
{
    public int SuccStat { get; set; }
}

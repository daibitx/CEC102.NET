namespace CEC102.Core.Models;

/// <summary>
/// 查询充电站信息请求（第三部分 6.5）
/// </summary>
public class StationQueryRequest
{
    public string? LastQueryTime { get; set; }
    public int PageNo { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

/// <summary>
/// 查询充电站信息响应
/// </summary>
public class StationQueryResponse
{
    public int ItemSize { get; set; }
    public int PageCount { get; set; }
    public int PageNo { get; set; }
    public List<StationInfo> StationInfos { get; set; } = new();
}

public class StationInfo
{
    public string StationID { get; set; } = "";
    public string OperatorID { get; set; } = "";
    public string EquipmentOwnerID { get; set; } = "";
    public string StationName { get; set; } = "";
    public string CountryCode { get; set; } = "";
    public string AreaCode { get; set; } = "";
    public string Address { get; set; } = "";
    public string StationTel { get; set; } = "";
    public string ServiceTel { get; set; } = "";
    /// <summary>1:公共 50:个人 100:公交 255:其他</summary>
    public int StationType { get; set; }
    /// <summary>0:未知 1:建设中 5:关闭 6:维护中 50:正常</summary>
    public int StationStatus { get; set; }
    public int ParkNums { get; set; }
    public float StationLng { get; set; }
    public float StationLat { get; set; }
    public string? SiteGuide { get; set; }
    /// <summary>1:居民区 2:公共机构 ... 255:其他</summary>
    public int Construction { get; set; }
    public string[]? Pictures { get; set; }
    public string? MatchCars { get; set; }
    public string? ParkInfo { get; set; }
    public string? BusinessHours { get; set; }
    public string? ElectricityFee { get; set; }
    public string? ServiceFee { get; set; }
    public string? ParkFee { get; set; }
    public string? Payment { get; set; }
    public int SupportOrder { get; set; }
    public float MinElectricityPrice { get; set; }
    public int FreeParking { get; set; }
    public int OpenAllDay { get; set; }
    public string? Remark { get; set; }
    public List<EquipmentInfo> EquipmentInfos { get; set; } = new();
}

public class EquipmentInfo
{
    public string EquipmentID { get; set; } = "";
    public string ManufacturerID { get; set; } = "";
    public string ManufacturerName { get; set; } = "";
    public string EquipmentModel { get; set; } = "";
    public string ProductionDate { get; set; } = "";
    /// <summary>1:直流 2:交流 3:交直流一体</summary>
    public int EquipmentType { get; set; }
    /// <summary>0:未知 1:空闲 2:占用 3:故障 4:已下线</summary>
    public int EquipmentStatus { get; set; }
    public string? EquipmentName { get; set; }
    public float Power { get; set; }
    public int NewNationalStandard { get; set; }
    public long CreateTime { get; set; }
    public List<ConnectorInfo> ConnectorInfos { get; set; } = new();
}

public class ConnectorInfo
{
    public string ConnectorID { get; set; } = "";
    public string? ConnectorName { get; set; }
    /// <summary>1:家用插座 2:交流接口 3:直流接口 4:无线充电 5:其他</summary>
    public int ConnectorType { get; set; }
    public int NationalStandard { get; set; }
    public float Power { get; set; }
    public int Current { get; set; }
    public int VoltageLowerLimits { get; set; }
    public int VoltageUpperLimits { get; set; }
    public string? ParkNo { get; set; }
}

namespace CEC102.Core.Models;

/// <summary>
/// 查询业务策略请求（第三部分 6.10）
/// </summary>
public class BusinessPolicyRequest
{
    public string EquipmentID { get; set; } = "";
    public string ConnectorID { get; set; } = "";
}

/// <summary>
/// 查询业务策略响应
/// </summary>
public class BusinessPolicyResponse
{
    public string EquipmentID { get; set; } = "";
    public string ConnectorID { get; set; } = "";
    /// <summary>0:成功 1:失败</summary>
    public int SuccStat { get; set; }
    /// <summary>时段数</summary>
    public int SumPeriod { get; set; }
    /// <summary>计费策略列表</summary>
    public List<PricePeriod> PriceList { get; set; } = new();
}

public class PricePeriod
{
    /// <summary>时段开始时间（HHMM，如0000表示00:00）</summary>
    public int StartTime { get; set; }
    /// <summary>时段结束时间（HHMM）</summary>
    public int EndTime { get; set; }
    /// <summary>电费单价（元/度，保留4位小数）</summary>
    public float ElecPrice { get; set; }
    /// <summary>服务费单价（元/度，保留4位小数）</summary>
    public float ServicePrice { get; set; }
}

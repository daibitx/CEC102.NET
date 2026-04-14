using CEC102.Core.Models;

namespace CEC102.Core.Server;

/// <summary>
/// 实现此接口以处理对方推送给我方的所有回调通知。
/// 注册到 AddCec102() 或 Cec102Server 后，框架自动完成解密、验签、路由。
/// </summary>
public interface ICec102Handler
{
    /// <summary>
    /// 对方调用我方 query_token 时触发，验证 OperatorSecret 并决定是否签发 Token。
    /// 返回 null 表示拒绝（框架返回 FailReason=2）。
    /// </summary>
    Task<TokenResponse?> OnQueryTokenAsync(TokenRequest request);

    /// <summary>notification_stationStatus — 设备状态变化推送</summary>
    Task<StationStatusAckResponse> OnStationStatusAsync(StationStatusNotification notification);

    /// <summary>notification_start_charge_result — 启动充电结果推送</summary>
    Task<StartChargeResultAckResponse> OnStartChargeResultAsync(StartChargeResultNotification notification);

    /// <summary>notification_equip_charge_status — 充电中状态推送</summary>
    Task<ChargeStatusAckResponse> OnChargeStatusAsync(EquipChargeStatusInfo notification);

    /// <summary>notification_stop_charge_result — 停止充电结果推送</summary>
    Task<StopChargeResultAckResponse> OnStopChargeResultAsync(StopChargeResultNotification notification);

    /// <summary>notification_charge_order_info — 充电订单完结推送</summary>
    Task<ChargeOrderAckResponse> OnChargeOrderAsync(ChargeOrderNotification notification);

    /// <summary>notification_parkingLock_status — 地锁状态变更推送</summary>
    Task<ParkingLockAckResponse> OnParkingLockStatusAsync(ParkingLockStatusNotification notification);
}

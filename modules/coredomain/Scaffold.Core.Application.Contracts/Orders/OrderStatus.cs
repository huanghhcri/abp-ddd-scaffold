namespace Scaffold.Core.Orders
{
    /// <summary>
    /// 订单状态枚举（Application.Contracts 层共享）
    /// </summary>
    public enum OrderStatus
    {
        Pending = 0,
        Confirmed = 1,
        Completed = 2,
        Cancelled = 3
    }
}

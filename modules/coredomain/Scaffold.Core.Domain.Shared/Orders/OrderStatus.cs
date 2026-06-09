namespace Scaffold.Core.Orders
{
    /// <summary>
    /// 订单状态枚举（Domain.Shared 层，所有层共享）
    /// </summary>
    public enum OrderStatus
    {
        /// <summary>
        /// 待处理
        /// </summary>
        Pending = 0,

        /// <summary>
        /// 已确认
        /// </summary>
        Confirmed = 1,

        /// <summary>
        /// 已完成
        /// </summary>
        Completed = 2,

        /// <summary>
        /// 已取消
        /// </summary>
        Cancelled = 3
    }
}

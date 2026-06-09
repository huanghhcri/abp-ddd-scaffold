using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Scaffold.Core.Orders.Dbo;
using Volo.Abp.Domain.Repositories;

namespace Scaffold.Core.Orders
{
    /// <summary>
    /// 订单仓储接口
    /// 演示如何在仓储接口中定义复杂查询方法
    /// </summary>
    public interface IOrderRepository : IRepository<Order, Guid>
    {
        /// <summary>
        /// 分页查询订单列表（含创建人姓名）
        /// </summary>
        Task<List<OrderDbo>> GetPagedListAsync(
            string keyword,
            OrderStatus? status,
            int skipCount,
            int maxResultCount,
            string sorting,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取订单总数
        /// </summary>
        Task<int> GetCountAsync(
            string keyword,
            OrderStatus? status,
            CancellationToken cancellationToken = default);
    }
}

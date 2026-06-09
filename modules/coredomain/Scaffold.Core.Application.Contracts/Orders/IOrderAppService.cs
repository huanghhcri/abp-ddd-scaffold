using System;
using System.Threading.Tasks;
using Scaffold.Core.Orders.Dtos;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Scaffold.Core.Orders
{
    /// <summary>
    /// 订单应用服务接口
    /// 演示标准 CRUD + 业务操作的接口设计
    /// </summary>
    public interface IOrderAppService : IApplicationService
    {
        /// <summary>
        /// 分页查询订单
        /// </summary>
        Task<PagedResultDto<OrderDto>> GetListAsync(GetOrderInputDto input);

        /// <summary>
        /// 获取订单详情
        /// </summary>
        Task<OrderDto> GetAsync(Guid id);

        /// <summary>
        /// 创建或更新订单
        /// </summary>
        Task<OrderDto> CreateOrUpdateAsync(CreateOrUpdateOrderDto input);

        /// <summary>
        /// 删除订单
        /// </summary>
        Task DeleteAsync(Guid id);

        /// <summary>
        /// 确认订单（业务操作示例）
        /// </summary>
        Task<OrderDto> ConfirmAsync(Guid id);

        /// <summary>
        /// 完成订单
        /// </summary>
        Task<OrderDto> CompleteAsync(Guid id);

        /// <summary>
        /// 取消订单
        /// </summary>
        Task<OrderDto> CancelAsync(Guid id);
    }
}

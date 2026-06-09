using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Scaffold.Core;
using Scaffold.Core.Orders;
using Scaffold.Core.Orders.Dtos;
using Scaffold.Core.Permissions;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.AspNetCore.Mvc;

namespace Scaffold.Order.Controllers
{
    /// <summary>
    /// 订单管理 Controller
    /// 演示标准 Controller 写法：
    ///   1. 继承 AbpController（非 YlsController 时的通用基类）
    ///   2. 属性注入 Application Service
    ///   3. 类级别 RemoteService + Area + Route
    ///   4. 方法级别 Authorize 细粒度权限
    ///   5. 参数不加 [FromQuery]/[FromBody]
    /// </summary>
    [Authorize(ScaffoldPermissions.Order.Default)]
    [RemoteService(Name = ScaffoldRemoteServiceConsts.RemoteServiceName)]
    [Area("scaffold")]
    [Route("api/scaffold/order")]
    public class OrderController : AbpController
    {
        protected IOrderAppService OrderAppService { get; }

        public OrderController(IOrderAppService orderAppService)
        {
            OrderAppService = orderAppService;
        }

        /// <summary>
        /// 分页查询订单
        /// </summary>
        [HttpGet]
        [Route("")]
        public async Task<PagedResultDto<OrderDto>> GetListAsync(GetOrderInputDto input)
        {
            return await OrderAppService.GetListAsync(input);
        }

        /// <summary>
        /// 获取订单详情
        /// </summary>
        [HttpGet]
        [Route("{id}")]
        public async Task<OrderDto> GetAsync(Guid id)
        {
            return await OrderAppService.GetAsync(id);
        }

        /// <summary>
        /// 创建或更新订单
        /// </summary>
        [HttpPost]
        [Route("")]
        [Authorize(ScaffoldPermissions.Order.Create)]
        public async Task<OrderDto> CreateOrUpdateAsync(CreateOrUpdateOrderDto input)
        {
            return await OrderAppService.CreateOrUpdateAsync(input);
        }

        /// <summary>
        /// 删除订单
        /// </summary>
        [HttpDelete]
        [Route("{id}")]
        [Authorize(ScaffoldPermissions.Order.Delete)]
        public async Task DeleteAsync(Guid id)
        {
            await OrderAppService.DeleteAsync(id);
        }

        /// <summary>
        /// 确认订单
        /// </summary>
        [HttpPost]
        [Route("{id}/confirm")]
        public async Task<OrderDto> ConfirmAsync(Guid id)
        {
            return await OrderAppService.ConfirmAsync(id);
        }

        /// <summary>
        /// 完成订单
        /// </summary>
        [HttpPost]
        [Route("{id}/complete")]
        public async Task<OrderDto> CompleteAsync(Guid id)
        {
            return await OrderAppService.CompleteAsync(id);
        }

        /// <summary>
        /// 取消订单
        /// </summary>
        [HttpPost]
        [Route("{id}/cancel")]
        public async Task<OrderDto> CancelAsync(Guid id)
        {
            return await OrderAppService.CancelAsync(id);
        }
    }
}

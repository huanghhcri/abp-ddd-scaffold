using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Scaffold.Core.Permissions;
using Scaffold.Core.Orders.Dbo;
using Scaffold.Core.Orders.Dtos;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Scaffold.Core.Orders
{
    /// <summary>
    /// 订单应用服务实现
    /// 演示 DDD 模式下的业务操作：
    ///   - 实体封装业务逻辑（Order.Confirm/Complete/Cancel）
    ///   - 仓储层封装复杂查询
    ///   - AppService 只做编排
    /// </summary>
    [Authorize(ScaffoldPermissions.Order.Default)]
    public class OrderAppService : ApplicationService, IOrderAppService
    {
        private readonly IOrderRepository _repository;

        public OrderAppService(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagedResultDto<OrderDto>> GetListAsync(GetOrderInputDto input)
        {
            var list = await _repository.GetPagedListAsync(
                input.Keyword,
                input.Status,
                input.SkipCount,
                input.MaxResultCount,
                input.Sorting);

            var count = await _repository.GetCountAsync(
                input.Keyword,
                input.Status);

            return new PagedResultDto<OrderDto>(
                count,
                ObjectMapper.Map<System.Collections.Generic.List<OrderDbo>, System.Collections.Generic.List<OrderDto>>(list));
        }

        public async Task<OrderDto> GetAsync(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new UserFriendlyException("订单 Id 不能为空");
            }

            var entity = await _repository.GetAsync(id);
            return ObjectMapper.Map<Order, OrderDto>(entity);
        }

        [Authorize(ScaffoldPermissions.Order.Create)]
        public async Task<OrderDto> CreateOrUpdateAsync(CreateOrUpdateOrderDto input)
        {
            if (input.Id.HasValue)
            {
                var entity = await _repository.GetAsync(input.Id.Value);
                entity.Name = input.Name;
                entity.Amount = input.Amount;
                entity.Remark = input.Remark;
                await _repository.UpdateAsync(entity);
                return ObjectMapper.Map<Order, OrderDto>(entity);
            }
            else
            {
                var entity = new Order(
                    GuidGenerator.Create(),
                    CurrentTenant.Id,
                    input.OrderNo,
                    input.Name,
                    input.Amount,
                    input.Remark);

                await _repository.InsertAsync(entity);
                return ObjectMapper.Map<Order, OrderDto>(entity);
            }
        }

        [Authorize(ScaffoldPermissions.Order.Delete)]
        public async Task DeleteAsync(Guid id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<OrderDto> ConfirmAsync(Guid id)
        {
            var entity = await _repository.GetAsync(id);
            entity.Confirm(); // 业务逻辑封装在实体内
            await _repository.UpdateAsync(entity);
            return ObjectMapper.Map<Order, OrderDto>(entity);
        }

        public async Task<OrderDto> CompleteAsync(Guid id)
        {
            var entity = await _repository.GetAsync(id);
            entity.Complete();
            await _repository.UpdateAsync(entity);
            return ObjectMapper.Map<Order, OrderDto>(entity);
        }

        public async Task<OrderDto> CancelAsync(Guid id)
        {
            var entity = await _repository.GetAsync(id);
            entity.Cancel();
            await _repository.UpdateAsync(entity);
            return ObjectMapper.Map<Order, OrderDto>(entity);
        }
    }
}

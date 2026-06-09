using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Scaffold.Core.EntityFrameworkCore;
using Scaffold.Core.Orders.Dbo;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Scaffold.Core.Orders
{
    /// <summary>
    /// 订单仓储实现
    /// 演示如何在仓储层封装复杂查询逻辑（多表 Join、动态筛选、排序）
    /// </summary>
    public class OrderRepository
        : EfCoreRepository<ScaffoldDbContext, Order, Guid>, IOrderRepository
    {
        public OrderRepository(IDbContextProvider<ScaffoldDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
        }

        public async Task<List<OrderDbo>> GetPagedListAsync(
            string keyword,
            OrderStatus? status,
            int skipCount,
            int maxResultCount,
            string sorting,
            CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();

            var query = from order in dbContext.Set<Order>()
                        join creator in dbContext.Set<Volo.Abp.Identity.IdentityUser>()
                            on order.CreatorId equals creator.Id into creatorGroup
                        from creator in creatorGroup.DefaultIfEmpty()
                        select new OrderDbo
                        {
                            Id = order.Id,
                            OrderNo = order.OrderNo,
                            Name = order.Name,
                            Amount = order.Amount,
                            Status = order.Status,
                            Remark = order.Remark,
                            CreatorUserName = creator != null ? creator.UserName : null,
                            CreationTime = order.CreationTime
                        };

            // 关键字筛选
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(x =>
                    x.OrderNo.Contains(keyword) ||
                    x.Name.Contains(keyword));
            }

            // 状态筛选
            if (status.HasValue)
            {
                query = query.Where(x => x.Status == status.Value);
            }

            // 排序（使用 System.Linq.Dynamic.Core 的字符串排序）
            if (!string.IsNullOrWhiteSpace(sorting))
            {
                query = System.Linq.Dynamic.Core.DynamicQueryableExtensions.OrderBy(query, sorting);
            }
            else
            {
                query = query.OrderByDescending(x => x.CreationTime);
            }

            return await query
                .PageBy(skipCount, maxResultCount)
                .ToListAsync(GetCancellationToken(cancellationToken));
        }

        public async Task<int> GetCountAsync(
            string keyword,
            OrderStatus? status,
            CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();

            var query = dbContext.Set<Order>().AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(x =>
                    x.OrderNo.Contains(keyword) ||
                    x.Name.Contains(keyword));
            }

            if (status.HasValue)
            {
                query = query.Where(x => x.Status == status.Value);
            }

            return await query.CountAsync(GetCancellationToken(cancellationToken));
        }
    }
}

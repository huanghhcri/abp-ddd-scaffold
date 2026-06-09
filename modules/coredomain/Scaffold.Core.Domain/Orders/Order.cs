using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Scaffold.Core.Orders
{
    /// <summary>
    /// 订单实体（示例业务实体）
    /// 演示 DDD 聚合根的标准写法
    /// </summary>
    public class Order : CreationAuditedAggregateRoot<Guid>, IMultiTenant
    {
        /// <summary>
        /// 租户 Id
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        [MaxLength(ScaffoldConsts.NormalStringLength32)]
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单名称/标题
        /// </summary>
        [MaxLength(ScaffoldConsts.NormalStringLength128)]
        public string Name { get; set; }

        /// <summary>
        /// 订单金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public OrderStatus Status { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [MaxLength(ScaffoldConsts.NormalStringLength500)]
        public string Remark { get; set; }

        /// <summary>
        /// EF Core 受保护无参构造函数
        /// </summary>
        protected Order()
        {
        }

        /// <summary>
        /// 创建订单
        /// </summary>
        public Order(
            Guid id,
            Guid? tenantId,
            string orderNo,
            string name,
            decimal amount,
            string remark = null)
        {
            Id = id;
            TenantId = tenantId;
            OrderNo = orderNo;
            Name = name;
            Amount = amount;
            Status = OrderStatus.Pending;
            Remark = remark;
        }

        /// <summary>
        /// 确认订单
        /// </summary>
        public void Confirm()
        {
            if (Status != OrderStatus.Pending)
            {
                throw new Volo.Abp.UserFriendlyException("只有待处理状态的订单才能确认");
            }
            Status = OrderStatus.Confirmed;
        }

        /// <summary>
        /// 完成订单
        /// </summary>
        public void Complete()
        {
            if (Status != OrderStatus.Confirmed)
            {
                throw new Volo.Abp.UserFriendlyException("只有已确认状态的订单才能完成");
            }
            Status = OrderStatus.Completed;
        }

        /// <summary>
        /// 取消订单
        /// </summary>
        public void Cancel()
        {
            if (Status == OrderStatus.Completed)
            {
                throw new Volo.Abp.UserFriendlyException("已完成的订单不能取消");
            }
            Status = OrderStatus.Cancelled;
        }
    }
}

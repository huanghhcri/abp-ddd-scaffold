using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Scaffold.Core.Orders.Dtos
{
    /// <summary>
    /// 订单 DTO
    /// </summary>
    public class OrderDto : AuditedEntityDto<Guid>
    {
        public string OrderNo { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public OrderStatus Status { get; set; }
        public string Remark { get; set; }
    }

    /// <summary>
    /// 订单创建/更新 DTO（合并模式）
    /// </summary>
    public class CreateOrUpdateOrderDto
    {
        public Guid? Id { get; set; }

        [Required]
        [MaxLength(ScaffoldConsts.NormalStringLength32)]
        public string OrderNo { get; set; }

        [Required]
        [MaxLength(ScaffoldConsts.NormalStringLength128)]
        public string Name { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [MaxLength(ScaffoldConsts.NormalStringLength500)]
        public string Remark { get; set; }
    }

    /// <summary>
    /// 订单查询输入
    /// </summary>
    public class GetOrderInputDto : PagedAndSortedResultRequestDto
    {
        /// <summary>
        /// 关键字（模糊匹配订单编号/名称）
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 订单状态筛选
        /// </summary>
        public OrderStatus? Status { get; set; }
    }
}

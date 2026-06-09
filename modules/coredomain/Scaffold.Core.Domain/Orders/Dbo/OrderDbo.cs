using System;

namespace Scaffold.Core.Orders.Dbo
{
    /// <summary>
    /// 订单展示对象（Domain 层 Dbo）
    /// 用于仓储层返回复合查询结果
    /// 注意：Dbo 不继承 ABP DTO 基类，保持纯 POCO
    /// </summary>
    public class OrderDbo
    {
        /// <summary>
        /// 主键 Id
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单名称
        /// </summary>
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
        public string Remark { get; set; }

        /// <summary>
        /// 创建人姓名（冗余字段，避免 Join 查询）
        /// </summary>
        public string CreatorUserName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreationTime { get; set; }
    }
}

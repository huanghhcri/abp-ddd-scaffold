using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Scaffold.Core.BaseData
{
    /// <summary>
    /// 数据字典
    /// 用于管理系统中各类枚举/配置的键值对数据
    /// </summary>
    public class DataDictionary : AuditedAggregateRoot<Guid>, ISoftDelete, IMultiTenant
    {
        /// <summary>
        /// 租户 Id
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 字典名称
        /// </summary>
        [MaxLength(ScaffoldConsts.NormalStringLength64)]
        public string Name { get; set; }

        /// <summary>
        /// 字典编码（唯一标识）
        /// </summary>
        [MaxLength(ScaffoldConsts.NormalStringLength64)]
        public string Code { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [MaxLength(ScaffoldConsts.NormalStringLength128)]
        public string Description { get; set; }

        /// <summary>
        /// 是否已删除（软删除）
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// EF Core 受保护无参构造函数
        /// </summary>
        protected DataDictionary()
        {
        }

        /// <summary>
        /// 创建数据字典
        /// </summary>
        /// <param name="id">主键 Id</param>
        /// <param name="tenantId">租户 Id</param>
        /// <param name="name">字典名称</param>
        /// <param name="code">字典编码</param>
        /// <param name="description">描述</param>
        public DataDictionary(Guid id, Guid? tenantId, string name, string code, string description = null)
        {
            Id = id;
            TenantId = tenantId;
            Name = name;
            Code = code;
            Description = description;
        }
    }
}

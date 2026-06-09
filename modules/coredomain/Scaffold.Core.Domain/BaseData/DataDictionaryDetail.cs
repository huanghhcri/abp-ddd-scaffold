using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Scaffold.Core.BaseData
{
    /// <summary>
    /// 数据字典明细项
    /// </summary>
    public class DataDictionaryDetail : AuditedEntity<Guid>, ISoftDelete, IMultiTenant
    {
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 所属字典 Id
        /// </summary>
        public Guid DictionaryId { get; set; }

        /// <summary>
        /// 显示名称
        /// </summary>
        [MaxLength(ScaffoldConsts.NormalStringLength64)]
        public string DisplayName { get; set; }

        /// <summary>
        /// 显示值
        /// </summary>
        [MaxLength(ScaffoldConsts.NormalStringLength64)]
        public string Value { get; set; }

        /// <summary>
        /// 排序号
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [MaxLength(ScaffoldConsts.NormalStringLength128)]
        public string Description { get; set; }

        public bool IsDeleted { get; set; }

        protected DataDictionaryDetail()
        {
        }

        public DataDictionaryDetail(
            Guid id,
            Guid dictionaryId,
            Guid? tenantId,
            string displayName,
            string value,
            int sort = 0,
            string description = null)
        {
            Id = id;
            DictionaryId = dictionaryId;
            TenantId = tenantId;
            DisplayName = displayName;
            Value = value;
            Sort = sort;
            Description = description;
        }
    }
}

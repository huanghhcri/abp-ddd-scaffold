using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Scaffold.Core.BaseData
{
    /// <summary>
    /// 数据字典 DTO
    /// </summary>
    public class DictionaryDto : AuditedEntityDto<Guid>
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
    }

    /// <summary>
    /// 数据字典创建/更新 DTO（合并为一个，通过 Id 是否为空区分）
    /// </summary>
    public class CreateOrUpdateDictionaryDto
    {
        public Guid? Id { get; set; }

        [Required]
        [MaxLength(ScaffoldConsts.NormalStringLength64)]
        public string Name { get; set; }

        [Required]
        [MaxLength(ScaffoldConsts.NormalStringLength64)]
        public string Code { get; set; }

        [MaxLength(ScaffoldConsts.NormalStringLength128)]
        public string Description { get; set; }
    }

    /// <summary>
    /// 数据字典查询输入
    /// </summary>
    public class GetDictionaryInputDto : PagedAndSortedResultRequestDto
    {
        public string Keyword { get; set; }
    }

    /// <summary>
    /// 数据字典明细 DTO
    /// </summary>
    public class DictionaryDetailDto : AuditedEntityDto<Guid>
    {
        public Guid DictionaryId { get; set; }
        public string DisplayName { get; set; }
        public string Value { get; set; }
        public int Sort { get; set; }
        public string Description { get; set; }
    }

    /// <summary>
    /// 数据字典明细创建/更新 DTO
    /// </summary>
    public class CreateOrUpdateDictionaryDetailDto
    {
        public Guid? Id { get; set; }

        [Required]
        public Guid DictionaryId { get; set; }

        [Required]
        [MaxLength(ScaffoldConsts.NormalStringLength64)]
        public string DisplayName { get; set; }

        [Required]
        [MaxLength(ScaffoldConsts.NormalStringLength64)]
        public string Value { get; set; }

        public int Sort { get; set; }

        [MaxLength(ScaffoldConsts.NormalStringLength128)]
        public string Description { get; set; }
    }
}

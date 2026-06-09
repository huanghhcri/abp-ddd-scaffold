using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Scaffold.Core.BaseData
{
    /// <summary>
    /// 数据字典应用服务接口
    /// </summary>
    public interface IDictionaryAppService : IApplicationService
    {
        /// <summary>
        /// 获取所有字典列表（不分页）
        /// </summary>
        Task<List<DictionaryDto>> GetAllListAsync();

        /// <summary>
        /// 分页查询字典
        /// </summary>
        Task<PagedResultDto<DictionaryDto>> GetListAsync(GetDictionaryInputDto input);

        /// <summary>
        /// 获取单个字典详情
        /// </summary>
        Task<DictionaryDto> GetAsync(Guid id);

        /// <summary>
        /// 创建或更新字典（Id 为空则创建，否则更新）
        /// </summary>
        Task<DictionaryDto> CreateOrUpdateAsync(CreateOrUpdateDictionaryDto input);

        /// <summary>
        /// 删除字典（支持批量）
        /// </summary>
        Task DeleteAsync(List<Guid> ids);

        /// <summary>
        /// 获取字典明细列表
        /// </summary>
        Task<List<DictionaryDetailDto>> GetDetailListAsync(Guid dictionaryId);

        /// <summary>
        /// 创建或更新字典明细
        /// </summary>
        Task<DictionaryDetailDto> CreateOrUpdateDetailAsync(CreateOrUpdateDictionaryDetailDto input);

        /// <summary>
        /// 删除字典明细
        /// </summary>
        Task DeleteDetailAsync(Guid id);
    }
}

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Scaffold.Core;
using Scaffold.Core.BaseData;
using Scaffold.Core.Permissions;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.AspNetCore.Mvc;

namespace Scaffold.Order.Controllers
{
    /// <summary>
    /// 数据字典 Controller
    /// </summary>
    [Authorize(ScaffoldPermissions.DataDictionary.Default)]
    [RemoteService(Name = ScaffoldRemoteServiceConsts.RemoteServiceName)]
    [Area("scaffold")]
    [Route("api/scaffold/data-dictionary")]
    public class DictionaryController : AbpController
    {
        protected IDictionaryAppService DictionaryAppService { get; }

        public DictionaryController(IDictionaryAppService dictionaryAppService)
        {
            DictionaryAppService = dictionaryAppService;
        }

        /// <summary>
        /// 获取所有字典列表
        /// </summary>
        [HttpGet]
        [Route("all")]
        public async Task<List<DictionaryDto>> GetAllListAsync()
        {
            return await DictionaryAppService.GetAllListAsync();
        }

        /// <summary>
        /// 分页查询字典
        /// </summary>
        [HttpGet]
        [Route("")]
        public async Task<PagedResultDto<DictionaryDto>> GetListAsync(GetDictionaryInputDto input)
        {
            return await DictionaryAppService.GetListAsync(input);
        }

        /// <summary>
        /// 获取字典详情
        /// </summary>
        [HttpGet]
        [Route("{id}")]
        public async Task<DictionaryDto> GetAsync(Guid id)
        {
            return await DictionaryAppService.GetAsync(id);
        }

        /// <summary>
        /// 创建或更新字典
        /// </summary>
        [HttpPost]
        [Route("")]
        [Authorize(ScaffoldPermissions.DataDictionary.Create)]
        public async Task<DictionaryDto> CreateOrUpdateAsync(CreateOrUpdateDictionaryDto input)
        {
            return await DictionaryAppService.CreateOrUpdateAsync(input);
        }

        /// <summary>
        /// 删除字典
        /// </summary>
        [HttpDelete]
        [Route("")]
        [Authorize(ScaffoldPermissions.DataDictionary.Delete)]
        public async Task DeleteAsync(List<Guid> ids)
        {
            await DictionaryAppService.DeleteAsync(ids);
        }

        /// <summary>
        /// 获取字典明细
        /// </summary>
        [HttpGet]
        [Route("{dictionaryId}/details")]
        public async Task<List<DictionaryDetailDto>> GetDetailListAsync(Guid dictionaryId)
        {
            return await DictionaryAppService.GetDetailListAsync(dictionaryId);
        }

        /// <summary>
        /// 创建或更新字典明细
        /// </summary>
        [HttpPost]
        [Route("detail")]
        [Authorize(ScaffoldPermissions.DataDictionary.Create)]
        public async Task<DictionaryDetailDto> CreateOrUpdateDetailAsync(CreateOrUpdateDictionaryDetailDto input)
        {
            return await DictionaryAppService.CreateOrUpdateDetailAsync(input);
        }

        /// <summary>
        /// 删除字典明细
        /// </summary>
        [HttpDelete]
        [Route("detail/{id}")]
        [Authorize(ScaffoldPermissions.DataDictionary.Delete)]
        public async Task DeleteDetailAsync(Guid id)
        {
            await DictionaryAppService.DeleteDetailAsync(id);
        }
    }
}

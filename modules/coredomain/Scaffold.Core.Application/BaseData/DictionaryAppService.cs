using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Scaffold.Core.Permissions;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Scaffold.Core.BaseData
{
    /// <summary>
    /// 数据字典应用服务实现
    /// 演示标准 CRUD 应用服务的写法：
    ///   1. 构造函数注入仓储
    ///   2. 类级别权限 + 方法级别权限
    ///   3. Create/Update 合并为一个方法（通过 Id 是否为空判断）
    ///   4. 手动逐属性赋值（非 AutoMapper 映射入参 → 实体）
    ///   5. 异常处理使用 UserFriendlyException
    /// </summary>
    [Authorize(ScaffoldPermissions.DataDictionary.Default)]
    public class DictionaryAppService : ApplicationService, IDictionaryAppService
    {
        private readonly IDataDictionaryRepository _repository;
        private readonly IDataDictionaryDetailRepository _detailRepository;

        public DictionaryAppService(
            IDataDictionaryRepository repository,
            IDataDictionaryDetailRepository detailRepository)
        {
            _repository = repository;
            _detailRepository = detailRepository;
        }

        public async Task<List<DictionaryDto>> GetAllListAsync()
        {
            var list = await _repository.GetListAsync();
            return ObjectMapper.Map<List<DataDictionary>, List<DictionaryDto>>(list);
        }

        public async Task<PagedResultDto<DictionaryDto>> GetListAsync(GetDictionaryInputDto input)
        {
            var queryable = await _repository.GetQueryableAsync();

            if (!string.IsNullOrWhiteSpace(input.Keyword))
            {
                queryable = queryable.Where(x =>
                    x.Name.Contains(input.Keyword) ||
                    x.Code.Contains(input.Keyword));
            }

            var totalCount = await AsyncExecuter.CountAsync(queryable);

            queryable = queryable
                .OrderByDescending(x => x.CreationTime)
                .PageBy(input.SkipCount, input.MaxResultCount);

            var list = await AsyncExecuter.ToListAsync(queryable);

            return new PagedResultDto<DictionaryDto>(
                totalCount,
                ObjectMapper.Map<List<DataDictionary>, List<DictionaryDto>>(list));
        }

        public async Task<DictionaryDto> GetAsync(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new UserFriendlyException("Id 不能为空");
            }

            var entity = await _repository.GetAsync(id);
            return ObjectMapper.Map<DataDictionary, DictionaryDto>(entity);
        }

        [Authorize(ScaffoldPermissions.DataDictionary.Create)]
        public async Task<DictionaryDto> CreateOrUpdateAsync(CreateOrUpdateDictionaryDto input)
        {
            // 校验编码唯一性
            var existing = await _repository.GetByCodeAsync(input.Code);
            if (existing != null && existing.Id != input.Id.GetValueOrDefault())
            {
                throw new UserFriendlyException($"字典编码 \"{input.Code}\" 已存在");
            }

            if (input.Id.HasValue)
            {
                return await UpdateAsync(input.Id.Value, input);
            }
            else
            {
                return await CreateAsync(input);
            }
        }

        [Authorize(ScaffoldPermissions.DataDictionary.Delete)]
        public async Task DeleteAsync(List<Guid> ids)
        {
            foreach (var id in ids)
            {
                await _repository.DeleteAsync(id);
            }
        }

        public async Task<List<DictionaryDetailDto>> GetDetailListAsync(Guid dictionaryId)
        {
            var list = await _detailRepository.GetListByDictionaryIdAsync(dictionaryId);
            return ObjectMapper.Map<List<DataDictionaryDetail>, List<DictionaryDetailDto>>(list);
        }

        [Authorize(ScaffoldPermissions.DataDictionary.Create)]
        public async Task<DictionaryDetailDto> CreateOrUpdateDetailAsync(CreateOrUpdateDictionaryDetailDto input)
        {
            if (input.Id.HasValue)
            {
                var entity = await _detailRepository.GetAsync(input.Id.Value);
                entity.DisplayName = input.DisplayName;
                entity.Value = input.Value;
                entity.Sort = input.Sort;
                entity.Description = input.Description;
                await _detailRepository.UpdateAsync(entity);
                return ObjectMapper.Map<DataDictionaryDetail, DictionaryDetailDto>(entity);
            }
            else
            {
                var entity = new DataDictionaryDetail(
                    GuidGenerator.Create(),
                    input.DictionaryId,
                    CurrentTenant.Id,
                    input.DisplayName,
                    input.Value,
                    input.Sort,
                    input.Description);

                await _detailRepository.InsertAsync(entity);
                return ObjectMapper.Map<DataDictionaryDetail, DictionaryDetailDto>(entity);
            }
        }

        [Authorize(ScaffoldPermissions.DataDictionary.Delete)]
        public async Task DeleteDetailAsync(Guid id)
        {
            await _detailRepository.DeleteAsync(id);
        }

        // ==================== 私有方法 ====================

        private async Task<DictionaryDto> CreateAsync(CreateOrUpdateDictionaryDto input)
        {
            var entity = new DataDictionary(
                GuidGenerator.Create(),
                CurrentTenant.Id,
                input.Name,
                input.Code,
                input.Description);

            await _repository.InsertAsync(entity);
            return ObjectMapper.Map<DataDictionary, DictionaryDto>(entity);
        }

        private async Task<DictionaryDto> UpdateAsync(Guid id, CreateOrUpdateDictionaryDto input)
        {
            var entity = await _repository.GetAsync(id);
            entity.Name = input.Name;
            entity.Code = input.Code;
            entity.Description = input.Description;
            await _repository.UpdateAsync(entity);
            return ObjectMapper.Map<DataDictionary, DictionaryDto>(entity);
        }
    }
}

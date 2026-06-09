using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Scaffold.Core.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Scaffold.Core.BaseData
{
    /// <summary>
    /// 数据字典明细仓储实现
    /// </summary>
    public class DataDictionaryDetailRepository
        : EfCoreRepository<ScaffoldDbContext, DataDictionaryDetail, Guid>, IDataDictionaryDetailRepository
    {
        public DataDictionaryDetailRepository(IDbContextProvider<ScaffoldDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
        }

        public async Task<List<DataDictionaryDetail>> GetListByDictionaryIdAsync(
            Guid dictionaryId,
            CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.Set<DataDictionaryDetail>()
                .Where(d => d.DictionaryId == dictionaryId)
                .OrderBy(d => d.Sort)
                .ToListAsync(GetCancellationToken(cancellationToken));
        }
    }
}

using System;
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
    /// 数据字典仓储实现
    /// 继承 EfCoreRepository，实现自定义查询方法
    /// </summary>
    public class DataDictionaryRepository
        : EfCoreRepository<ScaffoldDbContext, DataDictionary, Guid>, IDataDictionaryRepository
    {
        public DataDictionaryRepository(IDbContextProvider<ScaffoldDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
        }

        public async Task<DataDictionary> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.Set<DataDictionary>()
                .Where(d => d.Id == id)
                .FirstOrDefaultAsync(GetCancellationToken(cancellationToken));
        }

        public async Task<DataDictionary> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.Set<DataDictionary>()
                .Where(d => d.Code == code)
                .FirstOrDefaultAsync(GetCancellationToken(cancellationToken));
        }
    }
}

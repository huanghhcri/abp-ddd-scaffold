using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Scaffold.Core.BaseData
{
    /// <summary>
    /// 数据字典明细仓储接口
    /// </summary>
    public interface IDataDictionaryDetailRepository : IRepository<DataDictionaryDetail, Guid>
    {
        /// <summary>
        /// 获取指定字典下的所有明细项
        /// </summary>
        Task<List<DataDictionaryDetail>> GetListByDictionaryIdAsync(
            Guid dictionaryId,
            CancellationToken cancellationToken = default);
    }
}

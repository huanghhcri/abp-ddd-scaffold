using System;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Scaffold.Core.BaseData
{
    /// <summary>
    /// 数据字典仓储接口
    /// 继承 ABP 标准 IRepository，扩展自定义查询方法
    /// </summary>
    public interface IDataDictionaryRepository : IRepository<DataDictionary, Guid>
    {
        /// <summary>
        /// 根据 Id 获取字典（含自定义查询逻辑）
        /// </summary>
        Task<DataDictionary> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据编码获取字典
        /// </summary>
        Task<DataDictionary> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    }
}

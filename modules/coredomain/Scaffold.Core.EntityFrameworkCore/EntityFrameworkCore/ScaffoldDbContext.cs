using Microsoft.EntityFrameworkCore;
using Scaffold.Core.BaseData;
using Scaffold.Core.Orders;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace Scaffold.Core.EntityFrameworkCore
{
    /// <summary>
    /// 主库 DbContext
    /// 所有共享同一数据库的模块共用此 DbContext
    /// </summary>
    public class ScaffoldDbContext : AbpDbContext<ScaffoldDbContext>, IScaffoldDbContext
    {
        // ==================== DbSet 定义 ====================
        public DbSet<DataDictionary> DataDictionaries { get; set; }
        public DbSet<DataDictionaryDetail> DataDictionaryDetails { get; set; }
        public DbSet<Order> Orders { get; set; }

        public ScaffoldDbContext(DbContextOptions<ScaffoldDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ConfigureScaffold();
        }
    }

    /// <summary>
    /// DbContext 接口（便于单元测试 Mock）
    /// </summary>
    public interface IScaffoldDbContext
    {
        DbSet<DataDictionary> DataDictionaries { get; }
        DbSet<DataDictionaryDetail> DataDictionaryDetails { get; }
        DbSet<Order> Orders { get; }
    }
}

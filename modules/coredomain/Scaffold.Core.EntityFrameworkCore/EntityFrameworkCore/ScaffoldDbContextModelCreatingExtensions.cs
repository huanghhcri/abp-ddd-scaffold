using Microsoft.EntityFrameworkCore;
using Scaffold.Core.BaseData;
using Scaffold.Core.Orders;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace Scaffold.Core.EntityFrameworkCore
{
    /// <summary>
    /// EF Core 实体映射扩展
    /// 集中管理所有实体的表映射配置
    ///
    /// 命名规范：
    ///   表名 = ScaffoldConsts.DbTablePrefix + 实体复数名
    ///   字段长度 = ScaffoldConsts.NormalStringLengthXXX / LongStringLengthXXX
    ///
    /// 注意事项：
    ///   1. 不要写 HasIndex、HasOne/HasMany，除非业务明确要求
    ///   2. 不要对枚举/int 类型列单独写 .IsRequired()
    ///   3. ToTable → ConfigureByConvention → 各 Property(...) 按此顺序
    /// </summary>
    public static class ScaffoldDbContextModelCreatingExtensions
    {
        public static void ConfigureScaffold(this ModelBuilder builder)
        {
            // ==================== 数据字典 ====================
            builder.Entity<DataDictionary>(b =>
            {
                b.ToTable(ScaffoldConsts.DbTablePrefix + "DataDictionaries", ScaffoldConsts.DbSchema);
                b.ConfigureByConvention();
                b.Property(x => x.Name).HasMaxLength(ScaffoldConsts.NormalStringLength64);
                b.Property(x => x.Code).HasMaxLength(ScaffoldConsts.NormalStringLength64);
                b.Property(x => x.Description).HasMaxLength(ScaffoldConsts.NormalStringLength128);
            });

            builder.Entity<DataDictionaryDetail>(b =>
            {
                b.ToTable(ScaffoldConsts.DbTablePrefix + "DataDictionaryDetails", ScaffoldConsts.DbSchema);
                b.ConfigureByConvention();
                b.Property(x => x.DisplayName).HasMaxLength(ScaffoldConsts.NormalStringLength64);
                b.Property(x => x.Value).HasMaxLength(ScaffoldConsts.NormalStringLength64);
                b.Property(x => x.Description).HasMaxLength(ScaffoldConsts.NormalStringLength128);
            });

            // ==================== 订单 ====================
            builder.Entity<Order>(b =>
            {
                b.ToTable(ScaffoldConsts.DbTablePrefix + "Orders", ScaffoldConsts.DbSchema);
                b.ConfigureByConvention();
                b.Property(x => x.OrderNo).HasMaxLength(ScaffoldConsts.NormalStringLength32);
                b.Property(x => x.Name).HasMaxLength(ScaffoldConsts.NormalStringLength128);
                b.Property(x => x.Amount).HasPrecision(18, 2);
                b.Property(x => x.Remark).HasMaxLength(ScaffoldConsts.NormalStringLength500);
            });
        }
    }
}

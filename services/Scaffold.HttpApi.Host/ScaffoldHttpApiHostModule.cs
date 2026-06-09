using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Scaffold.Core.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.Autofac;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.MySQL;
using Volo.Abp.Modularity;
using Volo.Abp.Modularity.PlugIns;
using Volo.Abp.Swashbuckle;
using Volo.Abp.IO;

namespace Scaffold.HttpApi.Host
{
    [DependsOn(
        typeof(ScaffoldCoreEntityFrameworkCoreModule),
        typeof(ScaffoldOrderApplicationModule),
        typeof(AbpEntityFrameworkCoreMySQLModule),
        typeof(AbpAutofacModule),
        typeof(AbpSwashbuckleModule)
    )]
    public class ScaffoldHttpApiHostModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            var hostingEnvironment = context.Services.GetHostingEnvironment();
            var configuration = hostingEnvironment.BuildConfiguration();

            // 配置 EF Core 使用 MySQL
            Configure<AbpDbContextOptions>(options =>
            {
                options.UseMySQL();
            });

            // 配置 Swagger
            context.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title = "Scaffold API",
                    Version = "v1",
                    Description = "ABP DDD Scaffold - 后端骨架项目"
                });
                options.DocInclusionPredicate((docName, description) => true);
            });

            // 配置 CORS
            context.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(builder =>
                {
                    builder
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                });
            });
        }

        public override void OnApplicationInitialization(ApplicationInitializationContext context)
        {
            var app = context.GetApplicationBuilder();

            app.UseRouting();
            app.UseCors();
            app.UseAuthentication();
            app.UseAuthorization();

            // Swagger UI
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Scaffold API");
            });

            app.UseConfiguredEndpoints();
        }
    }
}

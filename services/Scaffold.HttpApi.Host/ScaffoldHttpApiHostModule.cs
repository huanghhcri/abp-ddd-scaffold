using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Scaffold.Core.EntityFrameworkCore;
using Scaffold.Order;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc.UI.MultiTenancy;
using Volo.Abp.Autofac;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.MySQL;
using Volo.Abp.Modularity;
using Volo.Abp.Swashbuckle;
using Volo.Abp.AspNetCore.Authentication.JwtBearer;

namespace Scaffold.HttpApi.Host
{
    [DependsOn(
        typeof(ScaffoldCoreEntityFrameworkCoreModule),
        typeof(ScaffoldOrderApplicationModule),
        typeof(AbpEntityFrameworkCoreMySQLModule),
        typeof(AbpAutofacModule),
        typeof(AbpSwashbuckleModule),
        typeof(AbpAspNetCoreMvcUiMultiTenancyModule),
        typeof(AbpAspNetCoreAuthenticationJwtBearerModule)
    )]
    public class ScaffoldHttpApiHostModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            // 配置 EF Core 使用 MySQL
            Configure<AbpDbContextOptions>(options =>
            {
                options.UseMySQL();
            });

            // 配置 Swagger
            context.Services.AddAbpSwaggerGen(options =>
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
                        .SetIsOriginAllowed(_ => true)
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials();
                });
            });
        }

        public override void OnApplicationInitialization(ApplicationInitializationContext context)
        {
            var app = context.GetApplicationBuilder();

            app.UseRouting();
            app.UseCors();
            app.UseAuthentication();
            app.UseAbpRequestLocalization();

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

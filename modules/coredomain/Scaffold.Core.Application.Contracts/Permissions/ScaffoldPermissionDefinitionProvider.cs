using Scaffold.Core.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace Scaffold.Core.Permissions
{
    /// <summary>
    /// 权限定义提供者
    /// 在此处注册所有权限及其层级关系
    /// </summary>
    public class ScaffoldPermissionDefinitionProvider : PermissionDefinitionProvider
    {
        public override void Define(IPermissionDefinitionContext context)
        {
            var scaffoldGroup = context.AddGroup(
                ScaffoldPermissions.GroupName,
                L("Permission:Scaffold"));

            // 菜单权限
            var menu = scaffoldGroup.AddPermission(
                ScaffoldPermissions.Menu.Default,
                L("Permission:Menu"));

            // 数据字典权限
            var dataDictionary = scaffoldGroup.AddPermission(
                ScaffoldPermissions.DataDictionary.Default,
                L("Permission:DataDictionary"));
            dataDictionary.AddChild(ScaffoldPermissions.DataDictionary.Create, L("Permission:DataDictionary.Create"));
            dataDictionary.AddChild(ScaffoldPermissions.DataDictionary.Update, L("Permission:DataDictionary.Update"));
            dataDictionary.AddChild(ScaffoldPermissions.DataDictionary.Delete, L("Permission:DataDictionary.Delete"));

            // 订单管理权限
            var order = scaffoldGroup.AddPermission(
                ScaffoldPermissions.Order.Default,
                L("Permission:Order"));
            order.AddChild(ScaffoldPermissions.Order.Create, L("Permission:Order.Create"));
            order.AddChild(ScaffoldPermissions.Order.Update, L("Permission:Order.Update"));
            order.AddChild(ScaffoldPermissions.Order.Delete, L("Permission:Order.Delete"));
            order.AddChild(ScaffoldPermissions.Order.Export, L("Permission:Order.Export"));
        }

        private static LocalizableString L(string name)
        {
            return LocalizableString.Create<ScaffoldResource>(name);
        }
    }
}

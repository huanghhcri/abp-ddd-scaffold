namespace Scaffold.Core.Permissions
{
    /// <summary>
    /// 权限常量定义
    /// 命名层级：GroupName.Module.Action
    /// </summary>
    public static class ScaffoldPermissions
    {
        public const string GroupName = "Scaffold";

        /// <summary>
        /// 菜单权限（控制前端菜单显隐）
        /// </summary>
        public class Menu
        {
            public const string Default = GroupName + ".Menu";
        }

        /// <summary>
        /// 数据字典功能权限
        /// </summary>
        public class DataDictionary
        {
            public const string Default = GroupName + ".DataDictionary";
            public const string Create = Default + ".Create";
            public const string Update = Default + ".Update";
            public const string Delete = Default + ".Delete";
        }

        /// <summary>
        /// 订单管理功能权限
        /// </summary>
        public class Order
        {
            public const string Default = GroupName + ".Order";
            public const string Create = Default + ".Create";
            public const string Update = Default + ".Update";
            public const string Delete = Default + ".Delete";
            public const string Export = Default + ".Export";
        }
    }
}

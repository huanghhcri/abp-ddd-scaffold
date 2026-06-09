namespace Scaffold.Core
{
    /// <summary>
    /// 全局配置选项
    /// 通过 IOptions&lt;ScaffoldOptions&gt; 注入使用
    /// </summary>
    public class ScaffoldOptions
    {
        /// <summary>
        /// 文件服务根 URL
        /// </summary>
        public string FileRootUrl { get; set; }

        /// <summary>
        /// 公司/项目名称
        /// </summary>
        public string Company { get; set; }
    }
}

using System;

namespace Scaffold.Core.Common
{
    /// <summary>
    /// 通用应用辅助工具类
    /// 提供 URL 拼接、年龄计算、日期工具等常用方法
    /// </summary>
    public static class ApplicationHelper
    {
        /// <summary>
        /// 拼接文件访问 URL
        /// </summary>
        /// <param name="rootUrl">文件服务根 URL</param>
        /// <param name="filePath">相对文件路径</param>
        /// <returns>完整访问 URL</returns>
        public static string GetUrl(string rootUrl, string filePath)
        {
            if (string.IsNullOrWhiteSpace(rootUrl))
                return filePath;

            return $"{rootUrl.TrimEnd('/')}/{filePath.TrimStart('/')}";
        }

        /// <summary>
        /// 根据出生日期计算年龄
        /// </summary>
        /// <param name="birthday">出生日期</param>
        /// <returns>年龄（周岁）</returns>
        public static int CalculateAge(DateTime birthday)
        {
            var today = DateTime.Today;
            var age = today.Year - birthday.Year;
            if (birthday.Date > today.AddYears(-age))
            {
                age--;
            }
            return age;
        }

        /// <summary>
        /// 获取当前时间戳（毫秒）
        /// </summary>
        public static long GetCurrentTimestamp()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }
    }
}

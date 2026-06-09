using System;

namespace Scaffold.Core
{
    public static class ScaffoldConsts
    {
        /// <summary>
        /// 数据库表名前缀
        /// </summary>
        public const string DbTablePrefix = "App";

        /// <summary>
        /// 数据库 Schema（MySQL 可为 null）
        /// </summary>
        public const string DbSchema = null;

        // ==================== 通用字符串长度常量 ====================
        public const int NormalStringLength8 = 8;
        public const int NormalStringLength10 = 10;
        public const int NormalStringLength16 = 16;
        public const int NormalStringLength20 = 20;
        public const int NormalStringLength32 = 32;
        public const int NormalStringLength64 = 64;
        public const int NormalStringLength100 = 100;
        public const int NormalStringLength128 = 128;
        public const int NormalStringLength200 = 200;
        public const int NormalStringLength256 = 256;
        public const int NormalStringLength500 = 500;
        public const int NormalStringLength512 = 512;
        public const int LongStringLength1024 = 1024;
        public const int LongStringLength2000 = 2000;
        public const int LongStringLength2048 = 2048;
        public const int LongStringLength5000 = 5000;
        public const int LongStringLength5120 = 5120;

        // ==================== 业务语义化长度常量 ====================
        public const int MaxNameLength = 64;
        public const int MaxShortNameLength = 16;
        public const int MaxCodeLength = 32;
        public const int MaxFullNameLength = 128;
        public const int MaxShortDescLength = 255;
        public const int MaxImageLength = 255;
        public const int MaxNotesLength = 256;
        public const int MaxComentLength = 1024;
    }
}

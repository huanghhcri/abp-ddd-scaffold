using System;
using System.Collections.Generic;
using System.IO;
using NPOI.HSSF.UserModel;
using NPOI.HSSF.Util;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace Scaffold.Core.Common
{
    /// <summary>
    /// NPOI Excel 导出辅助类（单例模式）
    /// 使用方式：NpoiExcelExportHelper._.ExportXls(...)
    /// </summary>
    public class NpoiExcelExportHelper
    {
        public static readonly NpoiExcelExportHelper _ = new NpoiExcelExportHelper();

        /// <summary>
        /// 创建 HSSFWorkbook 并设置表头样式
        /// </summary>
        public HSSFWorkbook CreateWorkbook(string[] headers, out ISheet sheet)
        {
            var workbook = new HSSFWorkbook();
            sheet = workbook.CreateSheet("Sheet1");

            // 表头样式
            var headerStyle = workbook.CreateCellStyle();
            headerStyle.FillForegroundColor = HSSFColor.Grey25Percent.Index;
            headerStyle.FillPattern = FillPattern.SolidForeground;
            headerStyle.Alignment = HorizontalAlignment.Center;
            headerStyle.BorderBottom = BorderStyle.Thin;
            headerStyle.BorderLeft = BorderStyle.Thin;
            headerStyle.BorderRight = BorderStyle.Thin;
            headerStyle.BorderTop = BorderStyle.Thin;

            var headerFont = workbook.CreateFont();
            headerFont.IsBold = true;
            headerStyle.SetFont(headerFont);

            // 写入表头
            var headerRow = sheet.CreateRow(0);
            for (int i = 0; i < headers.Length; i++)
            {
                var cell = headerRow.CreateCell(i);
                cell.SetCellValue(headers[i]);
                cell.CellStyle = headerStyle;
                sheet.SetColumnWidth(i, 256 * 20); // 列宽 20 字符
            }

            return workbook;
        }

        /// <summary>
        /// 创建数据行
        /// </summary>
        public void CreateRow(ISheet sheet, int rowIndex, string[] values)
        {
            var row = sheet.CreateRow(rowIndex);
            for (int i = 0; i < values.Length; i++)
            {
                row.CreateCell(i).SetCellValue(values[i] ?? string.Empty);
            }
        }

        /// <summary>
        /// 将工作簿保存到文件并返回文件路径
        /// </summary>
        public string SaveToFile(HSSFWorkbook workbook, string directory, string fileName)
        {
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var filePath = Path.Combine(directory, fileName);
            using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(fs);
            }

            return filePath;
        }
    }
}

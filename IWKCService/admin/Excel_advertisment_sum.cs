using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Odbc;
using System.Data;
using System.Collections;
using System.IO;
using OfficeOpenXml;
using IWKCService;

namespace IWKCService.admin
{
    public class Excel_advertisment_sum
    {
        public string create_file_excel(DataTable data_value, string time_report, List<Column> l_col, string report_time, int months, string time)
        {
            DirectoryInfo outputDir = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ExportExcelFile"));
            string file_name = "";
            file_name = string.Format("{0}_{1}", string.Format("{0:yyyy-MM-dd_hh-mm-ss-tt}", DateTime.Now), "TKQC.xlsx");
            FileInfo newFile = new FileInfo(outputDir.FullName + @"\" + file_name);
            using (ExcelPackage package = new ExcelPackage(newFile))
            {
                // Add a worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Data");
                // Add the headers
                // Note: Accessing cells by row index and column index
                create_excel_header(worksheet, l_col, time_report, report_time, months, time);
                int max_col = 1;
                //create_body
                int col = 1;
                int row = 3;
                Dictionary<int, float> dictionary_total = new Dictionary<int, float>();
                List<int> format_col_no = new List<int>();
                List<int> format_col_date = new List<int>();
                List<int> format_col_percent = new List<int>();
                List<int> l_total_col = new List<int>();
                int start_row = 1;
                int end_row = 1;
                if (data_value != null)
                {
                    start_row = row + 1;
                    for (int i = 0; i <= data_value.Rows.Count - 1; i++)
                    {
                        col = 1;
                        row += 1;
                        try
                        {
                            foreach (Column obj_col in l_col)
                            {
                                worksheet.Cells[row, col].Value = data_value.Rows[i][obj_col.code];
                                if (obj_col.type_data == "total")
                                {
                                    if (!format_col_no.Contains(col))
                                        format_col_no.Add(col);
                                    if (!l_total_col.Contains(col))
                                        l_total_col.Add(col);
                                    //if (data_value.Rows[i][obj_col.code] != DBNull.Value)
                                    //{
                                    //    if (!dictionary_total.ContainsKey(col))
                                    //        dictionary_total.Add(col, float.Parse(data_value.Rows[i][obj_col.code].ToString()));
                                    //    else
                                    //    {
                                    //        float total = dictionary_total[col];
                                    //        total += float.Parse(data_value.Rows[i][obj_col.code].ToString());
                                    //        dictionary_total[col] = total;
                                    //    }
                                    //}

                                }
                                else
                                {
                                    if (obj_col.type == "date")
                                    {
                                        if (!format_col_date.Contains(col))
                                            format_col_date.Add(col);
                                    }
                                    else if (obj_col.code.Contains("_per"))
                                    {
                                        if (data_value.Rows[i][obj_col.code] != DBNull.Value)
                                        {
                                            worksheet.Cells[row, col].Value = Math.Round(float.Parse(data_value.Rows[i][obj_col.code].ToString()) / 100,4);
                                            if (!format_col_percent.Contains(col))
                                                format_col_percent.Add(col);
                                        }
                                    }
                                }
                                col += 1;

                            }
                            for (int m = 1; m <= months; m++)
                            {
                                worksheet.Cells[row, col].Value = data_value.Rows[i]["month_" + m.ToString()];
                                if (!format_col_no.Contains(col))
                                    format_col_no.Add(col);
                                if (!l_total_col.Contains(col))
                                    l_total_col.Add(col);
                                //if (data_value.Rows[i]["month_" + m.ToString()] != DBNull.Value)
                                //{
                                //    if (!dictionary_total.ContainsKey(col))
                                //        dictionary_total.Add(col, float.Parse(data_value.Rows[i]["month_" + m.ToString()].ToString()));
                                //    else
                                //    {
                                //        float total = dictionary_total[col];
                                //        total += float.Parse(data_value.Rows[i]["month_" + m.ToString()].ToString());
                                //        dictionary_total[col] = total;
                                //    }
                                //}
                                col += 1;
                            }
                            max_col = col;
                        }
                        finally
                        {
                        }
                    }
                }
                // end create body
                //Set giá trị total
                end_row = row;
                row += 1;
                foreach (int i_col in l_total_col)
                {
                    worksheet.Cells[row, i_col].Formula = string.Format("SUM({0}:{1})", worksheet.Cells[start_row, i_col].Address, worksheet.Cells[end_row, i_col].Address);
                }
                //row += 1;
                //for (int i = 0; i <= l_col.Count() + months; i++)
                //{
                //    if (dictionary_total.ContainsKey(i))
                //    {
                //        worksheet.Cells[row, i].Value = dictionary_total[i];
                //    }
                //}

                // Set font, style, format cho tất cả giá trị

                using (var range = worksheet.Cells[3, 1, row, max_col - 1])
                {
                    System.Drawing.Font font = new System.Drawing.Font("Arial", 9);
                    range.Style.Font.SetFromFont(font);
                    var border = range.Style.Border;
                    border.Top.Style = border.Left.Style = border.Bottom.Style = border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                }
                common_function.format_value_folow_list_colum(worksheet, 2, row, format_col_no, "#,##0");
                common_function.format_value_folow_list_colum(worksheet, 2, row, format_col_date, "dd/mm/yyyy");
                common_function.format_value_folow_list_colum(worksheet, 2, row, format_col_percent, "0.00%;;");

                worksheet.Cells[1, 1, 3, max_col - 1].Style.Font.Bold = true;
                worksheet.Cells[row, 1, row, max_col - 1].Style.Font.Bold = true;
                worksheet.Cells.AutoFitColumns(0);
                package.Save();
            }
            return file_name;
        }
        public bool create_excel_header(ExcelWorksheet worksheet, List<Column> l_col, string time_report, string report_time, int months, string time)
        {
            int col = 1;
            int row = 3;
            worksheet.Cells[1, 1].Value = "Tổng kết quảng cáo";
            worksheet.Cells[1, 1, 1, l_col.Count + months].Merge = true;
            worksheet.Cells[1, 1, 1, l_col.Count + months].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            
            worksheet.Cells[2, 1, 2, l_col.Count + months].Merge = true;
            worksheet.Cells[2, 1, 2, l_col.Count + months].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            foreach (Column obj_col in l_col)
            {
                worksheet.Cells[row, col].Value = obj_col.name;
                col += 1;
            }
            if (report_time == "month")
                report_time = "Tháng";
            else if (report_time == "year")
                report_time = "Năm";
            else if (report_time == "quarter")
                report_time = "Quý";
            foreach (string header_name in time.Split(';'))
            {
                time_report += report_time + " " + header_name + ";";
                worksheet.Cells[row, col].Value = report_time + " " + header_name;
                col += 1;
            }
            worksheet.Cells[2, 1].Value = time_report;
            return true;
        }
    }
}
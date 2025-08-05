using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using OfficeOpenXml;
using System.Data;
using System.Collections;
using System.IO;
using OfficeOpenXml;
using IWKCService;
using OfficeOpenXml.Style;

namespace IWKCService.export
{
    public class export_file_bao_cao_chung_tu
    {
        public string create_file_excel(DataTable data_value)
        {
            DirectoryInfo outputDir = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ExportExcelFile"));
            string file_name = "";
            DateTime thoigian = DateTime.Now;
            file_name = string.Format("{0}_{1}", string.Format("{0:yyyy-MM-dd_hh-mm-ss-tt}", DateTime.Now), "baocao_chung_tu_tong_hop.xlsx");
            FileInfo newFile = new FileInfo(outputDir.FullName + @"\" + file_name);
            using (ExcelPackage package = new ExcelPackage(newFile))
            {
                // Add a worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Data");
                // Add the headers
                // Note: Accessing cells by row index and column index
                System.Drawing.Font font_all = new System.Drawing.Font("Arial", 9);
                int row = 12;
                create_excel_header(thoigian, worksheet, font_all);
                
                int max_col = 1;
                //create_body
                int col = 1;
                int start_row_value = row + 1;
                int row_detail_i = 1;
                int stt = 1;
                int total_chung_tu = 0;
                if (data_value != null)
                {
                    int i = 0;
                    while (i < data_value.Rows.Count)
                    {
                        col = 1;
                        row += 1;
                        stt = 1;
                        int j = i;
                        bool cont = true;
                        string ten_phong_i = data_value.Rows[i]["tenphong"].ToString();
                        worksheet.Cells[string.Format("B{0}", row)].Value = string.Format("Phòng {0}", ten_phong_i);
                        worksheet.Cells[string.Format("A{0}:P{0}", row)].Style.Font.SetFromFont(font_all);
                        worksheet.Cells[string.Format("B{0}", row)].Style.Font.Bold = true;
                        worksheet.Cells[string.Format("B{0}", row)].Style.Font.UnderLine = true;
                        worksheet.Cells[string.Format("B{0}:M{0}", row)].Merge = true;
                        row += 1;
                        row_detail_i = row;
                        while (j < data_value.Rows.Count & cont)
                        {
                            try
                            {
                                worksheet.Cells[row, col].Value = stt;
                                col += 1;
                                worksheet.Cells[row, col].Value = common_function.convert_date_time_to_string_dd_mm_yyyy(Convert.ToDateTime(data_value.Rows[j]["datadate"])); // char
                                col += 1;
                                if (data_value.Rows[j]["date_ps"] == DBNull.Value)
                                {
                                    worksheet.Cells[row, col].Value = "";
                                }
                                else
                                {
                                    worksheet.Cells[row, col].Value = common_function.convert_date_time_to_string_dd_mm_yyyy(Convert.ToDateTime(data_value.Rows[j]["date_ps"])); // char
                                }
                                col += 1;
                                worksheet.Cells[row, col].Value = data_value.Rows[j]["manguoinhap"].ToString(); // char
                                col += 1;
                                worksheet.Cells[row, col].Value = data_value.Rows[j]["tennguoinhap"].ToString(); // char
                                col += 1;
                                worksheet.Cells[row, col].Value = data_value.Rows[j]["company_name"].ToString(); // char
                                col += 1;
                                worksheet.Cells[row, col].Value = data_value.Rows[j]["amount"]; // char
                                col += 1;
                                worksheet.Cells[row, col].Value = data_value.Rows[j]["tiente"].ToString(); // char
                                col += 1;
                                worksheet.Cells[row, col].Value = data_value.Rows[j]["seq"].ToString(); // char
                                col += 1;
                                worksheet.Cells[row, col].Value = data_value.Rows[j]["content"].ToString(); // char
                                col += 1;
                                worksheet.Cells[row, col].Value = data_value.Rows[j]["manvbs"].ToString(); // char
                                col += 1;
                                worksheet.Cells[row, col].Value = data_value.Rows[j]["tennvbs"].ToString(); // char
                                col += 1;
                                worksheet.Cells[row, col].Value = data_value.Rows[j]["tenphong"]; // number
                                col += 1;
                                worksheet.Cells[row, col].Value = data_value.Rows[j]["ct_count"]; // number
                                total_chung_tu += Convert.ToInt32((data_value.Rows[j]["ct_count"] == DBNull.Value)? "0" : data_value.Rows[j]["ct_count"]);
                                col += 1;
                                worksheet.Cells[row, col].Value = data_value.Rows[j]["is_bosung"]; // number
                                col += 1;
                                if (data_value.Rows[j]["date_bs"].ToString() != "")
                                {
                                    worksheet.Cells[row, col].Value = common_function.convert_date_time_to_string_dd_mm_yyyy(Convert.ToDateTime(data_value.Rows[j]["date_bs"])); // nummber %
                                }
                                else
                                {
                                    worksheet.Cells[row, col].Value = "";
                                }
                                col += 1;
                            }
                            finally
                            {
                            }
                            j++;
                            worksheet.Cells[string.Format("A{0}:P{0}",row)].Style.Font.SetFromFont(font_all);
                            if (j< data_value.Rows.Count)
                            {
                                string ten_phong_j = data_value.Rows[j]["tenphong"].ToString();
                                if (ten_phong_i != ten_phong_j)
                                {
                                    cont = false;
                                    row += 1;
                                    worksheet.Cells[string.Format("B{0}", row)].Value = string.Format("Tổng phòng {0}", ten_phong_i);
                                    worksheet.Cells[string.Format("B{0}:M{0}", row)].Merge = true;
                                    worksheet.Cells[row, 14].Formula = string.Format("SUM(N{0}:N{1})", row_detail_i, row - 1);
                                    worksheet.Cells[string.Format("A{0}:P{0}", row)].Style.Font.SetFromFont(font_all);
                                    worksheet.Cells[string.Format("A{0}:P{0}", row)].Style.Font.Bold = true;
                                    worksheet.Cells[string.Format("A{0}:P{0}", row)].Style.Font.Italic = true;
                                    worksheet.Cells[string.Format("B{0}", row)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                    i = j;
                                }
                                else
                                {
                                    row += 1;
                                    col = 1;
                                    stt += 1;
                                }
                            }
                            else
                            {
                                cont = false;
                                row += 1;
                                worksheet.Cells[string.Format("B{0}", row)].Value = string.Format("Tổng phòng {0}", ten_phong_i);
                                worksheet.Cells[string.Format("B{0}:M{0}", row)].Merge = true;
                                worksheet.Cells[row, 14].Formula = string.Format("SUM(N{0}:N{1})", row_detail_i, row - 1);
                                worksheet.Cells[string.Format("A{0}:P{0}", row)].Style.Font.SetFromFont(font_all);
                                worksheet.Cells[string.Format("A{0}:P{0}", row)].Style.Font.Bold = true;
                                worksheet.Cells[string.Format("A{0}:P{0}", row)].Style.Font.Italic = true;
                                worksheet.Cells[string.Format("B{0}", row)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                i = j;
                            }
                        }
                    }
                    max_col = col;
                }
                // end create body
                //Set giá trị total
                row += 1;
                worksheet.Cells[string.Format("B{0}", row)].Value = string.Format("Tất cả các phòng");
                worksheet.Cells[string.Format("B{0}:M{0}", row)].Merge = true;
                worksheet.Cells[string.Format("A{0}:P{0}", row)].Style.Font.Bold = true;
                worksheet.Cells[string.Format("A{0}:P{0}", row)].Style.Font.Italic = true;
                worksheet.Cells[string.Format("B{0}", row)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                worksheet.Cells[row, 14].Value = total_chung_tu;
                row += 3;
                worksheet.Cells[string.Format("J{0}", row)].Value = "TRƯỞNG PHÒNG";
                // Set font, style, format cho tất cả giá trị
                common_function.format_value_folow_colum(worksheet, row, new int[] { 7}, "0.00");
                common_function.format_value_folow_colum(worksheet, row, new int[] { 7}, "#,##0");
                worksheet.Cells[12, 1, 12, max_col].Style.Font.Bold = true;
                //worksheet.Cells[row, 1, row, max_col].Style.Font.Bold = true;
                worksheet.Cells[string.Format("A12:P{0}", row - 2)].AutoFitColumns(0);
                worksheet.Column(6).Width = 25;
                worksheet.Column(10).Width = 25;
                worksheet.Cells[string.Format("A12:P{0}", row - 1)].Style.WrapText = true;
                worksheet.Cells[string.Format("A12:P{0}", row - 3)].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                worksheet.Cells[string.Format("A12:P{0}", row - 3)].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                worksheet.Cells[string.Format("A12:P{0}", row - 3)].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                worksheet.Cells[string.Format("A12:P{0}", row - 3)].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                // End Set font cho tất cả giá trị
                // Setting some document properties

                // set some custom property values
                package.Save();
            }
            return outputDir.FullName + @"\" + file_name;
        }

        public string export_file_thau_chi_thu_no(DataTable data_value)
        {
            DirectoryInfo outputDir = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ExportExcelFile"));
            string file_name = "";
            DateTime thoigian = DateTime.Now;
            file_name = string.Format("{0}_{1}", string.Format("{0:yyyy-MM-dd_hh-mm-ss-tt}", DateTime.Now), "de_nghi_thu_no.xlsx");
            FileInfo newFile = new FileInfo(outputDir.FullName + @"\" + file_name);
            using (ExcelPackage package = new ExcelPackage(newFile))
            {
                // Add a worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Data");
                // Add the headers
                // Note: Accessing cells by row index and column index
                System.Drawing.Font font_all = new System.Drawing.Font("Arial", 9);
                int row = 11;
                create_excel_header_thuno_thua_chi(thoigian, worksheet, font_all);
                int max_col = 1;
                //create_body
                int col = 1;
                int start_row_value = row + 1;
                int stt = 1;
                if (data_value != null)
                {
                    int i = 0;
                    while (i < data_value.Rows.Count)
                    {
                        col = 1;
                        row += 1;
                        worksheet.Cells[row, col].Value = stt;
                        col += 1;
                        worksheet.Cells[row, col].Value = data_value.Rows[i]["cifno"].ToString(); // char
                        col += 1;
                        worksheet.Cells[row, col].Value = data_value.Rows[i]["hoten"].ToString(); // char
                        col += 1;
                        worksheet.Cells[row, col].Value = data_value.Rows[i]["acctno"].ToString(); // char
                        col += 1;
                        worksheet.Cells[row, col].Value = data_value.Rows[i]["sotien_lai_phai_thu"]; // char
                        col += 1;
                        worksheet.Cells[row, col].Value = data_value.Rows[i]["acctno_tt"].ToString(); // char
                        col += 1;
                        worksheet.Cells[row, col].Value = "Thu lãi thấu chi"; // char
                        worksheet.Cells[string.Format("A{0}:G{0}", row)].Style.Font.SetFromFont(font_all);
                        i += 1;
                        stt += 1;
                    }
                    max_col = col;
                }
                // end create body
                //Set giá trị total
                row += 2;
                worksheet.Cells[string.Format("E{0}", row)].Value = string.Format("TP.HCM, ngày {0} tháng {1} năm {2}", thoigian.Day, thoigian.Month, thoigian.Year);
                worksheet.Cells[string.Format("E{0}:G{0}", row)].Style.Font.SetFromFont(font_all);
                worksheet.Cells[string.Format("E{0}:G{0}", row)].Merge = true;
                worksheet.Cells[string.Format("E{0}:G{0}", row)].Style.Font.Italic = true;
                worksheet.Cells[string.Format("E{0}", row)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                row += 1;
                worksheet.Cells[string.Format("A{0}", row)].Value = "CB QHKH";
                worksheet.Cells[string.Format("A{0}:D{0}", row)].Style.Font.SetFromFont(font_all);
                worksheet.Cells[string.Format("A{0}:D{0}", row)].Merge = true;
                worksheet.Cells[string.Format("A{0}:D{0}", row)].Style.Font.Bold = true;
                worksheet.Cells[string.Format("A{0}", row)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                worksheet.Cells[string.Format("E{0}", row)].Value = "Lãnh đạo Phòng QHKH";
                worksheet.Cells[string.Format("E{0}:G{0}", row)].Style.Font.SetFromFont(font_all);
                worksheet.Cells[string.Format("E{0}:G{0}", row)].Merge = true;
                worksheet.Cells[string.Format("E{0}:G{0}", row)].Style.Font.Bold = true;
                worksheet.Cells[string.Format("E{0}", row)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                row += 1;
                worksheet.Cells[string.Format("A{0}", row)].Value = "(ký, ghi rõ họ tên)";
                worksheet.Cells[string.Format("A{0}:D{0}", row)].Style.Font.SetFromFont(font_all);
                worksheet.Cells[string.Format("A{0}:D{0}", row)].Merge = true;
                worksheet.Cells[string.Format("A{0}:D{0}", row)].Style.Font.Bold = true;
                worksheet.Cells[string.Format("A{0}", row)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                worksheet.Cells[string.Format("E{0}", row)].Value = string.Format("(ký, ghi rõ họ tên)");
                worksheet.Cells[string.Format("E{0}:G{0}", row)].Style.Font.SetFromFont(font_all);
                worksheet.Cells[string.Format("E{0}:G{0}", row)].Merge = true;
                worksheet.Cells[string.Format("E{0}:G{0}", row)].Style.Font.Italic = true;
                worksheet.Cells[string.Format("E{0}", row)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                // Set font, style, format cho tất cả giá trị
                common_function.format_value_folow_colum(worksheet, row, new int[] { 5 }, "#,##0");
                //worksheet.Cells[row, 1, row, max_col].Style.Font.Bold = true;
                worksheet.Cells[string.Format("A12:G{0}", row - 2)].AutoFitColumns(0);
                worksheet.Column(1).Width = 5;
                worksheet.Column(6).Width = 15;
                worksheet.Cells[string.Format("A10:G{0}", row - 1)].Style.WrapText = true;
                worksheet.Cells[string.Format("A10:G{0}", row - 4)].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                worksheet.Cells[string.Format("A10:G{0}", row - 4)].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                worksheet.Cells[string.Format("A10:G{0}", row - 4)].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                worksheet.Cells[string.Format("A10:G{0}", row - 4)].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                // End Set font cho tất cả giá trị
                // Setting some document properties
                // set some custom property values
                package.Save();
            }
            return outputDir.FullName + @"\" + file_name;
        }

        public string export_file_raw_data(DataTable data_value)
        {
            DirectoryInfo outputDir = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ExportExcelFile"));
            string file_name = "";
            DateTime thoigian = DateTime.Now;
            file_name = string.Format("{0}_{1}", string.Format("{0:yyyy-MM-dd_hh-mm-ss-tt}", DateTime.Now), "raw_data.xlsx");
            FileInfo newFile = new FileInfo(outputDir.FullName + @"\" + file_name);
            using (ExcelPackage package = new ExcelPackage(newFile))
            {
                // Add a worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Data");
                // Add the headers
                // Note: Accessing cells by row index and column index
                System.Drawing.Font font_all = new System.Drawing.Font("Arial", 9);
                int row = 11;
                worksheet.Cells["A1"].LoadFromDataTable(data_value, true);
                worksheet.Cells.Style.Font.SetFromFont(font_all);
                //worksheet.Cells.AutoFitColumns();
                // End Set font cho tất cả giá trị
                // Setting some document properties
                // set some custom property values
                package.Save();
            }
            return outputDir.FullName + @"\" + file_name;
        }

        public string export_file_dang_ky_danh_muc_ky_thuat(Dictionary<string, string> dictRequest, DataTable data_header,
    DataTable data_detail, DataTable data_detail_2, string datadate)
        {
            DirectoryInfo outputDir = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ExportExcelFile"));
            DirectoryInfo templateDir = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TemplateFile"));
            string file_name_template = dictRequest["file_name_template"];
            file_name_template = file_name_template.Trim();
            string file_name = "";
            DateTime thoigian = DateTime.Now;
            file_name = string.Format("{0}_{1:yyyyMMdd_HHmmssfff}.xlsx", file_name_template.Substring(0, file_name_template.Length - 5), thoigian);
            string full_file_name_template_use = outputDir.FullName + @"\" + file_name;
            string full_file_name_template_cur = templateDir.FullName + @"\" + file_name_template;
            System.IO.File.Copy(full_file_name_template_cur, full_file_name_template_use, true);
            //FileInfo newFile = new FileInfo(outputDir.FullName + @"\" + file_name);
            FileInfo templateFile = new FileInfo(full_file_name_template_use);

            using (ExcelPackage package = new ExcelPackage(templateFile))
            {
                // Add a worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets["Data"];
                //package.Workbook.Worksheets.Copy()
                // Add the headers
                // Note: Accessing cells by row index and column index
                int TotalRowTemplate_detail = 4;
                int TotalRowTemplate_detail_2 = 2;
                int TotalRow = data_detail.Rows.Count;
                if (TotalRow < 4)
                {
                    worksheet.DeleteRow(TotalRow + 2, 4 - TotalRow);
                }
                int StatIndex = 2;
                int RowTemplateStyle = 2;
                if (data_detail.Rows.Count > 0)
                {

                    if (TotalRow > TotalRowTemplate_detail)
                    {
                        int total_dong = TotalRow - TotalRowTemplate_detail;
                        worksheet.InsertRow(StatIndex + TotalRowTemplate_detail, total_dong, RowTemplateStyle);
                    }
                }
                System.Drawing.Font font_all = new System.Drawing.Font("Calibri", 10);
                int row = 2;
                //worksheet.Cells[row, 1].Value = data_header.Rows[0]["buyer_info"];
                //worksheet.Cells[row, 6].Value = data_header.Rows[0]["address_to"];
                //worksheet.Cells[12, 17].Value = data_header.Rows[0]["country_to"];

                //int num_row = data_detail.Rows.Count;
                //string[] a_date = datadate.Split('-');
                //DateTime date_xuat = new DateTime(Convert.ToInt32(a_date[0]), Convert.ToInt32(a_date[1]), Convert.ToInt32(a_date[2]));
                //worksheet.Cells[5, 18].Value = string.Format("{0:dd/MM/yyyy}", date_xuat);
                //worksheet.InsertRow(25, 1, 24);
                //worksheet.InsertRow(25, 10, 22);
                //worksheet.DeleteRow(25);
                //worksheet.Cells[26, 5].Value = "VÕ ANH CẦU";
                int max_col = 1;
                //create_body
                int col = 1;
                row = StatIndex - 1;
                int stt = 1;
                if (data_detail != null)
                {
                    int i = 0;
                    while (i < data_detail.Rows.Count)
                    {
                        col = 1;
                        row += 1;
                        worksheet.Cells[row, col].Value = stt; // number;
                        col += 1;
                        worksheet.Cells[row, col].Value = data_detail.Rows[i]["code_xnghiem"]; // number
                        col += 1;
                        worksheet.Cells[row, col].Value = data_detail.Rows[i]["ten_xnghiem"]; // number
                        col += 1;
                        worksheet.Cells[row, col].Value = data_detail.Rows[i]["is_dm_3148"].ToString(); // char
                        col += 1;
                        worksheet.Cells[row, col].Value = data_detail.Rows[i]["is_phe_duyet"]; // number
                        col += 1;
                        worksheet.Cells[row, col].Value = data_detail.Rows[i]["is_tkhai_pxn"]; // number
                        col += 1;
                        worksheet.Cells[row, col].Value = data_detail.Rows[i]["is_not_tkhai_pxn"]; // number
                        col += 1;
                        worksheet.Cells[row, col].Value = data_detail.Rows[i]["is_noi_kiem"]; // number
                        col += 1;
                        worksheet.Cells[row, col].Value = data_detail.Rows[i]["is_ngoai_kiem"]; // number
                        col += 1;
                        worksheet.Cells[row, col].Value = data_detail.Rows[i]["is_ss_lphong"]; // number
                        col += 1;
                        worksheet.Cells[row, col].Value = data_detail.Rows[i]["is_tdinh_pp"]; // number
                        col += 1;
                        worksheet.Cells[row, col].Value = data_detail.Rows[i]["is_xn_ngoai"]; // number
                        col += 1;
                        worksheet.Cells[row, col].Value = data_detail.Rows[i]["is_lien_thong"]; // number
                        col += 1;
                        i += 1;
                        stt += 1;
                    }
                    row += 1;
                    col = 3;
                    worksheet.Cells[row, col].Formula = string.Format("COUNTIF(C2:C{0}, \"X\")", row - 1); // number;
                    col += 1;
                    worksheet.Cells[row, col].Formula = string.Format("COUNTIF(D2:D{0}, \"X\")", row - 1); // number;
                    col += 1;
                    worksheet.Cells[row, col].Formula = string.Format("COUNTIF(E2:E{0}, \"X\")", row - 1); // number;
                    col += 1;
                    worksheet.Cells[row, col].Formula = string.Format("COUNTIF(F2:F{0}, \"X\")", row - 1); // number;
                    col += 1;
                    worksheet.Cells[row, col].Formula = string.Format("COUNTIF(G2:G{0}, \"X\")", row - 1); // number;
                    col += 1;
                    worksheet.Cells[row, col].Formula = string.Format("COUNTIF(H2:H{0}, \"X\")", row - 1); // number;
                    col += 1;
                    worksheet.Cells[row, col].Formula = string.Format("COUNTIF(I2:I{0}, \"X\")", row - 1); // number;
                    col += 1;
                    worksheet.Cells[row, col].Formula = string.Format("COUNTIF(J2:J{0}, \"X\")", row - 1); // number;
                    col += 1;
                    worksheet.Cells[row, col].Formula = string.Format("COUNTIF(K2:K{0}, \"X\")", row - 1); // number;
                    col += 1;
                    worksheet.Cells[row, col].Formula = string.Format("COUNTIF(L2:L{0}, \"X\")", row - 1); // number;
                    col += 1;
                    worksheet.Cells[row, col].Formula = string.Format("COUNTIF(M2:M{0}, \"X\")", row - 1); // number;
                    col += 1;
                }
                if (data_detail_2 != null)
                {
                    int i = 0;
                    row = 1;
                    while (i < data_detail_2.Rows.Count)
                    {
                        col = 6;
                        row += 1;
                        worksheet.Cells[row, col].Value = data_detail_2.Rows[i]["colorway_no"].ToString(); // number
                        col += 1;
                        worksheet.Cells[row, col].Value = data_detail_2.Rows[i]["size_xs"]; // number
                        col += 1;
                        worksheet.Cells[row, col].Value = data_detail_2.Rows[i]["size_s"]; // number
                        col += 1;
                        worksheet.Cells[row, col].Value = data_detail_2.Rows[i]["size_m"]; // number
                        col += 1;
                        worksheet.Cells[row, col].Value = data_detail_2.Rows[i]["size_l"]; // number
                        col += 1;
                        worksheet.Cells[row, col].Value = data_detail_2.Rows[i]["size_xl"]; // number
                        col += 1;
                        worksheet.Cells[row, col].Value = data_detail_2.Rows[i]["size_2xl"]; // number
                        col += 1;
                        worksheet.Cells[row, col].Value = data_detail_2.Rows[i]["size_3xl"]; // number
                        col += 1;
                        worksheet.Cells[row, col].Value = data_detail_2.Rows[i]["total"]; // number
                        i += 1;
                        stt += 1;
                    }
                }
                //// end create body
                ////Set giá trị total
                //row += 1;
                //worksheet.Cells[row, 6].Formula = string.Format("=SUM(F{0}:F{1})", 10, num_row + 9);
                //worksheet.Cells[string.Format("A10:G{0}", num_row + 10)].AutoFitColumns(0);
                package.Save();
            }
            //return outputDir.FullName + @"\" + file_name;
            return full_file_name_template_use;
        }

        public string create_file_exce_raw_data(DataTable data_value)
        {
            DirectoryInfo outputDir = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ExportExcelFile"));
            string file_name = "";
            DateTime thoigian = DateTime.Now;
            file_name = string.Format("{0}_{1}", string.Format("{0:yyyy-MM-dd_hh-mm-ss-tt}", DateTime.Now), "baocao_chung_tu_data.xlsx");
            FileInfo newFile = new FileInfo(outputDir.FullName + @"\" + file_name);
            using (ExcelPackage package = new ExcelPackage(newFile))
            {
                // Add a worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Data");
                // Add the headers
                // Note: Accessing cells by row index and column index
                System.Drawing.Font font_all = new System.Drawing.Font("Arial", 9);
                int row = 1;
                create_excel_header_data(thoigian, worksheet, font_all);

                int max_col = 1;
                //create_body
                int col = 1;
                int start_row_value = row + 1;
                int stt = 1;
                int total_chung_tu = 0;
                if (data_value != null)
                {
                    int j = 0;
                    while (j < data_value.Rows.Count)
                    {
                        col = 1;
                        row += 1;
                        try
                        {
                            worksheet.Cells[row, col].Value = stt;
                            col += 1;
                            worksheet.Cells[row, col].Value = common_function.convert_date_time_to_string_dd_mm_yyyy(Convert.ToDateTime(data_value.Rows[j]["datadate"])); // char
                            col += 1;
                            if (data_value.Rows[j]["date_ps"] == DBNull.Value)
                            {
                                worksheet.Cells[row, col].Value = "";
                            }
                            else
                            {
                                worksheet.Cells[row, col].Value = common_function.convert_date_time_to_string_dd_mm_yyyy(Convert.ToDateTime(data_value.Rows[j]["date_ps"])); // char
                            }
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[j]["manguoinhap"].ToString(); // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[j]["tennguoinhap"].ToString(); // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[j]["company_name"].ToString(); // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[j]["amount"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[j]["tiente"].ToString(); // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[j]["seq"].ToString(); // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[j]["content"].ToString(); // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[j]["manvbs"].ToString(); // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[j]["tennvbs"].ToString(); // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[j]["tenphong"]; // number
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[j]["ct_count"]; // number
                            total_chung_tu += Convert.ToInt32((data_value.Rows[j]["ct_count"] == DBNull.Value) ? "0" : data_value.Rows[j]["ct_count"]);
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[j]["is_bosung"]; // number
                            col += 1;
                            if (data_value.Rows[j]["date_bs"].ToString() != "")
                            {
                                worksheet.Cells[row, col].Value = common_function.convert_date_time_to_string_dd_mm_yyyy(Convert.ToDateTime(data_value.Rows[j]["date_bs"])); // nummber %
                            }
                            else
                            {
                                worksheet.Cells[row, col].Value = "";
                            }
                            col += 1;
                        }
                        finally
                        {
                        }
                        stt += 1;
                        j++;
                    }
                    max_col = col;
                }
                // Set font, style, format cho tất cả giá trị
                common_function.format_value_folow_colum(worksheet, row, new int[] { 7 }, "0.00");
                common_function.format_value_folow_colum(worksheet, row, new int[] { 7 }, "#,##0");
                worksheet.Cells[string.Format("A1:P{0}", row)].Style.Font.SetFromFont(font_all);
                worksheet.Cells[1, 1, 1, max_col].Style.Font.Bold = true;
                worksheet.Cells[string.Format("A1:P{0}", row)].AutoFitColumns(0);
                worksheet.Column(6).Width = 25;
                worksheet.Column(10).Width = 25;
                worksheet.Cells[string.Format("A1:P{0}", row)].Style.WrapText = true;
                worksheet.Cells[string.Format("A1:P{0}", row)].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                worksheet.Cells[string.Format("A1:P{0}", row)].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                worksheet.Cells[string.Format("A1:P{0}", row)].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                worksheet.Cells[string.Format("A1:P{0}", row)].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                // End Set font cho tất cả giá trị
                // Setting some document properties

                // set some custom property values
                package.Save();
            }
            return outputDir.FullName + @"\" + file_name;
        }
        public bool create_excel_header(DateTime thoigian, ExcelWorksheet worksheet, System.Drawing.Font font_all)
        {
            worksheet.Cells["F1"].Value = string.Format("BẢNG KÊ CHỨNG TỪ CẦN BỔ SUNG ĐẾN NGÀY {0:dd/MM/yyyy}",thoigian);
            worksheet.Cells["F1:M2"].Merge = true;
            worksheet.Cells["E3"].Value = "Kính gửi:";
            worksheet.Cells["F3"].Value = "Ban Giám Đốc";
            worksheet.Cells["F4"].Value = "Các bộ phận liên quan";
            worksheet.Cells["E6"].Value = "Đề nghị các phòng hỗ trợ hoàn thiện trong thời gian sớm nhất để phòng DV1 thực hiện nhập kho chứng từ theo quy định.";
            worksheet.Cells["E7"].Value = string.Format("Dữ liệu cập nhật đến: {0:HH}H{0:mm} ngày {0:dd/MM/yyyy}",thoigian);
            worksheet.Cells["E8"].Value = "* Lưu ý:";
            worksheet.Cells["E9"].Value = "Sai sót liên quan đến số tiền/tài khoản hạch toán:xử lý ngay khi nhận được thông báo";
            worksheet.Cells["E10"].Value = "Sai sót khác: thực hiện trong 5 ngày làm từ ngày nhận thông báo lỗi";
            using (var range = worksheet.Cells[1, 1, 11, 15])
            {
                System.Drawing.Font font = new System.Drawing.Font("Arial", 9);
                range.Style.Font.SetFromFont(font);
            }
            worksheet.Cells[string.Format("A{0}:P{0}", 11)].Style.Font.SetFromFont(font_all);
            worksheet.Cells["F1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Cells["F1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            worksheet.Cells["F1"].Style.Font.Bold = true;
            worksheet.Cells["F1"].Style.Font.Size = 16;
            int col = 1;
            int row = 12;
            worksheet.Cells[row, col].Value = "STT";
            col += 1;
            worksheet.Cells[row, col].Value = "Ngày nhập";
            col += 1;
            worksheet.Cells[row, col].Value = "Ngày phát sinh";
            col += 1;
            worksheet.Cells[row, col].Value = "Mã người nhập";
            col += 1;
            worksheet.Cells[row, col].Value = "Tên người nhập";
            col += 1;
            worksheet.Cells[row, col].Value = "Tên công ty";
            col += 1;
            worksheet.Cells[row, col].Value = "Số tiền";
            col += 1;
            worksheet.Cells[row, col].Value = "Tiền tệ";
            col += 1;
            worksheet.Cells[row, col].Value = "SEQ";
            col += 1;
            worksheet.Cells[row, col].Value = "Nội dung NV";
            col += 1;
            worksheet.Cells[row, col].Value = "Mã NV BS";
            col += 1;
            worksheet.Cells[row, col].Value = "Tên NV BS";
            col += 1;
            worksheet.Cells[row, col].Value = "Phòng";
            col += 1;
            worksheet.Cells[row, col].Value = "SL CT";
            col += 1;
            worksheet.Cells[row, col].Value = "Bổ sung";
            col += 1;
            worksheet.Cells[row, col].Value = "Ngày BS";
            return true;
        }

        public bool create_excel_header_thuno_thua_chi(DateTime thoigian, ExcelWorksheet worksheet, System.Drawing.Font font_all)
        {
            worksheet.Cells["D2"].Value = string.Format("CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM");
            worksheet.Cells[string.Format("D2")].Style.Font.SetFromFont(font_all);
            worksheet.Cells["D2:G2"].Merge = true;
            worksheet.Cells["D2:G2"].Style.Font.Bold = true;
            worksheet.Cells[string.Format("D2")].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            worksheet.Cells["D3"].Value = string.Format(" Độc lập – Tự do – Hạnh phúc");
            worksheet.Cells[string.Format("D3")].Style.Font.SetFromFont(font_all);
            worksheet.Cells["D3:G3"].Merge = true;
            worksheet.Cells["D3:G3"].Style.Font.Bold = true;
            worksheet.Cells[string.Format("D3")].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            worksheet.Cells["A2"].Value = string.Format("NGÂN HÀNG TMCP ĐẦU TƯ");
            worksheet.Cells[string.Format("A2")].Style.Font.SetFromFont(font_all);
            worksheet.Cells["A2:C2"].Merge = true;
            worksheet.Cells["A2:C2"].Style.Font.Bold = true;
            worksheet.Cells[string.Format("A2")].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            worksheet.Cells["A3"].Value = string.Format("VÀ PHÁT TRIỂN VIỆT NAM");
            worksheet.Cells[string.Format("A3")].Style.Font.SetFromFont(font_all);
            worksheet.Cells["A3:C3"].Merge = true;
            worksheet.Cells["A3:C3"].Style.Font.Bold = true;
            worksheet.Cells[string.Format("A3")].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            worksheet.Cells["A4"].Value = string.Format("CHI NHÁNH TP HỒ CHÍ MINH");
            worksheet.Cells[string.Format("A4")].Style.Font.SetFromFont(font_all);
            worksheet.Cells["A4:C4"].Merge = true;
            worksheet.Cells["A4:C4"].Style.Font.Bold = true;
            worksheet.Cells[string.Format("A4")].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            worksheet.Cells["A6"].Value = "GIẤY ĐỀ NGHỊ THU NỢ THẤU CHI";
            worksheet.Cells[string.Format("A6")].Style.Font.SetFromFont(font_all);
            worksheet.Cells["A6:G6"].Merge = true;
            worksheet.Cells["A6:G6"].Style.Font.Bold = true;
            worksheet.Cells[string.Format("A6")].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Cells["A7"].Value = "Kính gửi: Phòng Dịch Vụ Khách hàng Cá nhân";
            worksheet.Cells[string.Format("A7")].Style.Font.SetFromFont(font_all);
            worksheet.Cells["A7:G7"].Merge = true;
            worksheet.Cells["A7:G7"].Style.Font.Bold = true;
            worksheet.Cells[string.Format("A7")].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Cells["A8"].Value = "Theo đề nghị của khách hàng, Phòng QHKH4 đề nghị Quý Phòng thực hiện thu phí các khoản vay của các khách hàng cụ thể như sau:";
            worksheet.Cells[string.Format("A8")].Style.Font.SetFromFont(font_all);
            worksheet.Cells["A8:G8"].Merge = true;
            worksheet.Row(8).Height = 40;
            worksheet.Cells[string.Format("A8:G8")].Style.WrapText = true;
            worksheet.Cells[string.Format("A8")].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            worksheet.Cells["F9"].Value = "Đơn vị: đồng";
            worksheet.Cells[string.Format("F9")].Style.Font.SetFromFont(font_all);

            int col = 1;
            int row = 10;
            worksheet.Cells[row, col].Value = "STT";
            worksheet.Cells[string.Format("A{0}:A{1}", row, row + 1)].Merge = true;
            col += 1;
            worksheet.Cells[row, col].Value = "CIF";
            worksheet.Cells[string.Format("B{0}:B{1}", row, row + 1)].Merge = true;
            col += 1;
            worksheet.Cells[row, col].Value = "HỌ TÊN";
            worksheet.Cells[string.Format("C{0}:C{1}", row, row + 1)].Merge = true;
            col += 1;
            worksheet.Cells[row, col].Value = "STK tiền vay";
            worksheet.Cells[string.Format("D{0}:D{1}", row, row + 1)].Merge = true;
            col += 1;
            worksheet.Cells[row, col].Value = "Lãi";
            worksheet.Cells[string.Format("E{0}:E{1}", row, row + 1)].Merge = true;
            col += 1;
            worksheet.Cells[row, col].Value = "Thu từ tài khoản";
            worksheet.Cells[string.Format("F{0}:F{1}", row, row + 1)].Merge = true;
            col += 1;
            worksheet.Cells[row, col].Value = "Ghi chú";
            worksheet.Cells[string.Format("G{0}:G{1}", row, row + 1)].Merge = true;
            col += 1;
            worksheet.Cells[string.Format("A{0}:G{0}", row)].Style.Font.SetFromFont(font_all);
            worksheet.Cells[string.Format("A{0}:G{0}", row)].Style.Font.Bold = true;
            worksheet.Cells[string.Format("A{0}:G{0}", row)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            return true;
        }

        public bool create_excel_header_data(DateTime thoigian, ExcelWorksheet worksheet, System.Drawing.Font font_all)
        {
            int col = 1;
            int row = 1;
            worksheet.Cells[row, col].Value = "STT";
            col += 1;
            worksheet.Cells[row, col].Value = "Ngày nhập";
            col += 1;
            worksheet.Cells[row, col].Value = "Ngày phát sinh";
            col += 1;
            worksheet.Cells[row, col].Value = "Mã người nhập";
            col += 1;
            worksheet.Cells[row, col].Value = "Tên người nhập";
            col += 1;
            worksheet.Cells[row, col].Value = "Tên công ty";
            col += 1;
            worksheet.Cells[row, col].Value = "Số tiền";
            col += 1;
            worksheet.Cells[row, col].Value = "Tiền tệ";
            col += 1;
            worksheet.Cells[row, col].Value = "SEQ";
            col += 1;
            worksheet.Cells[row, col].Value = "Nội dung NV";
            col += 1;
            worksheet.Cells[row, col].Value = "Mã NV BS";
            col += 1;
            worksheet.Cells[row, col].Value = "Tên NV BS";
            col += 1;
            worksheet.Cells[row, col].Value = "Phòng";
            col += 1;
            worksheet.Cells[row, col].Value = "SL CT";
            col += 1;
            worksheet.Cells[row, col].Value = "Bổ sung";
            col += 1;
            worksheet.Cells[row, col].Value = "Ngày BS";
            return true;
        }

    }
}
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
    public class Excel_tv_advertising
    {
        public string create_file_excel(DataTable data_value)
        {
            DirectoryInfo outputDir = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ExportExcelFile"));
            string file_name = "";
            file_name = string.Format("{0}_{1}", string.Format("{0:yyyy-MM-dd_hh-mm-ss-tt}", DateTime.Now), "ChiTietQuangCaoTV.xlsx");
            FileInfo newFile = new FileInfo(outputDir.FullName + @"\" + file_name);
            using (ExcelPackage package = new ExcelPackage(newFile))
            {
                // Add a worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Data");


                // Add the headers
                // Note: Accessing cells by row index and column index
                create_excel_header(worksheet);
                int max_col = 1;
                //create_body
                int col = 1;
                int row = 1;
                if (data_value != null)
                {
                    for (int i = 0; i <= data_value.Rows.Count - 1; i++)
                    {
                        col = 1;
                        row += 1;
                        try
                        {
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["customer_name"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["product_name"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["campaign_name"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["tv_plan_header_name"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["media_type_name"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["station_name"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["channel_name"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["ad_code"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["tv_rate_name"]; //char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["date_play"]; // date
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["total_spot"];// number
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["tvc_duration"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["tvc_name"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["tap_code"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["position"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = Math.Round( float.Parse( data_value.Rows[i]["position_percent"].ToString())/100,3); //char                           
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["position_amount"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["receive_unit_price_30s"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["receive_unit_amount"]; //char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["receive_unit_price"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value =Math.Round(  float.Parse( data_value.Rows[i]["discount_percent"].ToString())/100,3); // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["discount_amount"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["receive_total_amount"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["receive_gross_price"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["total_amount"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["supplier_text"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["paid_unit_contract"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["paid_unit_cost"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value =Math.Round(  float.Parse(data_value.Rows[i]["paid_dis_percent"].ToString())/100,3); // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["paid_dis_amount"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["paid_priority_amount"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["paid_unit_price"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["paid_supplier_exclude_vat"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["paid_sub_tax"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["paid_sub_amount"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["contract_media_header_name"]; // char                           
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["contract_append"]; // char note_contract
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["contract_media_detail_name"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["paid_bonus_dis_percent"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["paid_barter_program_name"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["bonus"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["paid_total_spot"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["customer_type"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["customer_vat"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["contract_customer_header_name"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["contract_customer_detail_name"]; // char                           
                            col += 1;
                            worksheet.Cells[row, col].Value = Math.Round( float.Parse( data_value.Rows[i]["agency_fee_percent"].ToString())/100,3); // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["agency_fee_amount"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["employee_name"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["branch_name"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["customer_businiss_unit_name"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["customer_service_name"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["branch_hn_name"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["tvc_type_name"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["amount_position"]; // char
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["date_create_date"]; // date
                            col += 1;
                            worksheet.Cells[row, col].Value = data_value.Rows[i]["note_change_price"]; // char
                            col += 1;
                            max_col = col;
                        }
                        finally
                        {
                        }
                    }
                }
                //// end create body
                ////Set giá trị total
                row += 1;
                //int col_total = 10;
                worksheet.Cells[row, 11].Formula = string.Format("SUM(K2:K{0})", row - 1);
                worksheet.Cells[row, 12].Formula = string.Format("SUM(L2:L{0})", row - 1);
                worksheet.Cells[row, 17].Formula = string.Format("SUM(Q2:Q{0})", row - 1);
                worksheet.Cells[row, 22].Formula = string.Format("SUM(V2:V{0})", row - 1);
                worksheet.Cells[row, 23].Formula = string.Format("SUM(W2:W{0})", row - 1);
                worksheet.Cells[row, 24].Formula = string.Format("SUM(X2:X{0})", row - 1);
                worksheet.Cells[row, 25].Formula = string.Format("SUM(Y2:Y{0})", row - 1);
                worksheet.Cells[row, 30].Formula = string.Format("SUM(AD2:AD{0})", row - 1);
                worksheet.Cells[row, 31].Formula = string.Format("SUM(AE2:AE{0})", row - 1);
                worksheet.Cells[row, 33].Formula = string.Format("SUM(AG2:AG{0})", row - 1);
                worksheet.Cells[row, 34].Formula = string.Format("SUM(AH2:AH{0})", row - 1);
                worksheet.Cells[row, 48].Formula = string.Format("SUM(AV2:AV{0})", row - 1);
                worksheet.Cells[row, 55].Formula = string.Format("SUM(BC2:BC{0})", row - 1);


                // Set font, style, format cho tất cả giá trị
                using (var range = worksheet.Cells[1, 1, row, max_col -1])
                {
                    System.Drawing.Font font = new System.Drawing.Font("Arial", 9);
                    range.Style.Font.SetFromFont(font);
                    var border = range.Style.Border;
                    border.Top.Style = border.Left.Style = border.Bottom.Style = border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                }
                common_function.format_value_folow_colum(worksheet, row, new int[] { 10, 56 }, "dd/mm/yyyy");
                common_function.format_value_folow_colum(worksheet, row, new int[] { 17,18,19,20, 22, 23, 24, 25, 27, 28,29,30, 31,32, 33, 34, 48,55 }, "#,##0.000");
                //common_function.format_value_folow_colum(worksheet, row, new int[] { 16, 21,29,47 }, "#,##0.00");
                common_function.format_value_folow_colum(worksheet, row, new int[] { 16, 21, 29, 47 }, "0.000%");
                worksheet.Cells[1, 1, 1, max_col].Style.Font.Bold = true;
                worksheet.Cells[row, 1, row, max_col].Style.Font.Bold = true;
                worksheet.Cells.AutoFitColumns(0);
                // End Set font cho tất cả giá trị
                // Setting some document properties

                // set some custom property values
                package.Save();
            }

            return file_name;
        }
        public bool create_excel_header(ExcelWorksheet worksheet)
        {
            int col = 1;
            int row = 1;

            worksheet.Cells["A1:E1"].Style.Font.Bold = true;

            worksheet.Cells[row, col].Value = "Khách hàng";
            col += 1;
            worksheet.Cells[row, col].Value = "Sản phẩm";
            col += 1;
            worksheet.Cells[row, col].Value = "Chiến dịch";
            col += 1;
            worksheet.Cells[row, col].Value = "Job No";
            col += 1;
            worksheet.Cells[row, col].Value = "Loại phương tiện";
            col += 1;
            worksheet.Cells[row, col].Value = "Đài";
            col += 1;
            worksheet.Cells[row, col].Value = "Kênh";
            col += 1;
            worksheet.Cells[row, col].Value = "Adcode";
            col += 1;
            worksheet.Cells[row, col].Value = "Chương trình";
            col += 1;
            worksheet.Cells[row, col].Value = "Ngày";
            col += 1;
            worksheet.Cells[row, col].Value = "Số kỳ";
            col += 1;
            worksheet.Cells[row, col].Value = "Thời lượng";
            col += 1;
            worksheet.Cells[row, col].Value = "TVC";
            col += 1;
            worksheet.Cells[row, col].Value = "Mã băng";
            col += 1;
            worksheet.Cells[row, col].Value = "Vị trí";
            col += 1;
            worksheet.Cells[row, col].Value = "%UT";
            col += 1;
            worksheet.Cells[row, col].Value = "Phí VTUT";
            col += 1;
            worksheet.Cells[row, col].Value = "Đơn giá 30s";
            col += 1;
            worksheet.Cells[row, col].Value = "Đơn giá thuần";
            col += 1;
            worksheet.Cells[row, col].Value = "Đơn giá VAT";
            col += 1;
            worksheet.Cells[row, col].Value = "Discount thu (%)";
            col += 1;
            worksheet.Cells[row, col].Value = "Phí Discount thu";
            col += 1;
            worksheet.Cells[row, col].Value = "Billing thu khách";
            col += 1;
            worksheet.Cells[row, col].Value = "Total net";
            col += 1;
            worksheet.Cells[row, col].Value = "Tổng cộng(thu)";
            col += 1;
            worksheet.Cells[row, col].Value = "Nhà cung cấp";
            col += 1;
            worksheet.Cells[row, col].Value = "ĐGHĐ";
            col += 1;
            worksheet.Cells[row, col].Value = "Đơn giá phải trả báo đài";
            col += 1;
            worksheet.Cells[row, col].Value = "Dicount chi (%)";
            col += 1;
            worksheet.Cells[row, col].Value = "Phí discount(chi)";
            col += 1;
            worksheet.Cells[row, col].Value = "Phí VTUT phải trả báo đài";
            col += 1;
            worksheet.Cells[row, col].Value = "Giá vốn spot";
            col += 1;
            worksheet.Cells[row, col].Value = "Phải trả supplier VAT exclude";
            col += 1;
            worksheet.Cells[row, col].Value = "Phải trả VAT";
            col += 1;
            worksheet.Cells[row, col].Value = "Tổng cộng phải trả";
            col += 1;
            worksheet.Cells[row, col].Value = "HĐ Đài";
            col += 1;
            worksheet.Cells[row, col].Value = "Ghi chú(HĐ)";
            col += 1;
            worksheet.Cells[row, col].Value = "Điều khoản";
            col += 1;
            worksheet.Cells[row, col].Value = "Discount HDTD";
            col += 1;
            worksheet.Cells[row, col].Value = "Barter program";
            col += 1;
            worksheet.Cells[row, col].Value = "Bonus";
            col += 1;
            worksheet.Cells[row, col].Value = "Số kỳ cấn trừ";
            col += 1;
            worksheet.Cells[row, col].Value = "Loại khách";
            col += 1;
            worksheet.Cells[row, col].Value = "KH VAT";
            col += 1;
            worksheet.Cells[row, col].Value = "HĐ Khách";
            col += 1;
            worksheet.Cells[row, col].Value = "Điều khoản HĐ Khách";
            col += 1;
            worksheet.Cells[row, col].Value = "% Agency Fee";
            col += 1;
            worksheet.Cells[row, col].Value = "Agency Fee";
            col += 1;
            worksheet.Cells[row, col].Value = "Người đăng ký";
            col += 1;
            worksheet.Cells[row, col].Value = "Công ty";
            col += 1;
            worksheet.Cells[row, col].Value = "Business Unit";
            col += 1;
            worksheet.Cells[row, col].Value = "Service";
            col += 1;
            worksheet.Cells[row, col].Value = "Hà Nội";
            col += 1;
            worksheet.Cells[row, col].Value = "Loại hình";
            col += 1;
            worksheet.Cells[row, col].Value = "Phí VTUT( thực thu khách - không bao gồm VAT)";
            col += 1;
            worksheet.Cells[row, col].Value = "Ngày tạo spot";
            col += 1;
            worksheet.Cells[row, col].Value = "Ghi chú đổi giá";
            col += 1;
            return true;
        }
    }
}
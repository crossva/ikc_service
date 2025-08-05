using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using OfficeOpenXml.Style;
using System.Data;
using System.Text;
using System.Globalization;

namespace IWKCService.import
{
    public class import_bao_cao_excel_flie
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public string import_file_excel_into_system(Stream dataStream)
        {
                dynamic objRequest = common_function.read_request_web_service(dataStream);
                string server = objRequest.host_name;
                int port = objRequest.port;
                string database_name = objRequest.database_name;
                string datadate = objRequest.datadate;
                string fileFull = objRequest.file_path;

                string[] a_date = datadate.Split('-');
                DataTable dt = new DataTable();
                // Thực thi câu SQL để lấy dữ liệu

                DateTime dDate = new DateTime(Convert.ToInt32(a_date[0]), Convert.ToInt32(a_date[1]), Convert.ToInt32(a_date[2]));
                DateTime current_date = DateTime.Now.Date;
                string s_yyyy_mm_dd = string.Format("{0}-{1:00}-{2:00}", dDate.Year, dDate.Month, dDate.Day);
                string date_ddmmyy = string.Format("{0}{1:00}{2:00}", dDate.Year, dDate.Month, dDate.Day);
                string mresult = "TRUE";
                try
                {
                    if (true)
                    {
                        // Get the file we are going to process
                        FileInfo existingFile = new FileInfo(fileFull);
                        // Open and read the XlSX file.
                        using (ExcelPackage package = new ExcelPackage(existingFile))
                        {
                            // Get the work book in the file
                            ExcelWorkbook workBook = package.Workbook;
                            if (workBook != null)
                            {
                                if (workBook.Worksheets.Count > 0)
                                {
                                    // Get the first worksheet
                                    ExcelWorksheet currentWs = workBook.Worksheets[1];
                                    int startRow = 1;
                                    // read some data
                                    string r_checking = check_input_value(currentWs, startRow);
                                    if (r_checking != "")
                                    {
                                        return r_checking;
                                    }
                                    int i_detail = startRow + 1;
                                    int result_ex = 0;
                                    bool cont = true;
                                    string sql = "";

                                    sql = "insert into dv_ftp_bc02 ( datadate, bc_id, ngay_khai_bao, so_cong_van, ngay_ban_hanh, ngay_hieu_luc, " +
                                    "ngay_ket_thuc, phan_he, loai_tai_san, chinh_sach_ftp, phan_loai_ftp_cc, dk_ap_dung, ftp_cuoi_cung, " +
                                    "cong_thuc_ftp_cc, mo_ta";
                                    sql += " ) values ";
                                    int num_row = 1;
                                    string sql_row = "";
                                    common_sql.ExecuteNoneQueryPostgree(string.Format("delete from dv_ftp_bc02 where datadate = '{0}'", s_yyyy_mm_dd), server, port, database_name);
                                    while (i_detail <= currentWs.Dimension.End.Row && cont)
                                    {
                                        string donvi = Convert.ToString(currentWs.Cells[i_detail, 1].Value);
                                        if (donvi == "")
                                        {
                                            cont = false;
                                        }
                                        else
                                        {
                                            datadate = s_yyyy_mm_dd;
                                            string bc_id = Convert.ToString(currentWs.Cells[i_detail, 1].Value).Replace("'", "''");
                                            string ngay_khai_bao = common_function.convert_date_time_to_yyyy_mm_dd(Convert.ToString(currentWs.Cells[i_detail, 2].Value),"dmy");
                                            string so_cong_van = Convert.ToString(currentWs.Cells[i_detail, 3].Value).Replace("'", "''");
                                            string ngay_ban_hanh = common_function.convert_date_time_to_yyyy_mm_dd(Convert.ToString(currentWs.Cells[i_detail, 4].Value).Replace("'", "''"),"dmy");
                                            string ngay_hieu_luc = common_function.convert_date_time_to_yyyy_mm_dd(Convert.ToString(currentWs.Cells[i_detail, 5].Value).Replace("'", "''"),"dmy");
                                            string ngay_ket_thuc = common_function.convert_date_time_to_yyyy_mm_dd(Convert.ToString(currentWs.Cells[i_detail, 6].Value).Replace("'", "''"), "dmy");
                                            string phan_he = Convert.ToString(currentWs.Cells[i_detail, 7].Value).Replace("'", "''");
                                            string loai_tai_san = Convert.ToString(currentWs.Cells[i_detail, 8].Value).Replace("'", "''");
                                            string chinh_sach_ftp = Convert.ToString(currentWs.Cells[i_detail, 9].Value).Replace("'", "''");
                                            //string ngay_gio_gd = Convert.ToString(currentWs.Cells[i_detail, 10].Value).Replace("'", "''");
                                            //string[] date_temp = datadate.Split('.');
                                            //datadate = string.Format("{0}-{1}-{2}", date_temp[2], date_temp[1], date_temp[0]);
                                            string phan_loai_ftp_cc = Convert.ToString(currentWs.Cells[i_detail, 10].Value).Replace("'", "");
                                            string dk_ap_dung = Convert.ToString(currentWs.Cells[i_detail, 11].Value).Replace("'", "''");
                                            string ftp_cuoi_cung = Convert.ToString(currentWs.Cells[i_detail, 12].Value).Replace("'", "''");
                                            string cong_thuc_ftp_cc = Convert.ToString(currentWs.Cells[i_detail, 13].Value).Replace("'", "''");
                                            string mo_ta = Convert.ToString(currentWs.Cells[i_detail, 14].Value).Replace("'", "");
                                            string sql_row_cur = string.Format("('{0}', {1} , '{2}', N'{3}', '{4}', '{5}', '{6}', N'{7}', N'{8}', N'{9}', " +
                                                "N'{10}', N'{11}', N'{12}', N'{13}', N'{14}' " +
                                                ")"
                                                , datadate, bc_id, ngay_khai_bao, so_cong_van, ngay_ban_hanh, ngay_hieu_luc, 
                                                ngay_ket_thuc, phan_he, loai_tai_san, chinh_sach_ftp, 
                                                phan_loai_ftp_cc, dk_ap_dung, ftp_cuoi_cung, cong_thuc_ftp_cc, mo_ta);
                                            sql_row = sql_row + sql_row_cur + ",";
                                            num_row += 1;
                                            if (num_row >= 200)
                                            {
                                                sql_row = sql_row.Trim(',');
                                                result_ex = common_sql.ExecuteNoneQueryPostgree(sql + sql_row, server, port, database_name);
                                                num_row = 1;
                                                sql_row = "";
                                            }
                                            i_detail += 1;
                                        }
                                    }
                                    sql_row = sql_row.Trim(',');
                                    if (sql_row.Length > 0)
                                    {
                                        result_ex = common_sql.ExecuteNoneQueryPostgree(sql + sql_row, server, port, database_name);
                                    }
                                }
                            }
                        }

                    }
                    else
                    {
                        mresult = "Could not find excecuting path";
                        //MessageBox.Show("Could not find excecuting path.");
                    }
                }
                catch (IOException ioEx)
                {
                    if (!String.IsNullOrEmpty(ioEx.Message))
                    {
                        if (ioEx.Message.Contains("because it is being used by another process."))
                        {
                            mresult = "Could not read example data. Please make sure it not open in Excel.";
                            //MessageBox.Show("Could not read example data. Please make sure it not open in Excel.");
                        }
                    }
                    mresult = string.Format("Could not read example data. {0}, {1}", ioEx.Message, ioEx);
                    //MessageBox.Show(string.Format("Could not read example data. {0}, {1}", ioEx.Message, ioEx));
                }
                catch (Exception ex)
                {
                    mresult = ex.Message;
                    //MessageBox.Show(string.Format("An error occured while reading example data. {0}, {1}", ex.Message, ex));
                }
                finally
                {
                    //MessageBox.Show("Import Hoàng Tất");
                }
            return mresult;
        }

        public string ImportFileExeSystemByExcel(Stream dataStream)
        {
//dynamic objRequest = common_function.read_request_web_service(dataStream);
            Dictionary<string, string> dictRequest = common_function.read_request_web_service_dict(dataStream);
            string server = dictRequest["host_name"];
            int port =  Convert.ToInt32(dictRequest["port"]);
            string database_name =  dictRequest["database_name"];
            string datadate = dictRequest["datadate"];
            string fileFull =  dictRequest["file_path"];
            string object_import = dictRequest["object_import"];
            string delete_old = "False";
            if (dictRequest.ContainsKey("delete_old"))
            {
                delete_old = dictRequest["delete_old"];
                
            }
            string datadate_string = "datadate";
            string[] a_date = datadate.Split('-');
            DataTable dt = new DataTable();
            // Thực thi câu SQL để lấy dữ liệu
            string sql;
            DateTime dDate = new DateTime(Convert.ToInt32(a_date[0]), Convert.ToInt32(a_date[1]), Convert.ToInt32(a_date[2]));
            DateTime current_date = DateTime.Now.Date;
            string s_yyyy_mm_dd = string.Format("{0}-{1:00}-{2:00}", dDate.Year, dDate.Month, dDate.Day);
            string date_ddmmyy = string.Format("{0}{1:00}{2:00}", dDate.Year, dDate.Month, dDate.Day);
            string mresult = "TRUE";
            string error_string = "";
            int total_import_thanh_cong = 0;
            try
            {
                if (true)
                {
                    // Get the file we are going to process
                    FileInfo existingFile = new FileInfo(fileFull);
                    if (fileFull.Substring(fileFull.Length-3)== "xls")
                    {
                        //log.Error(string.Format("convert begin"));
                        var app = new Microsoft.Office.Interop.Excel.Application();
                        //log.Error(string.Format("1" + fileFull));
                        var wb = app.Workbooks.Open(fileFull);
                        //log.Error(string.Format("2"));
                        wb.SaveAs(Filename: fileFull + "x", FileFormat: Microsoft.Office.Interop.Excel.XlFileFormat.xlOpenXMLWorkbook);
                        //log.Error(string.Format("3"));
                        wb.Close();
                        //log.Error(string.Format("4"));
                        app.Quit();
                        //log.Error(string.Format("5"));
                        fileFull = fileFull + "x";
                        //log.Error(string.Format("5"));
                        existingFile = new FileInfo(fileFull);
                        //log.Error(string.Format("convert end"));
                    }
                    // Open and read the XlSX file.
                    using (ExcelPackage package = new ExcelPackage(existingFile))
                    {
                        // Get the work book in the file
                        ExcelWorkbook workBook = package.Workbook;
                        if (workBook != null)
                        {
                            if (workBook.Worksheets.Count > 0)
                            {
                                // Get the first worksheet
                                string sql_config = string.Format("select a.*, c.name as col_type_sql_name, b.table_name, b.start_index_data, b.check_input_header_excel, " +
                                     " b.column_index_data, b.datadate_string, b.header_index_data " +
                                     " from dv_import_config_detail a left join dv_import_config_header b on a.import_config_header_id = b.id left join dv_col_type_sql c on a.col_type_sql_id = c.id where b.name ='{0}' and hieuluc = True order by a.order_by ", object_import);
                                DataTable data_config = common_sql.GetData(sql_config, server, port, database_name);

                                ExcelWorksheet currentWs = workBook.Worksheets[1];
                                int startRow = 1;
                                // read some data
                                string check_input_header_excel = data_config.Rows[0]["check_input_header_excel"].ToString();
                                string start_index_data = data_config.Rows[0]["start_index_data"].ToString();
                                int header_index_data = Convert.ToInt32(data_config.Rows[0]["header_index_data"].ToString());
                                int column_index_data = Convert.ToInt32(data_config.Rows[0]["column_index_data"].ToString());
                                if (check_input_header_excel == "True")
                                {
                                    string r_checking = check_input_import_file_system(currentWs, header_index_data, object_import, data_config);
                                    if (r_checking != "")
                                    {
                                        return "FALSE~" + r_checking;
                                    }
                                }
                                if (start_index_data != "" && start_index_data != "0")
                                {
                                    startRow = Convert.ToInt32(start_index_data) - 1;
                                }
                                int i_detail = startRow + 1;
                                if (delete_old.ToUpper() == "TRUE")
                                {
                                    string s_delete = "delete from " + data_config.Rows[0]["table_name"].ToString().ToLower();
                                    if (data_config.Rows[0]["datadate_string"].ToString().ToLower() != "")
                                    {
                                        datadate_string = data_config.Rows[0]["datadate_string"].ToString().ToLower();
                                    }
                                    int index_datadate = get_index_datadate(data_config, datadate_string);
                                    string value_datadate = Convert.ToString(currentWs.Cells[i_detail, index_datadate].Value);
                                    value_datadate = common_function.convert_date_of_excel_to_string_yyyy_mm_dd(value_datadate);
                                    s_delete = string.Format("{0} where {1} = '{2}' ", s_delete, datadate_string, value_datadate);
                                    common_sql.ExecuteNoneQueryPostgree(s_delete , server, port, database_name);
                                }

                                int result_ex = 0;
                                bool cont = true;
                                sql = "";
                                string s_insert_value = create_sql_insert_import_file_system(data_config);
                                sql = string.Format("insert into {1} ({0}) values ", s_insert_value, data_config.Rows[0]["table_name"].ToString().ToLower());
                                int num_row = 1;
                                string sql_row = "";
                                string default_val = "";
                                //common_sql.ExecuteNoneQueryPostgree(string.Format("delete from dv_khdn_bs_chung_tu where datadate = '{0}'", s_yyyy_mm_dd), server, port, database_name);
                                while (i_detail <= currentWs.Dimension.End.Row && cont)
                                {
                                    string value_check = Convert.ToString(currentWs.Cells[i_detail, column_index_data].Value);
                                    if (value_check == "")
                                    {
                                        i_detail = i_detail + 1;
                                        continue;
                                    }
                                    string sql_row_cur = "";
                                    bool is_add_row = true;
                                    Dictionary<int,string> dict_m2o = new Dictionary<int,string>();
                                    Dictionary<string, string> dict_o2m = new Dictionary<string, string>(); /// object_o2m key, field_m2o_of_o2m value
                                    string s_object_o2m = "";
                                    string field_m2o_of_o2m = "";
                                    string list_field_o2m = "";
                                    for (int i = 0; i <= data_config.Rows.Count - 1; i++)
                                    {
                                        string type = data_config.Rows[i]["col_type_sql_name"].ToString().ToLower();
                                        int index = Convert.ToInt32(data_config.Rows[i]["order_by"]);
                                        string s_value = Convert.ToString(currentWs.Cells[i_detail, index].Value).Trim();
                                        bool is_value_dymamic = false;
                                        if (data_config.Rows[i]["is_value_dymamic"] != DBNull.Value)
                                        {
                                            is_value_dymamic = Convert.ToBoolean(data_config.Rows[i]["is_value_dymamic"].ToString());
                                        }
                                        if (Convert.ToBoolean(data_config.Rows[i]["is_value_excel"].ToString()))
                                        {
                                            if (type == "char")
                                            {
                                                sql_row_cur += string.Format(",'{0}'", s_value.Replace("'", "''"));
                                            }
                                            else if (type == "date_t")
                                            {
                                                string date_s = "";
                                                if (currentWs.Cells[i_detail, index].Value != null)
                                                {
                                                    date_s = currentWs.Cells[i_detail, index].Value.ToString();
                                                }
                                                s_value = common_function.convert_date_of_excel_to_string_yyyy_mm_dd(date_s);
                                                if (s_value == "")
                                                {
                                                    sql_row_cur += string.Format(", null");
                                                }
                                                else
                                                {
                                                    sql_row_cur += string.Format(",'{0}'", s_value);
                                                }
                                                
                                            }
                                            else if (type == "number")
                                            {
                                                if (s_value == "")
                                                {
                                                    if (data_config.Rows[i]["default_val"].ToString() != "")
                                                    {
                                                        s_value = data_config.Rows[i]["default_val"].ToString().Trim();
                                                        if (!IsNumeric(s_value))
                                                        {
                                                            s_value = "0";
                                                        }
                                                    }
                                                    else
                                                    {
                                                        s_value = "0";
                                                    }
                                                }
                                                if (!IsNumeric(s_value))
                                                {
                                                    s_value = "0";
                                                }
                                                sql_row_cur += string.Format(",{0}", s_value);
                                            }
                                            else if (type == "m2o")
                                            {
                                                string s_object = data_config.Rows[i]["object_search"].ToString();
                                                string s_field_name = data_config.Rows[i]["col_search"].ToString();
                                                string value_id_sql = get_value_base_on_object_and_field_name(s_value, s_object, s_field_name);
                                                DataTable data_id = common_sql.GetData(value_id_sql, server, port, database_name);
                                                if (data_id.Rows.Count > 0)
                                                {
                                                    string value_id = data_id.Rows[0]["id"].ToString();
                                                    dict_m2o.Add(index, value_id + "~" + s_object);
                                                    sql_row_cur += string.Format(",{0}", value_id);
                                                }
                                                else
                                                {
                                                    is_add_row = false;
                                                    error_string += string.Format("Loi khong tim thay {0} tai dong {1} cot {2};", s_value, i_detail, index);
                                                }
                                            }
                                            else if (type == "o2m")
                                            {
                                                s_object_o2m = data_config.Rows[i]["object_o2m"].ToString();
                                                field_m2o_of_o2m = data_config.Rows[i]["field_m2o_of_o2m"].ToString();
                                                list_field_o2m = data_config.Rows[i]["list_field_o2m"].ToString();
                                                dict_o2m.Add(s_object_o2m, field_m2o_of_o2m + "|" + list_field_o2m);
                                            }
                                        }
                                        else if (is_value_dymamic) 
                                        /// truong hop gia tri khong co tren excel lay gia tri tu viec truyen du lieu tu python
                                        {
                                            default_val = data_config.Rows[i]["default_val"].ToString();
                                            
                                            //Dictionary<string, object> dict = new Dictionary<string, object>(objRequest);
                                            if (type == "date_t")
                                            {
                                                sql_row_cur += string.Format(",'{0}'", dictRequest[default_val].ToString());
                                            }
                                            else if (type == "char")
                                            {
                                                sql_row_cur += string.Format(",'{0}'", dictRequest[default_val].ToString());
                                            }
                                            else if (type == "number")
                                            {
                                                if (IsNumeric(dictRequest[default_val].ToString().Trim()))
                                                {
                                                    sql_row_cur += string.Format(",{0}", dictRequest[default_val].ToString());
                                                }
                                                else
                                                {
                                                    sql_row_cur += string.Format(",0");
                                                }
                                            }
                                            else
                                            {
                                                sql_row_cur += string.Format(",'{0}'", dictRequest[default_val].ToString());
                                            }
                                        }
                                        else
                                        {
                                            //// truowng hop luu gia tri mat dinh
                                            if (type == "relation")
                                            {
                                                int index_relation = Convert.ToInt32(data_config.Rows[i]["object_domain_col_num"].ToString());
                                                if (dict_m2o.ContainsKey(index_relation))
                                                {
                                                    string[] a_value_relation = dict_m2o[index_relation].Split('~');
                                                    s_value = a_value_relation[0];
                                                    string s_object = a_value_relation[1];
                                                    string s_object_domain_col_name = data_config.Rows[i]["object_domain_col_name"].ToString();
                                                    string value_id_sql = get_value_base_on_object_relation_and_field_name(s_value, s_object, s_object_domain_col_name);
                                                    DataTable data_id = common_sql.GetData(value_id_sql, server, port, database_name);
                                                    if (data_id.Rows.Count > 0)
                                                    {
                                                        string value_id = data_id.Rows[0][s_object_domain_col_name].ToString();
                                                        sql_row_cur += string.Format(",{0}", value_id);
                                                    }
                                                    else
                                                    {
                                                        //is_add_row = false;
                                                        sql_row_cur += string.Format(",NULL");
                                                        //error_string += string.Format("Loi khong tim thay {0} tai dong {1};", s_object_domain_col_name, i_detail);
                                                    }
                                                }
                                                else
                                                {
                                                    //is_add_row = false;
                                                    sql_row_cur += string.Format(",NULL");
                                                    //error_string += string.Format("Loi khong tim thay {0} tai dong {1};", index_relation, i_detail);
                                                }
                                            }
                                            else if (type == "date_t")
                                            {
                                                sql_row_cur += string.Format(",'{0}'", s_yyyy_mm_dd);
                                            }
                                            else if (type == "char")
                                            {
                                                default_val = data_config.Rows[i]["default_val"].ToString();
                                                sql_row_cur += string.Format(",'{0}'", default_val);
                                            }
                                        }
                                    }
                                    if (is_add_row)
                                    {
                                        sql_row = sql_row + "(" + sql_row_cur.Substring(1) + "),";
                                    }
                                    num_row += 1;
                                    if (num_row >= 1)
                                    {
                                        sql_row = sql_row.Trim(',');
                                        if (sql_row != "")
                                        {
                                            log.Error(string.Format("sql import: {0}", sql + sql_row));
                                            result_ex = common_sql.ExecuteExecuteScalarPostgree(sql + sql_row, server, port, database_name);
                                            total_import_thanh_cong += 1;
                                            int j = i_detail;
                                            int max_j = j;
                                            foreach (var dict_v in dict_o2m)
                                            {
                                                s_object_o2m = dict_v.Key;
                                                string[] stem = dict_v.Value.Split('|');
                                                field_m2o_of_o2m = stem[0];
                                                list_field_o2m = stem[1];
                                                string sql_insert_o2m = create_sql_insert_one2many(s_object_o2m, field_m2o_of_o2m, list_field_o2m);
                                                string sql_row_o2m = "";
                                                j = i_detail;
                                                bool not_end = true;
                                                string sql_row_o2m_all = "";
                                                while (j <= currentWs.Dimension.End.Row && not_end)
                                                {
                                                    string[] list_field = list_field_o2m.Split(';');
                                                    sql_row_o2m = "";
                                                    foreach (string detail in list_field)
                                                    {
                                                        int index_excel_cur = Convert.ToInt32(detail.Split('~')[1]);
                                                        string valc = Convert.ToString(currentWs.Cells[j, index_excel_cur].Value).Trim();
                                                        sql_row_o2m = sql_row_o2m + "'" + valc + "',";
                                                    }
                                                    if (sql_row_o2m != "")
                                                    {
                                                        sql_row_o2m = sql_row_o2m + result_ex;
                                                        sql_row_o2m_all = sql_row_o2m_all + "(" + sql_row_o2m + "),";
                                                    }
                                                    j = j + 1;
                                                    string data_id = Convert.ToString(currentWs.Cells[j, 1].Value).Trim();
                                                    if (data_id != "")
                                                    {
                                                        not_end = false;
                                                    }
                                                }
                                                sql_row_o2m_all = sql_row_o2m_all.Trim(',');
                                                if (sql_row_o2m_all != "")
                                                {
                                                    result_ex = common_sql.ExecuteNoneQueryPostgree(sql_insert_o2m + sql_row_o2m_all, server, port, database_name);
                                                }
                                                if (max_j < j)
                                                {
                                                    max_j = j-1;
                                                }
                                            }
                                            if (max_j > i_detail)
                                            {
                                                i_detail = max_j;
                                            }
                                            num_row = 1;
                                            sql_row = "";
                                        }
                                    }
                                    i_detail += 1;
                                }
                                //sql_row = sql_row.Trim(',');
                                //if (sql_row.Length > 0)
                                //{
                                //    result_ex = common_sql.ExecuteNoneQueryPostgree(sql + sql_row, server, port, database_name);
                                //    total_import_thanh_cong += 1;
                                //}
                            }
                        }
                    }

                }
                else
                {
                    mresult = "FALSE~Could not find excecuting path";
                    //MessageBox.Show("Could not find excecuting path.");
                }
            }
            catch (IOException ioEx)
            {
                if (!String.IsNullOrEmpty(ioEx.Message))
                {
                    if (ioEx.Message.Contains("because it is being used by another process."))
                    {
                        mresult = "FALSE~Could not read example data. Please make sure it not open in Excel.";
                        //MessageBox.Show("Could not read example data. Please make sure it not open in Excel.");
                    }
                }
                mresult = string.Format("FALSE~Could not read example data. {0}, {1}", ioEx.Message, ioEx);
                log.Error(mresult);
                //MessageBox.Show(string.Format("Could not read example data. {0}, {1}", ioEx.Message, ioEx));
            }
            catch (Exception ex)
            {
                mresult = "FALSE~" + ex.Message;
                //MessageBox.Show(string.Format("An error occured while reading example data. {0}, {1}", ex.Message, ex));
            }
            finally
            {
                //MessageBox.Show("Import Hoàng Tất");
            }
            if (mresult == "TRUE")
            {
                mresult = mresult + "~";
            }
            if (error_string.Trim() == "")
            {
                error_string = "0";
            }
            mresult = mresult + string.Format("Total import sucuess: {0}", total_import_thanh_cong) + ". Cac Loi Khac: " + error_string;
            log.Error(string.Format("ket qua tra ve {0}", mresult));
            return mresult;
        }

        public static bool IsNumeric(object Expression)
        {
            double retNum;

            bool isNum = Double.TryParse(Convert.ToString(Expression), System.Globalization.NumberStyles.Any, System.Globalization.NumberFormatInfo.InvariantInfo, out retNum);
            return isNum;
        }

        public string ImportExportFileGenerateCode(Stream dataStream)
        {
            //dynamic objRequest = common_function.read_request_web_service(dataStream);
            Dictionary<string, string> dictRequest = common_function.read_request_web_service_dict(dataStream);
            string server = dictRequest["host_name"];
            int port = Convert.ToInt32(dictRequest["port"]);
            string database_name = dictRequest["database_name"];
            string datadate = dictRequest["datadate"];
            string fileFull = dictRequest["file_path"];
            string object_import = dictRequest["object_import"];

            string[] a_date = datadate.Split('-');
            DataTable dt = new DataTable();
            // Thực thi câu SQL để lấy dữ liệu
            string sql;
            DateTime dDate = new DateTime(Convert.ToInt32(a_date[0]), Convert.ToInt32(a_date[1]), Convert.ToInt32(a_date[2]));
            DateTime current_date = DateTime.Now.Date;
            string s_yyyy_mm_dd = string.Format("{0}-{1:00}-{2:00}", dDate.Year, dDate.Month, dDate.Day);
            string date_ddmmyy = string.Format("{0}{1:00}{2:00}", dDate.Year, dDate.Month, dDate.Day);
            DirectoryInfo outputDir = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ExportExcelFile"));
            string file_name = "";
            DateTime thoigian = DateTime.Now;
            file_name = string.Format("{0}_{1}", string.Format("{0:yyyy-MM-dd_hh-mm-ss-tt}", DateTime.Now), "raw_data_generate_code.xlsx");
            FileInfo newFile = new FileInfo(outputDir.FullName + @"\" + file_name);
            using (ExcelPackage packageout = new ExcelPackage(newFile))
            {
                // Add a worksheet to the empty workbook
                ExcelWorksheet worksheetOut = packageout.Workbook.Worksheets.Add("Data");
                ExcelWorksheet worksheetImport = packageout.Workbook.Worksheets.Add("Import");
                // Add the headers
                // Note: Accessing cells by row index and column index
                System.Drawing.Font font_all = new System.Drawing.Font("Arial", 9);
                // Get the file we are going to process
                FileInfo existingFile = new FileInfo(fileFull);
                write_header_import(ref worksheetImport);

                // Open and read the XlSX file.
                using (ExcelPackage packagein = new ExcelPackage(existingFile))
                {
                    // Get the work book in the file
                    ExcelWorkbook workBook = packagein.Workbook;
                    if (workBook != null)
                    {
                        if (workBook.Worksheets.Count > 0)
                        {
                            // Get the first worksheet
                            ExcelWorksheet currentWs = workBook.Worksheets[1];
                            int startRow = 1;
                            for (int i = 1; i <= currentWs.Dimension.End.Column - 1; i++)
                            {
                                string s_column = Convert.ToString(currentWs.Cells[1, i].Value);
                                string s_type = Convert.ToString(currentWs.Cells[2, i].Value);
                                string s_size = Convert.ToString(currentWs.Cells[3, i].Value);
                                string s_text = s_column;
                                worksheetOut.Cells[startRow, 1].Value = s_column;
                                if (s_type == "i")
                                {
                                    worksheetOut.Cells[startRow, 3].Value = "Integer";
                                    worksheetImport.Cells[startRow + 1, 5].Value = "2";
                                }
                                else if (s_type == "c")
                                {
                                    worksheetOut.Cells[startRow, 3].Value = "char";
                                    worksheetImport.Cells[startRow + 1, 5].Value = "1";
                                }
                                else if (s_type == "f")
                                {
                                    worksheetOut.Cells[startRow, 3].Value = "float";
                                    worksheetImport.Cells[startRow + 1, 5].Value = "2";
                                }
                                else if (s_type == "d")
                                {
                                    worksheetOut.Cells[startRow, 3].Value = "date";
                                    worksheetImport.Cells[startRow + 1, 5].Value = "3";
                                }
                                else if (s_type == "m2o")
                                {
                                    worksheetOut.Cells[startRow, 3].Value = "m2o";
                                    worksheetImport.Cells[startRow + 1, 5].Value = "2";
                                }
                                else
                                {
                                    worksheetOut.Cells[startRow, 3].Value = s_type;
                                    worksheetImport.Cells[startRow + 1, 5].Value = "2";
                                }
                                if (s_size != "")
                                {
                                    worksheetOut.Cells[startRow, 4].Value = Convert.ToInt32(s_size);
                                }
                                else
                                {
                                    worksheetOut.Cells[startRow, 4].Value = s_size;
                                }
                                worksheetOut.Cells[startRow, 6].Value = s_text;
                                startRow = startRow + 1;
                                worksheetImport.Cells[startRow, 1].Value = "";
                                worksheetImport.Cells[startRow, 2].Value = s_column;
                                worksheetImport.Cells[startRow, 3].Value = s_column;
                                worksheetImport.Cells[startRow, 4].Value = startRow - 1;
                                worksheetImport.Cells[startRow, 6].Value = "True";
                                worksheetImport.Cells[startRow, 7].Value = "0";
                            }

                        }
                    }
                }
                packageout.Save();
            }
            return outputDir.FullName + @"\" + file_name;
        }

        public string ConvertExcelToXLSX(Stream dataStream)
        {
            Dictionary<string, string> dictRequest = common_function.read_request_web_service_dict(dataStream);
            string url = dictRequest["url"];
            string[] filePaths = System.IO.Directory.GetFiles(url);
            var app = new Microsoft.Office.Interop.Excel.Application();
            int i = 0;
            while (i < filePaths.Length)
            {
                FileInfo existingFile = new FileInfo(filePaths[i]);
                var wb = app.Workbooks.Open(filePaths[i]);
                wb.SaveAs(Filename: filePaths[i] + "x", FileFormat: Microsoft.Office.Interop.Excel.XlFileFormat.xlOpenXMLWorkbook);
                wb.Close();
                app.Quit();
                i = i + 1;
            }
            return "";
        }
        public string MergeExcelFile(Stream dataStream)
        {
            //dynamic objRequest = common_function.read_request_web_service(dataStream);
            Dictionary<string, string> dictRequest = common_function.read_request_web_service_dict(dataStream);
            string n_col = dictRequest["n_col"];
            int start_value = Convert.ToInt32(dictRequest["start_value"]);
            string url = dictRequest["url"];

            // Thực thi câu SQL để lấy dữ liệu
            string sql;
            DateTime current_date = DateTime.Now.Date;
            string s_yyyy_mm_dd = string.Format("{0}-{1:00}-{2:00}", current_date.Year, current_date.Month, current_date.Day);
            string date_ddmmyy = string.Format("{0}{1:00}{2:00}", current_date.Year, current_date.Month, current_date.Day);
            DirectoryInfo outputDir = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ExportExcelFile"));
            string file_name = "";
            DateTime thoigian = DateTime.Now;
            file_name = string.Format("{0}_{1}", string.Format("{0:yyyy-MM-dd_hh-mm-ss-tt}", DateTime.Now), "raw_data_generate_code.xlsx");
            FileInfo newFile = new FileInfo(outputDir.FullName + @"\" + file_name);
            using (ExcelPackage packageout = new ExcelPackage(newFile))
            {
                // Add a worksheet to the empty workbook
                ExcelWorksheet worksheetOut = packageout.Workbook.Worksheets.Add("Data");
                // Add the headers
                // Note: Accessing cells by row index and column index
                System.Drawing.Font font_all = new System.Drawing.Font("Arial", 9);
                string[] filePaths = System.IO.Directory.GetFiles(url);
                int i =0;
                int row_total = 2;
                while (i < filePaths.Length)
                {
                    FileInfo existingFile = new FileInfo(filePaths[i]);
                    using (ExcelPackage packagein = new ExcelPackage(existingFile))
                    {
                        // Get the work book in the file
                        ExcelWorkbook workBook = packagein.Workbook;
                        if (workBook != null)
                        {
                            if (workBook.Worksheets.Count > 0)
                            {
                                // Get the first worksheet
                                ExcelWorksheet currentWs = workBook.Worksheets[1];
                                int i_detail = start_value;
                                while (i_detail <= currentWs.Dimension.End.Row)
                                {
                                    string s_test = Convert.ToString(currentWs.Cells[i_detail, 1].Value);
                                    s_test = s_test.Trim();
                                    if (s_test.Length > 3 && s_test.Substring(s_test.Length - 3) == "VND")
                                    {
                                        for (int col_i = 1; col_i <= currentWs.Dimension.End.Column - 1; col_i++)
                                        {
                                            string s_column = Convert.ToString(currentWs.Cells[i_detail, col_i].Value);
                                            worksheetOut.Cells[row_total, col_i].Value = s_column;
                                        }
                                        i_detail = i_detail + 1;
                                        row_total = row_total + 1;
                                    }
                                    else
                                    {
                                        i_detail = i_detail + 1;
                                    }
                                    
                                }
                            }
                        }
                    }
                    i = i + 1;
                }
                packageout.Save();
            }
            return outputDir.FullName + @"\" + file_name;
        }

        public string MergeSheetExcelFile(Stream dataStream)
        {
            //dynamic objRequest = common_function.read_request_web_service(dataStream);
            Dictionary<string, string> dictRequest = common_function.read_request_web_service_dict(dataStream);
            string n_col = dictRequest["n_col"];
            int start_value = Convert.ToInt32(dictRequest["start_value"]);
            string url = dictRequest["url"];
            string fileFull = dictRequest["file_path"];

            // Thực thi câu SQL để lấy dữ liệu
            string sql;
            DateTime current_date = DateTime.Now.Date;
            string s_yyyy_mm_dd = string.Format("{0}-{1:00}-{2:00}", current_date.Year, current_date.Month, current_date.Day);
            string date_ddmmyy = string.Format("{0}{1:00}{2:00}", current_date.Year, current_date.Month, current_date.Day);
            DirectoryInfo outputDir = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ExportExcelFile"));
            string file_name = "";
            DateTime thoigian = DateTime.Now;
            file_name = string.Format("{0}_{1}", string.Format("{0:yyyy-MM-dd_hh-mm-ss-tt}", DateTime.Now), "raw_data_generate_code.xlsx");
            FileInfo newFile = new FileInfo(outputDir.FullName + @"\" + file_name);
            using (ExcelPackage packageout = new ExcelPackage(newFile))
            {
                // Add a worksheet to the empty workbook
                ExcelWorksheet worksheetOut = packageout.Workbook.Worksheets.Add("Data");
                // Add the headers
                // Note: Accessing cells by row index and column index
                System.Drawing.Font font_all = new System.Drawing.Font("Arial", 9);
                FileInfo existingFile = new FileInfo(fileFull);
                if (fileFull.Substring(fileFull.Length - 3) == "xls")
                {
                    //log.Error(string.Format("convert begin"));
                    var app = new Microsoft.Office.Interop.Excel.Application();
                    //log.Error(string.Format("1" + fileFull));
                    var wb = app.Workbooks.Open(fileFull);
                    //log.Error(string.Format("2"));
                    wb.SaveAs(Filename: fileFull + "x", FileFormat: Microsoft.Office.Interop.Excel.XlFileFormat.xlOpenXMLWorkbook);
                    //log.Error(string.Format("3"));
                    wb.Close();
                    //log.Error(string.Format("4"));
                    app.Quit();
                    //log.Error(string.Format("5"));
                    fileFull = fileFull + "x";
                    //log.Error(string.Format("5"));
                    existingFile = new FileInfo(fileFull);
                    //log.Error(string.Format("convert end"));
                }

                // Open and read the XlSX file.
                using (ExcelPackage package = new ExcelPackage(existingFile))
                {
                    // Get the work book in the file
                    ExcelWorkbook workBook = package.Workbook;
                    if (workBook != null)
                    {
                        if (workBook.Worksheets.Count > 0)
                        {
                            int i = 1;
                            int row_total = 1;
                            while (i <= workBook.Worksheets.Count)
                            {
                                ExcelWorksheet currentWs = workBook.Worksheets[i];
                                int i_detail = 2;
                                if (i==1)
                                {
                                    i_detail = 1;
                                }
                                bool cont = true;
                                while (i_detail <= currentWs.Dimension.End.Row && cont)
                                {
                                    string stt = Convert.ToString(currentWs.Cells[i_detail, 1].Value);
                                    if (stt == "")
                                    {
                                        cont = false;
                                    }
                                    int i_template = 1;
                                    while (i_template <= Convert.ToInt32(n_col))
                                    {
                                        string value = Convert.ToString(currentWs.Cells[i_detail, i_template].Value).Trim().Replace("'", "''");
                                        worksheetOut.Cells[row_total, i_template].Value = value;
                                        i_template = i_template + 1;
                                    }
                                    i_detail = i_detail + 1;
                                    row_total = row_total + 1;
                                }
                                i = i + 1;
                            }
                        }
                    }
                }
                worksheetOut.Cells.Style.Font.SetFromFont(font_all);
                packageout.Save();
            }
            return outputDir.FullName + @"\" + file_name;
        }
        private void write_header_import(ref ExcelWorksheet worksheetImport)
        {
            worksheetImport.Cells[1, 1].Value = "id";
            worksheetImport.Cells[1, 2].Value = "name";
            worksheetImport.Cells[1, 3].Value = "name_excel";
            worksheetImport.Cells[1, 4].Value = "order_by";
            worksheetImport.Cells[1, 5].Value = "col_type_sql_id/Database ID";
            worksheetImport.Cells[1, 6].Value = "is_value_excel";
            worksheetImport.Cells[1, 7].Value = "import_config_header_id/Database ID";
        }
        private string create_sql_insert_one2many(string s_object_o2m, string field_m2o_of_o2m, string list_field_o2m)
        {
            string sresult = "";
            string[] a_field = list_field_o2m.Split(';');
            string svalue = "";
            foreach (string detail in a_field)
            {
                svalue = svalue + detail.Split('~')[0] + ",";
            }
            svalue = svalue.Trim(',');
            sresult = string.Format("insert into {0} ({1}, {2}) values ", s_object_o2m, svalue, field_m2o_of_o2m);
            return sresult;
        }
        private string get_value_base_on_object_and_field_name(string s_value, string s_object, string s_field_name)
        {
            return string.Format("select id from {0} where {1} = '{2}'", s_object, s_field_name, s_value);
        }

        private int get_index_datadate(DataTable data_config, string s_field_name)
        {
            bool found = false;
            int i = 0;
            int iresult = 0;
            while (i < data_config.Rows.Count && !found)
            {
                if (s_field_name.ToLower() == data_config.Rows[i]["name"].ToString().ToLower())
                {
                    found = true;
                    iresult = Convert.ToInt32(data_config.Rows[i]["order_by"].ToString());
                }
                else
                {
                    i++;
                }
            }
            return iresult;
        }
        
        private string get_value_base_on_object_relation_and_field_name(string s_value, string s_object, string s_object_domain_col_name)
        {
            return string.Format("select {0} from {1} where id = '{2}'", s_object_domain_col_name, s_object, s_value);
        }
        private string check_input_value(ExcelWorksheet currentWS, int startRow)
        {
            string s_result = "";
            if (Convert.ToString(currentWS.Cells[startRow, 1].Value).Trim() != "bc_id" &&
                Convert.ToString(currentWS.Cells[startRow, 1].Value).Trim() != "ĐKCC_ID")
            {
                s_result += "Sai vị trí cột ĐKCC_ID(1);";
            }
            if (Convert.ToString(currentWS.Cells[startRow, 2].Value).Trim() != "ngay_khai_bao" &&
                Convert.ToString(currentWS.Cells[startRow, 2].Value).Trim() != "Ngày khai báo")
            {
                s_result += "Sai vị trí cột Ngày khai báo(2)";
            }
            if (Convert.ToString(currentWS.Cells[startRow, 3].Value).Trim() != "so_cong_van" &&
                Convert.ToString(currentWS.Cells[startRow, 3].Value).Trim() != "Số công văn")
            {
                s_result += "Sai vị trí cột Số công văn(3)";
            }
            if (Convert.ToString(currentWS.Cells[startRow, 4].Value).Trim() != "ngay_ban_hanh" &&
                Convert.ToString(currentWS.Cells[startRow, 4].Value).Trim() != "Ngày ban hành")
            {
                s_result += "Sai vị trí cột Ngày ban hành(4)";
            }
            if (Convert.ToString(currentWS.Cells[startRow, 5].Value).Trim() != "ngay_hieu_luc" &&
                Convert.ToString(currentWS.Cells[startRow, 5].Value).Trim() != "Ngày hiệu lực")
            {
                s_result += "Sai vị trí cột Ngày hiệu lực(5)";
            }
            if (Convert.ToString(currentWS.Cells[startRow, 6].Value).Trim() != "ngay_ket_thuc" &&
                Convert.ToString(currentWS.Cells[startRow, 6].Value).Trim() != "Ngày kết thúc")
            {
                s_result += "Sai vị trí cột Ngày kết thúc(6)";
            }
            if (Convert.ToString(currentWS.Cells[startRow, 7].Value).Trim() != "phan_he" &&
                Convert.ToString(currentWS.Cells[startRow, 7].Value).Trim() != "Phân hệ")
            {
                s_result += "Sai vị trí cột Phân hệ(7)";
            }
            if (Convert.ToString(currentWS.Cells[startRow, 8].Value).Trim() != "loai_tai_san" &&
                Convert.ToString(currentWS.Cells[startRow, 8].Value).Trim() != "Loại tài sản")
            {
                s_result += "Sai vị trí cột Loại tài sản(8)";
            }
            if (Convert.ToString(currentWS.Cells[startRow, 9].Value).Trim() != "chinh_sach_ftp" &&
                Convert.ToString(currentWS.Cells[startRow, 9].Value).Trim() != "Chính sách FTP")
            {
                s_result += "Sai vị trí cột Chính sách FTP(9)";
            }
            if (Convert.ToString(currentWS.Cells[startRow, 10].Value).Trim() != "phan_loai_ftp_cc" &&
                Convert.ToString(currentWS.Cells[startRow, 10].Value).Trim() != "Phân loại FTP cuối cùng")
            {
                s_result += "Sai vị trí cột Phân loại FTP cuối cùng(10)";
            }
            if (Convert.ToString(currentWS.Cells[startRow, 11].Value).Trim() != "dk_ap_dung" &&
                Convert.ToString(currentWS.Cells[startRow, 11].Value).Trim() != "Điều kiện áp dụng")
            {
                s_result += "Sai vị trí cột Số Điều kiện áp dụng(11)";
            }
            if (Convert.ToString(currentWS.Cells[startRow, 12].Value).Trim() != "ftp_cuoi_cung" &&
                Convert.ToString(currentWS.Cells[startRow, 12].Value).Trim() != "FTP cuối cùng")
            {
                s_result += "Sai vị trí cột FTP cuối cùng(12)";
            }
            if (Convert.ToString(currentWS.Cells[startRow, 13].Value).Trim() != "cong_thuc_ftp_cc" &&
                Convert.ToString(currentWS.Cells[startRow, 13].Value).Trim() != "Công thức FTP cuối cùng")
            {
                s_result += "Sai vị trí cột Công thức FTP cuối cùng(13)";
            }
            if (Convert.ToString(currentWS.Cells[startRow, 14].Value).Trim() != "mo_ta" &&
                Convert.ToString(currentWS.Cells[startRow, 14].Value).Trim() != "Mô tả")
            {
                s_result += "Sai vị trí cột Mô tả(14)";
            }
            return s_result;
        }

        private string check_input_import_file_system(ExcelWorksheet currentWS, int startRow, string object_import, DataTable data_config)
        {
            string s_result = "";
            for (int i = 0; i <= data_config.Rows.Count - 1; i++)
            {
                if (Convert.ToBoolean(data_config.Rows[i]["is_value_excel"].ToString()))
                {
                    int index = Convert.ToInt32(data_config.Rows[i]["order_by"]);
                    string name_excel = data_config.Rows[i]["name_excel"].ToString();
                    if (Convert.ToString(currentWS.Cells[startRow, index].Value).Trim() != name_excel)
                    {
                        s_result += string.Format("Sai vị trí cột {0} Giá trị đúng là: {1};", index, name_excel);
                    }
                }
            }
            return s_result;
        }

        private string create_sql_insert_import_file_system(DataTable data_config)
        {
            string s_result = "";
            for (int i = 0; i <= data_config.Rows.Count - 1; i++)
            {
                if (data_config.Rows[i]["col_type_sql_name"].ToString().ToLower() != "o2m")
                {
                    string name = data_config.Rows[i]["name"].ToString();
                    s_result = s_result + "," + name;
                }
            }
            if (s_result.Length >0)
            {
                s_result = s_result.Substring(1);
            }
            return s_result;
        }

        private string check_input_value_xuly_luong(ExcelWorksheet currentWS, int startRow)
        {
            string s_result = "";
            if (Convert.ToString(currentWS.Cells[startRow, 1].Value).Trim() != "Account Name" &&
                Convert.ToString(currentWS.Cells[startRow, 1].Value).Trim() != "Account Name")
            {
                s_result += "Sai vị trí cột Account Name(1);";
            }
            if (Convert.ToString(currentWS.Cells[startRow, 2].Value).Trim() != "Amount(VND)" &&
                Convert.ToString(currentWS.Cells[startRow, 2].Value).Trim() != "Amount(VND)")
            {
                s_result += "Sai vị trí cột Amount(VND)(2)";
            }
            if (Convert.ToString(currentWS.Cells[startRow, 3].Value).Trim() != "AccountNumber" &&
                Convert.ToString(currentWS.Cells[startRow, 3].Value).Trim() != "AccountNumber")
            {
                s_result += "Sai vị trí cột AccountNumber(3)";
            }
            if (Convert.ToString(currentWS.Cells[startRow, 4].Value).Trim() != "Bank Name" &&
                Convert.ToString(currentWS.Cells[startRow, 4].Value).Trim() != "Bank Name")
            {
                s_result += "Sai vị trí cột Bank Name(4)";
            }
            if (Convert.ToString(currentWS.Cells[startRow, 5].Value).Trim() != "nd" &&
                Convert.ToString(currentWS.Cells[startRow, 5].Value).Trim() != "nd")
            {
                s_result += "Sai vị trí cột nd(5)";
            }
          
            return s_result;
        }

        public string import_file_excel_into_xuly_luong(Stream dataStream)
        {
            dynamic objRequest = common_function.read_request_web_service(dataStream);
            string server = objRequest.host_name;
            int port = objRequest.port;
            string database_name = objRequest.database_name;
            string datadate = objRequest.datadate;
            string fileFull = objRequest.file_path;
            string khdn_xuly_luong_id = objRequest.khdn_xuly_luong_id;
            string[] a_date = datadate.Split('-');
            string khdn_xuly_luong_template_header_id = objRequest.khdn_xuly_luong_template_header_id;
            DataTable dt = new DataTable();
            // Thực thi câu SQL để lấy dữ liệu

            DateTime dDate = new DateTime(Convert.ToInt32(a_date[0]), Convert.ToInt32(a_date[1]), Convert.ToInt32(a_date[2]));
            DateTime current_date = DateTime.Now.Date;
            string s_yyyy_mm_dd = string.Format("{0}-{1:00}-{2:00}", dDate.Year, dDate.Month, dDate.Day);
            string date_ddmmyy = string.Format("{0}{1:00}{2:00}", dDate.Year, dDate.Month, dDate.Day);
            string mresult = "TRUE";
            try
            {
                if (true)
                {
                    // Get the file we are going to process
                    FileInfo existingFile = new FileInfo(fileFull);
                    // Open and read the XlSX file.
                    using (ExcelPackage package = new ExcelPackage(existingFile))
                    {
                        // Get the work book in the file
                        ExcelWorkbook workBook = package.Workbook;
                        if (workBook != null)
                        {
                            if (workBook.Worksheets.Count > 0)
                            {
                                // Get the first worksheet
                                ExcelWorksheet currentWs = workBook.Worksheets[1];
                                int startRow = 1;
                                // read some data
                                //string r_checking = check_input_value_xuly_luong(currentWs, startRow);
                                //if (r_checking != "")
                                //{
                                //    return r_checking;
                                //}
                                int i_detail = startRow + 1;
                                int result_ex = 0;
                                bool cont = true;
                                string sql = "";
                                sql = "select excel_name, db_name from dv_khdn_xuly_luong_template_detail where khdn_xuly_luong_template_header_id = " + khdn_xuly_luong_template_header_id + " order by excel_name";
                                DataTable data_detail = common_sql.GetData(sql, server, port, database_name);
                                string sql_insert = "";
                                int i_template = 0;
                                if (data_detail.Rows.Count > 0)
                                {
                                    while (i_template < data_detail.Rows.Count)
                                    {
                                        string excel_name = data_detail.Rows[i_template]["excel_name"].ToString().Trim();
                                        string db_name = data_detail.Rows[i_template]["db_name"].ToString().Trim();
                                        sql_insert = sql_insert + db_name + ",";
                                        i_template += 1;
                                    }
                                    
                                }
                                sql = "insert into dv_khdn_xuly_luong_detail_import ( " + sql_insert +
                                "khdn_xuly_luong_id, state ";
                                sql += " ) values ";
                                int num_row = 1;
                                string sql_row = "";
                                common_sql.ExecuteNoneQueryPostgree(string.Format("delete from dv_khdn_xuly_luong_detail_import where khdn_xuly_luong_id = {0}", khdn_xuly_luong_id), server, port, database_name);
                                while (i_detail <= currentWs.Dimension.End.Row && cont)
                                {
                                    string donvi = Convert.ToString(currentWs.Cells[i_detail, 1].Value);
                                    if (donvi == "")
                                    {
                                        cont = false;
                                    }
                                    else
                                    {
                                        datadate = s_yyyy_mm_dd;
                                        string sql_value = "";
                                        i_template = 0;
                                        while (i_template < data_detail.Rows.Count)
                                        {
                                            sql_value = sql_value + "";
                                            string excel_name = data_detail.Rows[i_template]["excel_name"].ToString().Trim().Replace("  ", " ");
                                            string db_name = data_detail.Rows[i_template]["db_name"].ToString().Trim();
                                            int index_x =Convert.ToInt32(Encoding.ASCII.GetBytes(excel_name)[0]) - 96;
                                            string value = Convert.ToString(currentWs.Cells[i_detail, index_x].Value).Trim().Replace("'", "''");
                                            if (db_name == "amount")
                                            {
                                                sql_value = sql_value + string.Format("{0},", value);
                                            }
                                            else
                                            {
                                                sql_value = sql_value + string.Format("N'{0}',", value);
                                            }
                                            i_template += 1;
                                        }
                                        string sql_row_cur = "(" + sql_value + khdn_xuly_luong_id.ToString() + ",'draft' )" ;
                                        sql_row = sql_row + sql_row_cur + ",";
                                        num_row += 1;
                                        if (num_row >= 200)
                                        {
                                            sql_row = sql_row.Trim(',');
                                            result_ex = common_sql.ExecuteNoneQueryPostgree(sql + sql_row, server, port, database_name);
                                            num_row = 1;
                                            sql_row = "";
                                        }
                                        i_detail += 1;
                                    }
                                }
                                sql_row = sql_row.Trim(',');
                                if (sql_row.Length > 0)
                                {
                                    result_ex = common_sql.ExecuteNoneQueryPostgree(sql + sql_row, server, port, database_name);
                                }
                            }
                        }
                    }

                }
                else
                {
                    mresult = "Could not find excecuting path";
                    //MessageBox.Show("Could not find excecuting path.");
                }
            }
            catch (IOException ioEx)
            {
                if (!String.IsNullOrEmpty(ioEx.Message))
                {
                    if (ioEx.Message.Contains("because it is being used by another process."))
                    {
                        mresult = "Could not read example data. Please make sure it not open in Excel.";
                        //MessageBox.Show("Could not read example data. Please make sure it not open in Excel.");
                    }
                }
                mresult = string.Format("Could not read example data. {0}, {1}", ioEx.Message, ioEx);
                //MessageBox.Show(string.Format("Could not read example data. {0}, {1}", ioEx.Message, ioEx));
            }
            catch (Exception ex)
            {
                mresult = ex.Message;
                //MessageBox.Show(string.Format("An error occured while reading example data. {0}, {1}", ex.Message, ex));
            }
            finally
            {
                //MessageBox.Show("Import Hoàng Tất");
            }
            return mresult;
        }
    }
}
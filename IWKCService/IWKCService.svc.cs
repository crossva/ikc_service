using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Data;
using System.Collections;
using IWKCService;
using IWKCService.sync_database;
using Newtonsoft.Json;
using System.Net.Mail;
using System.Web;
using System.Data.Odbc;
using System.IO;
using System.IO.Compression;
using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using OfficeOpenXml.Style;
using DevExpress.XtraCharts;
using DevExpress.XtraReports.UI;
using DevExpress.XtraRichEdit;

namespace IWKCService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "IWKCService" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select IWKCService.svc or IWKCService.svc.cs at the Solution Explorer and start debugging.
    public class IWKCService : IIWKCService
    {
        public void DoWork()
        {
        }
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public string CreateExcelFile(Stream dataStream)
        {
            StreamReader reader = new StreamReader(dataStream);
            string jsonObject = reader.ReadToEnd();
            dynamic objRequest = Newtonsoft.Json.JsonConvert.DeserializeObject(jsonObject);
            dynamic responseObj = new System.Dynamic.ExpandoObject();
            string card = objRequest.Card;
            string module = objRequest.Module;
            responseObj.Content = "Cau vo";
            return Newtonsoft.Json.JsonConvert.SerializeObject(responseObj);
        }
        //Begin CauVo
        /// <summary>
        /// xuất cho theo dõi chi phí
        /// </summary>
        /// <param name="dataStream"></param>
        /// <returns></returns>
        public string SyncDBFromFoxPostgreeWithPara_BK(Stream dataStream)
        {
            dynamic objRequest = common_function.read_request_web_service(dataStream);
            string sql_execute = objRequest.sql_execute;
            string server = objRequest.host_name;
            int port = objRequest.port;
            string folder_path = objRequest.folder_path;
            string database_name = objRequest.database_name;
            DataTable dt = new DataTable();
            // Thực thi câu SQL để lấy dữ liệu
            //string sConn = "Driver={Microsoft Visual FoxPro Driver};SourceType=DBF;SourceDB=" + folder_path + ";Exclusive=No; Collate=Machine;NULL=NO;DELETED=YES;BACKGROUNDFETCH=NO;";
            //string sConn = "Driver={FoxPro64};SourceType=DBF;SourceDB=" + folder_path + ";Exclusive=No; Collate=Machine;NULL=NO;DELETED=YES;BACKGROUNDFETCH=NO;";
            //string sConn = "Provider=Microsoft.ACE.OLEDB.12.0;Extended Properties=dBASE IV;Data Source='" + folder_path + "'";
            //string sConn = "Driver={FoxPro};" + "Driverid=277;" + @"Dbq=V:\";
            //string sConn = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + folder_path + ";Extended Properties=dBASE IV;";
            //string sConn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + folder_path + ";Extended Properties=dBASE IV;";
            //string sConn = "Provider=vfpoledb;DSN=FoxPro64;";
            string sConn = "Provider=vfpoledb;DSN=FoxPro32;";
            //string sConn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + folder_path + ";Extended Properties=dBASE IV;User ID=Admin;Password=;";
            //string sConn = "Provider=vfpoledb;Data Source=" + folder_path + "\\290216cif_all_date.310.dbf;Collating Sequence=machine;";
            //string sConn = "Provider=vfpoledb;Data Source=" + folder_path + ";Collating Sequence=general;";
            //string sConn = @"Provider=vfpoledb;Data Source=" + folder_path + ";Collating Sequence=machine;";
            OdbcConnection oConn = null;
            oConn = common_sql.ConnectionFoxPro("Driver={Microsoft Visual FoxPro Driver};SourceType=DBF;SourceDB=" + folder_path + ";Exclusive=No; Collate=Machine;NULL=NO;DELETED=YES;BACKGROUNDFETCH=NO;");
            oConn = common_sql.ConnectionFoxPro("Driver={FoxPro64};SourceType=DBF;SourceDB=" + folder_path + ";Exclusive=No; Collate=Machine;NULL=NO;DELETED=YES;BACKGROUNDFETCH=NO;");
            oConn = common_sql.ConnectionFoxPro("Provider=Microsoft.ACE.OLEDB.12.0;Extended Properties=dBASE IV;Data Source='" + folder_path + "'");
            oConn = common_sql.ConnectionFoxPro("Driver={FoxPro32};" + "Driverid=277;" + @"Dbq=V:\");
            oConn = common_sql.ConnectionFoxPro("Driver={FoxPro64};" + "Driverid=277;" + @"Dbq=V:\");
            oConn = common_sql.ConnectionFoxPro("Provider=vfpoledb;DSN=FoxPro64;");
            oConn = common_sql.ConnectionFoxPro("Provider=vfpoledb;DSN=FoxPro32;");
            oConn = common_sql.ConnectionFoxPro("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + folder_path + ";Extended Properties=dBASE IV;User ID=Admin;Password=;");
            oConn = common_sql.ConnectionFoxPro("Provider=vfpoledb;Data Source=" + folder_path + ";Collating Sequence=machine;");
            oConn = common_sql.ConnectionFoxPro("");
            DateTime dDate = DateTime.Now;
            dDate = dDate.AddDays(-1);
            string date_ddmmyy = string.Format("{0}{1}{2}", dDate.Day, dDate.Month, dDate.Year - 2000);
            string SelectQRY = string.Format(@"SELECT * FROM {0}\290216cif_all_date.310.dbf", folder_path, date_ddmmyy);

            dt = common_sql.GetDataFoxPro(sConn, SelectQRY, true);
            // Thực thi tạo file excel
            //sync_database.sync_database_from_dltho ObjGenerate = new sync_database.();
            //string file_generate = ObjGenerate.create_file_excel(dt);
            // Trả về file_name 
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "cauvo";
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string SyncDBFromFoxPostgreeWithPara(Stream dataStream)
        {
            dynamic objRequest = common_function.read_request_web_service(dataStream);
            string sql_execute = objRequest.sql_execute;
            string server = objRequest.host_name;
            int port = objRequest.port;
            string folder_path = objRequest.folder_path;
            string database_name = objRequest.database_name;
            string folder_path_zip = objRequest.folder_path_zip;
            string host_ftp = objRequest.host_ftp; //"ftpmn.bidvbank.bidv.com";
            string url_ftp = objRequest.url_ftp; //"FTPData/ChiNhanh/MienNam/TPHCM/APP/DLGoc";
            string user_ftp = objRequest.user_ftp; //"user_ftp";
            string pass_ftp = objRequest.pass_ftp; //"pass_ftp";
            string url_dlg_zip = objRequest.url_dlg_zip; //"url_dlg_zip";
            string url_dlg_extract = objRequest.url_dlg_extract; //"url_dlg_extract";
            DataTable dt = new DataTable();
            // Thực thi câu SQL để lấy dữ liệu

            DateTime dDate = DateTime.Now;
            dDate = dDate.AddDays(-1);
            string date_ddmmyy = string.Format("{0}{1:00}{2}", dDate.Day, dDate.Month, dDate.Year - 2000);
            // thực thi đọc file CIF ALL Date
            DirectoryInfo extract_path = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TempFile"));
            url_dlg_extract = common_function.create_folder_file_name(dDate.Year.ToString(), url_dlg_extract);
            url_dlg_zip = common_function.create_folder_file_name(dDate.Year.ToString(), url_dlg_zip);

            string file_name =string.Format("{0}cif_all_date.310", date_ddmmyy);
            string file_full_name = common_function.get_file_by_ftp(host_ftp, url_ftp, user_ftp, pass_ftp, extract_path.FullName, file_name, folder_path, url_dlg_zip, url_dlg_extract);
            if (file_full_name == "")
            {
                /// không tồn tại file
                log.Error(string.Format("không tồn tại file zip {0}", file_full_name));
            }
            else
            {
                log.Error(string.Format("tim duoc file va tao file {0}", file_full_name));
                dt = ParseDBF.ReadDBF(file_full_name);
                log.Error(string.Format("Da doc file, bat dau dau vao sql"));
                sync_database.sync_database_dltho.ExecuteInsertIntoCifAllDate(dt, server, port, database_name);
                //File.Delete(path_file_name);
            }
            // thực thi đọc file CFMast
            file_name =string.Format("{0}cfmast.310", date_ddmmyy);
            file_full_name = common_function.get_file_by_ftp(host_ftp, url_ftp, user_ftp, pass_ftp, extract_path.FullName, file_name, folder_path, url_dlg_zip, url_dlg_extract);
            if (file_full_name == "")
            {
                /// không tồn tại file
                log.Error(string.Format("không tồn tại file zip {0}", file_full_name));
            }
            else
            {
                log.Error(string.Format("tim duoc file va tao file {0}", file_full_name));
                dt = ParseDBF.ReadDBF(file_full_name);
                log.Error(string.Format("Da doc file, bat dau dau vao sql"));
                sync_database.sync_database_dltho.ExecuteInsertIntoCFMast(dt, server, port, database_name);
                //File.Delete(path_file_name);
            }

            // Trả về file_name 
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "success";
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string SyncDBFromFoxPostgreeForFTP(Stream dataStream)
        {
            dynamic objRequest = common_function.read_request_web_service(dataStream);
            string sql_execute = objRequest.sql_execute;
            string server = objRequest.host_name;
            int port = objRequest.port;
            string folder_path = objRequest.folder_path;
            string database_name = objRequest.database_name;
            string folder_path_zip = objRequest.folder_path_zip;
            string host_ftp = objRequest.host_ftp; //"ftpmn.bidvbank.bidv.com";
            string url_ftp = objRequest.url_ftp; //"FTPData/ChiNhanh/MienNam/TPHCM/APP/DLGoc";
            string user_ftp = objRequest.user_ftp; //"user_ftp";
            string pass_ftp = objRequest.pass_ftp; //"pass_ftp";
            string datadate = objRequest.datadate; //"pass_ftp";
            string url_dlg_zip = objRequest.url_dlg_zip; //"url_dlg_zip";
            string url_dlg_extract = objRequest.url_dlg_extract; //"url_dlg_extract";
            string[] a_date = datadate.Split('-');
            string result = "success";
            DataTable dt = new DataTable();
            // Thực thi câu SQL để lấy dữ liệu

            DateTime dDate = new DateTime(Convert.ToInt32(a_date[0]),Convert.ToInt32(a_date[1]),Convert.ToInt32(a_date[2]));
            //dDate = dDate.AddDays(-1);
            string date_ddmmyy = string.Format("{0}{1:00}{2:00}", dDate.Year, dDate.Month, dDate.Day);
            string s_yyyy_mm_dd = string.Format("{0}-{1:00}-{2:00}", dDate.Year, dDate.Month, dDate.Day);
            // thực thi đọc file CIF ALL Date
            //LN20160531_310TNCP_v1_2
            DirectoryInfo extract_path = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TempFile"));
            url_dlg_extract = common_function.create_folder_file_name(dDate.Year.ToString(), url_dlg_extract);
            url_dlg_zip = common_function.create_folder_file_name(dDate.Year.ToString(), url_dlg_zip);

            string file_name = string.Format("LN{0}_310TNCP_v1_2",date_ddmmyy);
            string file_full_name = common_function.get_file_by_ftp(host_ftp, url_ftp, user_ftp, pass_ftp, extract_path.FullName, file_name, folder_path, url_dlg_zip, url_dlg_extract);
            if (file_full_name == "")
            {
                /// không tồn tại file
                log.Error(string.Format("không tồn tại file zip {0}", file_full_name));
                result = "faile";
            }
            else
            {
                log.Error(string.Format("tim duoc file va tao file {0}", file_full_name));
                dt = ParseDBF.ReadDBF(file_full_name);
                log.Error(string.Format("Da doc file, bat dau dau vao sql"));
                sync_database.sync_database_dltho.ExecuteInsertInto_dv_ftp_dlt_ln_dd(dt, server, port, database_name, "dv_ftp_dlt_ln", s_yyyy_mm_dd);
                //File.Delete(path_file_name);
            }
            // thực thi đọc file CFMast
            file_name = string.Format("DD{0}_310TNCP_v1_2", date_ddmmyy);
            file_full_name = common_function.get_file_by_ftp(host_ftp, url_ftp, user_ftp, pass_ftp, extract_path.FullName, file_name, folder_path, url_dlg_zip, url_dlg_extract);
            if (file_full_name == "")
            {
                /// không tồn tại file
                log.Error(string.Format("không tồn tại file zip {0}", file_full_name));
                result = "faile";
            }
            else
            {
                log.Error(string.Format("tim duoc file va tao file {0}", file_full_name));
                dt = ParseDBF.ReadDBF(file_full_name);
                log.Error(string.Format("Da doc file, bat dau dau vao sql"));
                sync_database.sync_database_dltho.ExecuteInsertInto_dv_ftp_dlt_ln_dd(dt, server, port, database_name, "dv_ftp_dlt_dd", s_yyyy_mm_dd);
                //File.Delete(path_file_name);
            }

            // Trả về file_name 
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string SyncDBFromFoxPostgreeForDLTHO(Stream dataStream)
        {
            dynamic objRequest = common_function.read_request_web_service(dataStream);
            string sql_execute = objRequest.sql_execute;
            string server = objRequest.host_name;
            int port = objRequest.port;
            string folder_path = objRequest.folder_path;
            string database_name = objRequest.database_name;
            string folder_path_zip = objRequest.folder_path_zip;
            string host_ftp = objRequest.host_ftp; //"ftpmn.bidvbank.bidv.com";
            string url_ftp = objRequest.url_ftp; //"FTPData/ChiNhanh/MienNam/TPHCM/APP/DLGoc";
            string user_ftp = objRequest.user_ftp; //"user_ftp";
            string pass_ftp = objRequest.pass_ftp; //"pass_ftp";
            string datadate = objRequest.datadate; //"";
            string[] a_date = datadate.Split('-');
            string table_postgree = objRequest.table_postgree;
            string table_fox = objRequest.table_fox;
            string url_dlg_zip = objRequest.url_dlg_zip; //"url_dlg_zip";
            string url_dlg_extract = objRequest.url_dlg_extract; //"url_dlg_extract";
            string get_date_into_sql = objRequest.get_date_into_sql; //"get_date_into_sql";
            string only_data_lastest = objRequest.only_data_lastest; //"only_data_lastest";
            string table_current = objRequest.table_current; //"table_current";
            string id_get_status_cur = objRequest.id_get_status_cur; //id_get_status_cur
            string sync_to_sql_header_id = objRequest.sync_to_sql_header_id; //sync_to_sql_header_id
            string get_data_cur_any_date = objRequest.get_data_cur_any_date; //get_data_cur_any_date
            string num_date_cur = objRequest.num_date_cur; //num_date_cur
            
            DataTable dt = new DataTable();
            DataTable dt_column = new DataTable();
            // Thực thi câu SQL để lấy dữ liệu
            string status_result = "success";
            DateTime dDate = new DateTime(Convert.ToInt32(a_date[0]), Convert.ToInt32(a_date[1]), Convert.ToInt32(a_date[2]));
            //dDate = dDate.AddDays(-1);
            string date_ddmmyy = string.Format("{0}{1:00}{2}", dDate.Day, dDate.Month, dDate.Year - 2000);
            string s_yyyy_mm_dd = string.Format("{0}-{1:00}-{2:00}", dDate.Year, dDate.Month, dDate.Day);
            // thực thi đọc file du lieu goc Date
            //DirectoryInfo extract_path = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TempFile"));
            url_dlg_extract =  common_function.create_folder_file_name(dDate.Year.ToString(), url_dlg_extract);
            url_dlg_zip = common_function.create_folder_file_name(dDate.Year.ToString(), url_dlg_zip);
            DirectoryInfo extract_path = new DirectoryInfo(url_dlg_extract);
            string file_name_fox = string.Format("{0}{1}", date_ddmmyy, table_fox);
            string file_full_name = common_function.get_file_by_ftp(host_ftp, url_ftp, user_ftp, pass_ftp, extract_path.FullName, file_name_fox, folder_path, url_dlg_zip, url_dlg_extract);
            log.Error(string.Format("qua buoc doc file zip {0}", file_full_name));
            bool readdata = false;
            bool file_not_found = false;
            if (file_full_name == "")
            {
                /// không tồn tại file
                log.Error(string.Format("không tồn tại file zip {0}", file_full_name));
                file_not_found = true;
                status_result = "faile";
            }
            else
            {
                if (get_date_into_sql == "True")
                {
                    log.Error(string.Format("tim duoc file va tao file {0}", file_full_name));
                    dt = ParseDBF.ReadDBF(file_full_name);
                    readdata = true;
                    log.Error(string.Format("Da doc file, bat dau dau vao sql"));
                    status_result = sync_database.sync_database_dltho.ExecuteInsertInto_DLTHO(dt, server, port, database_name, table_postgree, file_name_fox, table_fox, s_yyyy_mm_dd, table_current, 0);
                    //File.Delete(path_file_name);
                }
                if (only_data_lastest == "True")
                {
                    log.Error(string.Format("tim duoc file va tao file {0}", file_full_name));
                    string sql = string.Format("select id from {0} where datadate > '{1}' limit 1", table_current, s_yyyy_mm_dd);
                    log.Error(string.Format("tim duoc file va tao sql: {0}", sql));
                    DataTable data = common_sql.GetData(sql, server, port, database_name);
                    log.Error(string.Format("tim duoc file va tao file 100"));
                    if (data.Rows.Count == 0 || get_data_cur_any_date == "True")
                    {
                        if (readdata == false)
                        {
                            dt = ParseDBF.ReadDBF(file_full_name);
                        }
                        log.Error(string.Format("tim duoc file va tao file 200"));
                        status_result = sync_database.sync_database_dltho.ExecuteInsertInto_DLTHOCurrent(dt, server, port, database_name, table_postgree,
                            file_name_fox, table_fox, s_yyyy_mm_dd, table_current, get_data_cur_any_date, num_date_cur);

                    }
                }
            }
            string id_get_status_header_cur = "0";
            DateTime cur_time = DateTime.Now;
            string yyyy_mm_dd_hh_mm_ss_cur = string.Format("{0}-{1:00}-{2:00} {3:0}:{4:0}:{5:0}", cur_time.Year, cur_time.Month, cur_time.Day, cur_time.Hour, cur_time.Minute, cur_time.Second);
            if ("success" == status_result || file_not_found == true)
            {
                sql_execute = "select a.id, b.id as id_get_status_header_cur ";
				sql_execute += "from dv_dlg_get_status_detail a left join dv_dlg_get_status b on a.dlg_get_status_id = b.id ";
				sql_execute += string.Format("where sync_to_sql_header_id = {0} ",sync_to_sql_header_id);
				sql_execute += string.Format("and b.datadate = '{0}'", datadate);
                DataTable data_get = common_sql.GetData(sql_execute, server, port, database_name);
                id_get_status_cur = "0";
                if (data_get.Rows.Count > 0)
                {
                    id_get_status_cur = data_get.Rows[0]["id"].ToString().Trim();
                    id_get_status_header_cur = data_get.Rows[0]["id_get_status_header_cur"].ToString().Trim();
                    if (file_not_found)
                    {
                        sql_execute = string.Format("update dv_dlg_get_status_detail set state = 'draft', int_dlg = 0 where id = {0}", id_get_status_cur);
                    }
                    else
                    {
                        sql_execute = string.Format("update dv_dlg_get_status_detail set state = 'done', int_dlg = 1 where id = {0}", id_get_status_cur);
                    }
                    int result_ex = common_sql.ExecuteNoneQueryPostgree(sql_execute, server, port, database_name);
                }
                else
                {
                    id_get_status_header_cur = "0";
                    sql_execute = string.Format("select * from dv_dlg_get_status where datadate = '{0}'", datadate);
                    data_get = common_sql.GetData(sql_execute, server, port, database_name);
                    if (data_get.Rows.Count > 0)
                    {
                        id_get_status_header_cur = data_get.Rows[0]["id"].ToString().Trim();
                    }
                    else
                    {
                        sql_execute = string.Format("insert into dv_dlg_get_status (datadate, date_dlg, int_dlg, date_ftp, int_ftp, state, create_date, create_uid) ");
                        sql_execute += string.Format(" values ('{0}', '{1}', {2}, '{3}', {4}, '{5}', '{1}', 1)", datadate, yyyy_mm_dd_hh_mm_ss_cur, 0, yyyy_mm_dd_hh_mm_ss_cur, 0, "draft");
                        id_get_status_header_cur = common_sql.ExecuteExecuteScalarPostgree(sql_execute, server, port, database_name).ToString();
                    }
                    if (file_not_found)
                    {
                        sql_execute = string.Format("insert into dv_dlg_get_status_detail(int_dlg, state, dlg_get_status_id, sync_to_sql_header_id, create_date, create_uid) ");
                        sql_execute += string.Format("values ({0}, '{1}', {2}, {3}, '{4}', 1)",
                            0, "draft", id_get_status_header_cur, sync_to_sql_header_id, yyyy_mm_dd_hh_mm_ss_cur);
                    }
                    else
                    {
                        sql_execute = string.Format("insert into dv_dlg_get_status_detail(int_dlg, state, dlg_get_status_id, sync_to_sql_header_id, create_date, create_uid) ");
                        sql_execute += string.Format("values ({0}, '{1}', {2}, {3}, '{4}', 1)",
                            1, "done", id_get_status_header_cur, sync_to_sql_header_id, yyyy_mm_dd_hh_mm_ss_cur);
                    }
                    id_get_status_cur = common_sql.ExecuteExecuteScalarPostgree(sql_execute, server, port, database_name).ToString();
                }
                sql_execute = "select count(id) as total_table from dv_sync_to_sql_header where is_table_dlg = true and state = 'done'";
                Execute_SQL ObjExecute = new Execute_SQL();
                DataTable dt_total_table = new DataTable();
                dt_total_table = ObjExecute.GetData(sql_execute, server, port, database_name);
                int total_table = 0;
                if (dt_total_table.Rows.Count > 0)
                {
                    total_table = Convert.ToInt32(dt_total_table.Rows[0]["total_table"].ToString());
                }
                sql_execute = "select count(a.id) as total_table_done ";
                sql_execute += " from dv_dlg_get_status_detail a left join dv_sync_to_sql_header b on a.sync_to_sql_header_id = b.id ";
                sql_execute += " where b.is_table_dlg = true and b.state = 'done' and a.state = 'done'";
                sql_execute += " and a.dlg_get_status_id = " + id_get_status_header_cur;
                DataTable dt_total_done = new DataTable();
                dt_total_done = ObjExecute.GetData(sql_execute, server, port, database_name);
                int total_table_done = 0;
                if (dt_total_done.Rows.Count > 0)
                {
                    total_table_done = Convert.ToInt32(dt_total_done.Rows[0]["total_table_done"].ToString());
                }
                if (total_table_done == total_table)
                {
                    sql_execute = string.Format("update dv_dlg_get_status set int_dlg = '1', date_dlg = '{0}' where id = {1}", yyyy_mm_dd_hh_mm_ss_cur, id_get_status_header_cur);
                    common_sql.ExecuteExecuteScalarPostgree(sql_execute, server, port, database_name);
                }

            }
            // Trả về file_name 
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = status_result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string SearchPriceFTPSales(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            try
            {
                dynamic objRequest = common_function.read_request_web_service(dataStream);
                string cs_sibor = objRequest.cs_sibor;
                string cs_ftp_current = objRequest.cs_ftp_current;
                string current_id = objRequest.current_id;
                string server = objRequest.host_name;
                int port = objRequest.port;
                string database_name = objRequest.database_name;
                string datadate = objRequest.datadate; //"pass_ftp";
                string before_date = objRequest.before_date;
                string[] a_date = datadate.Split('-');
                string[] a_before_date = before_date.Split('-');
                DataTable dt = new DataTable();
                // Thực thi câu SQL để lấy dữ liệu

                DateTime dDate = new DateTime(Convert.ToInt32(a_date[0]), Convert.ToInt32(a_date[1]), Convert.ToInt32(a_date[2]));
                DateTime dDateBefore = new DateTime(Convert.ToInt32(a_before_date[0]), Convert.ToInt32(a_before_date[1]), Convert.ToInt32(a_before_date[2]));
                DateTime current_date = DateTime.Now.Date;
                string s_yyyy_mm_dd = string.Format("{0}-{1:00}-{2:00}", dDate.Year, dDate.Month, dDate.Day);
                string date_ddmmyy = string.Format("{0}{1:00}{2:00}", dDate.Year, dDate.Month, dDate.Day);
                string s_before_date_yyyy_mm_dd = string.Format("{0}-{1:00}-{2:00}", dDateBefore.Year, dDateBefore.Month, dDateBefore.Day);
                DataTable data = new DataTable();
                bool found_data = false;
                string sql = "";
                //if (dDate == current_date)
                //{
                //    sql = string.Format("select  code, stt, replace(convert(varchar, ngay, 111), '/','-') as data_date, khoanmuc as name, nhom as type " +
                //    " , BVNDDC as tt_cn_vnd, BVND as tt_tc_vnd, BVNDDCTC as tt_dc_vnd " +
                //    " , BUSDDC as tt_cn_usd, BUSD as tt_tc_usd, BUSDDCTC as tt_dc_usd " +
                //    ", BEURDC as tt_cn_eur, BEUR as tt_tc_eur, BEURDCTC as tt_dc_eur " +
                //    " from SIBOR where BVNDDC is not null and ngay = '{0}' order by stt", s_yyyy_mm_dd);
                //    log.Error(string.Format("bat dau chay sql: {0}, connect string: {1}", sql, cs_ftp_current));
                //    data = common_sql.MSSQL_GetDataTable(sql, cs_ftp_current);
                //    log.Error(string.Format("ket thuc chay sql"));
                //    if (data.Rows.Count > 0)
                //    {
                //        found_data = true;
                //    }
                //}
                if (!found_data)
                {
                    sql = string.Format("select  code, stt, replace(convert(varchar, ngay, 111), '/','-') as data_date, khoanmuc as name, nhom as type " +
                    " , BVNDDC as tt_cn_vnd, BVND as tt_tc_vnd, BVNDDCTC as tt_dc_vnd " +
                    " , BUSDDC as tt_cn_usd, BUSD as tt_tc_usd, BUSDDCTC as tt_dc_usd " +
                    " , BEURDC as tt_cn_eur, BEUR as tt_tc_eur, BEURDCTC as tt_dc_eur " +
                    " from SIBOR_DLT where ngay = '{0}'", s_yyyy_mm_dd);
                    //log.Error(string.Format("bat dau chay sql: {0}, connect string: {1}", sql, cs_sibor));
                    data = common_sql.MSSQL_GetDataTable(sql, cs_sibor);
                    //log.Error(string.Format("ket thuc chay sql"));
                }
                if (data.Rows.Count == 0)
                {
                    /// luc nay se lay du lieu tren 
                }
                /// thực hiện update dữ liệu sang postgree
                /// 
                sql = string.Format("update dv_ftp_sales_detail_input set ftp_sales_header_id = null where ftp_sales_header_id = {0}", current_id);
                common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
                foreach (DataRow dataRow in data.Rows)
                {
                    string data_date = common_function.convert_date_time_to_yyyy_mm_dd(dataRow["data_date"].ToString().Trim());
                    string name = dataRow["name"].ToString().Trim();
                    string type = dataRow["type"].ToString().Trim();
                    string tt_cn_vnd = common_function.read_number_form_db(dataRow["tt_cn_vnd"].ToString().Trim());
                    string tt_tc_vnd = common_function.read_number_form_db(dataRow["tt_tc_vnd"].ToString().Trim());
                    string tt_dc_vnd = common_function.read_number_form_db(dataRow["tt_dc_vnd"].ToString().Trim());
                    string tt_cn_usd = common_function.read_number_form_db(dataRow["tt_cn_usd"].ToString().Trim());
                    string tt_tc_usd = common_function.read_number_form_db(dataRow["tt_tc_usd"].ToString().Trim());
                    string tt_dc_usd = common_function.read_number_form_db(dataRow["tt_dc_usd"].ToString().Trim());
                    string tt_cn_eur = common_function.read_number_form_db(dataRow["tt_cn_eur"].ToString().Trim());
                    string tt_tc_eur = common_function.read_number_form_db(dataRow["tt_tc_eur"].ToString().Trim());
                    string tt_dc_eur = common_function.read_number_form_db(dataRow["tt_dc_eur"].ToString().Trim());
                    string code = dataRow["code"].ToString().Trim();
                    string stt = dataRow["stt"].ToString().Trim();
                    sql = string.Format("select id from dv_ftp_period where code = '{0}'", code);
                    DataTable data_period = common_sql.GetData(sql, server, port, database_name);
                    string ftp_period_id = "0";
                    if (data_period.Rows.Count > 0)
                    {
                        ftp_period_id = data_period.Rows[0]["id"].ToString().Trim();
                    }
                    else
                    {
                        continue;
                    }
                    sql = string.Format("select id from dv_ftp_sales_detail where code = '{0}' and data_date = '{1}' ", code, s_yyyy_mm_dd);
                    DataTable data_detail = common_sql.GetData(sql, server, port, database_name);
                    string ftp_sales_detail_id = "0";
                    if (data_detail.Rows.Count > 0)
                    {
                        ftp_sales_detail_id = data_detail.Rows[0]["id"].ToString().Trim();
                        sql = string.Format("update dv_ftp_sales_detail set code = '{0}', name= '{1}'" +
                            ", tt_cn_vnd = {2}, tt_tc_vnd = {3}, tt_dc_vnd = {4}" +
                            ", tt_cn_usd = {5}, tt_tc_usd = {6}, tt_dc_usd = {7}" +
                            ", tt_cn_eur = {8}, tt_tc_eur = {9}, tt_dc_eur = {10}" +
                            ", ftp_sales_header_id = {11}, ftp_period_id = {12} where id = {13}"
                        , code, name, tt_cn_vnd, tt_tc_vnd, tt_dc_vnd
                        , tt_cn_usd, tt_tc_usd, tt_dc_usd
                        , tt_cn_eur, tt_tc_eur, tt_dc_eur
                        , current_id, ftp_period_id, ftp_sales_detail_id);
                        common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
                    }
                    else
                    {
                        string sql_before_date = string.Format("select ut_tc_vnd, ut_tc_usd from dv_ftp_sales_detail where code = '{0}' and data_date = '{1}' ", code, s_before_date_yyyy_mm_dd);
                        data_detail = common_sql.GetData(sql_before_date, server, port, database_name);
                        string ut_tc_vnd = "0";
                        string ut_tc_usd = "0";
                        if (data_detail.Rows.Count > 0)
                        {
                            ut_tc_vnd = data_detail.Rows[0]["ut_tc_vnd"].ToString().Trim();
                            ut_tc_usd = data_detail.Rows[0]["ut_tc_usd"].ToString().Trim();
                        }
                        sql = string.Format("insert into dv_ftp_sales_detail (code, name" +
                        ", tt_cn_vnd, tt_tc_vnd, tt_dc_vnd" +
                        ", tt_cn_usd, tt_tc_usd, tt_dc_usd" +
                        ", tt_cn_eur, tt_tc_eur, tt_dc_eur" +
                        ", ftp_sales_header_id, ftp_period_id, data_date" +
                        ") values ('{0}', '{1}', {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, '{13}', {14}, {15})",
                        code, name, tt_cn_vnd, tt_tc_vnd, tt_dc_vnd
                        , tt_cn_usd, tt_tc_usd, tt_dc_usd
                        , tt_cn_eur, tt_tc_eur, tt_dc_eur
                        , current_id, ftp_period_id, s_yyyy_mm_dd, ut_tc_vnd, ut_tc_usd);
                        //log.Error(string.Format("bat dau chay sql: {0}", sql));
                        common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
                        //log.Error(string.Format("ket thuc chay sql"));
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE";
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE";
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string ImportBaoCao02(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string result = "";
            try
            {
                import.import_bao_cao_excel_flie objimport = new import.import_bao_cao_excel_flie();
                result = objimport.import_file_excel_into_system(dataStream);
            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE";
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string ImportFileSystemByExcel(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string result = "";
            try
            {
                import.import_bao_cao_excel_flie objimport = new import.import_bao_cao_excel_flie();
                result = objimport.ImportFileExeSystemByExcel(dataStream);
            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE";
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string ImportExportFileGenerateCode(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string result = "";
            try
            {
                import.import_bao_cao_excel_flie objimport = new import.import_bao_cao_excel_flie();
                result = objimport.ImportExportFileGenerateCode(dataStream);
            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE" + "~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string MergeExcelFile(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string result = "";
            try
            {
                import.import_bao_cao_excel_flie objimport = new import.import_bao_cao_excel_flie();
                result = objimport.MergeExcelFile(dataStream);
            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE" + "~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE" + "~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string MergeSheetExcelFile(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string result = "";
            try
            {
                import.import_bao_cao_excel_flie objimport = new import.import_bao_cao_excel_flie();
                result = objimport.MergeSheetExcelFile(dataStream);
            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE" + "~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE" + "~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string ConvertExcelToXLSX(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string result = "";
            try
            {
                import.import_bao_cao_excel_flie objimport = new import.import_bao_cao_excel_flie();
                result = objimport.ConvertExcelToXLSX(dataStream);
            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE";
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE" + "~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string ExportFileExcelBaoCao(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string result = "";
            try
            {
                dynamic objRequest = common_function.read_request_web_service(dataStream);
                string bao_cao_type = objRequest.bao_cao_type;
                string sql_execute = objRequest.sql_execute;
                string server = objRequest.host_name;
                int port = objRequest.port;
                string database_name = objRequest.database_name;
                string sql_type = "pos";
                string sql_type_test = objRequest.sql_type;
                if (!String.IsNullOrEmpty(sql_type_test))
                {
                    sql_type = sql_type_test.ToString();
                }

                DataTable dt = new DataTable();
                // Thực thi câu SQL để lấy dữ liệu
                Execute_SQL ObjExecute = new Execute_SQL();
                if (sql_type == "pos")
                {
                    dt = ObjExecute.GetData(sql_execute, server, port, database_name);
                }
                else
                {
                    //// trường hợp kết nối bằng SQL
                    string conection_string = System.Configuration.ConfigurationManager.AppSettings["MainConnetionString"];
                    conection_string = System.Configuration.ConfigurationManager.ConnectionStrings["MainConnetionString"].ConnectionString;
                    dt = common_sql.MSSQL_GetDataTable(sql_execute, conection_string);
                }
                

                if (bao_cao_type == "bo_sung_chung_tu_tong_hop")
                {
                    export.export_file_bao_cao_chung_tu objexport = new export.export_file_bao_cao_chung_tu();
                    result = objexport.create_file_excel(dt);
                }
                else if (bao_cao_type == "bo_sung_chung_tu_data")
                {
                    export.export_file_bao_cao_chung_tu objexport = new export.export_file_bao_cao_chung_tu();
                    result = objexport.create_file_exce_raw_data(dt);
                }
                else if (bao_cao_type == "thau_chi_thu_no")
                {
                    export.export_file_bao_cao_chung_tu objexport = new export.export_file_bao_cao_chung_tu();
                    result = objexport.export_file_thau_chi_thu_no(dt);
                }
                else if (bao_cao_type == "raw_data")
                {
                    export.export_file_bao_cao_chung_tu objexport = new export.export_file_bao_cao_chung_tu();
                    result = objexport.export_file_raw_data(dt);

                }
            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE" + "~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE" + "~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string ExportFileExcelBaseTemplate(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string result = "";
            try
            {
                Dictionary<string, string> dictRequest = common_function.read_request_web_service_dict(dataStream);
                string bao_cao_type = dictRequest["bao_cao_type"];
                string sql_header = dictRequest["sql_header"];
                string sql_detail_1 = "";
                string datadate = dictRequest["datadate"];
                if (dictRequest.ContainsKey("sql_detail_1"))
                {
                    sql_detail_1 = dictRequest["sql_detail_1"];
                }
                string sql_detail_2 = "";
                if (dictRequest.ContainsKey("sql_detail_2"))
                {
                    sql_detail_2 = dictRequest["sql_detail_2"];
                }
                string sql_detail_3 = "";
                if (dictRequest.ContainsKey("sql_detail_3"))
                {
                    sql_detail_3 = dictRequest["sql_detail_3"];
                }
                string server = dictRequest["host_name"];
                int port = Convert.ToInt32(dictRequest["port"]);
                string database_name = dictRequest["database_name"];
                DataTable dt_header = new DataTable();
                DataTable dt_detail = new DataTable();
                DataTable dt_detail_2 = new DataTable();
                // Thực thi câu SQL để lấy dữ liệu
                Execute_SQL ObjExecute = new Execute_SQL();
                if (sql_header != "")
                {
                    dt_header = ObjExecute.GetData(sql_header, server, port, database_name);
                }
                if (bao_cao_type == "bao_cao_dang_ky_dmuc_kthuat")
                {
                    if (sql_detail_1 != "")
                    {
                        dt_detail = ObjExecute.GetData(sql_detail_1, server, port, database_name);
                    }
                    if (sql_detail_2 != "")
                    {
                        dt_detail_2 = ObjExecute.GetData(sql_detail_2, server, port, database_name);
                    }
                    export.export_file_bao_cao_chung_tu objexport = new export.export_file_bao_cao_chung_tu();
                    result = objexport.export_file_dang_ky_danh_muc_ky_thuat(dictRequest, dt_header, dt_detail, dt_detail_2, datadate);
                }
                //if (bao_cao_type == "customs_full_invoice_and_pl")
                //{
                //    DataTable data_detail_inv = new DataTable();
                //    string sql_header_po = "";
                //    if (dictRequest.ContainsKey("sql_header_po"))
                //    {
                //        sql_header_po = dictRequest["sql_header_po"];
                //    }
                //    if (sql_detail_1 != "")
                //    {
                //        data_detail_inv = ObjExecute.GetData(sql_detail_1, server, port, database_name);
                //    }

                //    export.export_file_bao_cao_chung_tu objexport = new export.export_file_bao_cao_chung_tu();
                //    result = objexport.export_file_customs_full_invoice_and_pl(server, port, database_name, dictRequest, dt_header, data_detail_inv, sql_header_po, sql_detail_2, sql_detail_3, datadate);
                //}
                else if (bao_cao_type == "raw_data")
                {
                    export.export_file_bao_cao_chung_tu objexport = new export.export_file_bao_cao_chung_tu();
                    result = objexport.export_file_raw_data(dt_detail);
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE" + "~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE" + "~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }
        public string SentEmailTemplate(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string result = "";
            try
            {
                dynamic objRequest = common_function.read_request_web_service(dataStream);
                string sql_email = objRequest.sql_email;
                string email_send_to = objRequest.email_send_to;
                string email_cc = objRequest.email_cc;
                string server = objRequest.host_name;
                string user_send_email = objRequest.user_send_email;
                string pass_send_email = objRequest.pass_send_email;
                string para01 = objRequest.para01;
                string para02 = objRequest.para02;
                string para03 = objRequest.para03;
                string para04 = objRequest.para04;
                string para05 = objRequest.para05;
                int port = objRequest.port;
                string database_name = objRequest.database_name;
                DataTable dt_table_chinh_sua = new DataTable();
                DataTable dt_table_bo_sung = new DataTable();
                DataTable dt_email = new DataTable();
                DataTable dt_email_detail = new DataTable();
                // Thực thi câu SQL để lấy dữ liệu
                Execute_SQL ObjExecute = new Execute_SQL();
                dt_email = ObjExecute.GetData(sql_email, server, port, database_name);
                bool bresult = true;
                if (dt_email.Rows.Count >0)
                {

                    if (email_cc == "None")
                    {
                        email_cc = "";
                    }
                    string content = dt_email.Rows[0]["content"].ToString();
                    string subject = dt_email.Rows[0]["subject"].ToString();
                    string attached_file = dt_email.Rows[0]["attached_file"].ToString();
                    auto_run_system.send_email_system ObjGenerate = new auto_run_system.send_email_system();
                    string html = ObjGenerate.create_header_change_warning_ftp(content);
                    html = html.Replace("para01", para01);
                    html = html.Replace("para02", para02);
                    html = html.Replace("para03", para03);
                    html = html.Replace("para04", para04);
                    html = html.Replace("para05", para05);
                    /// thay thế chuỗi tiêu đề
                    subject = subject.Replace("para01", para01);
                    subject = subject.Replace("para02", para02);
                    subject = subject.Replace("para03", para03);
                    subject = subject.Replace("para04", para04);
                    subject = subject.Replace("para05", para05);

                    string sql_detail = string.Format("select name, table_name, table_header, table_field, sql_exe from dv_system_email_config_detail where system_email_config_id = {0}", dt_email.Rows[0]["id"].ToString());
                    dt_email_detail = ObjExecute.GetData(sql_detail, server, port, database_name);
                    for (int i = 0; i <= dt_email_detail.Rows.Count - 1; i++)
                    {
                        string name = dt_email_detail.Rows[i]["name"].ToString();
                        string table_header = dt_email_detail.Rows[i]["table_header"].ToString();
                        string table_field = dt_email_detail.Rows[i]["table_field"].ToString();
                        DataTable dt_fill = new DataTable();
                        string sql_exe = dt_email_detail.Rows[i]["sql_exe"].ToString();
                        sql_exe = sql_exe.Replace("para01", para01);
                        sql_exe = sql_exe.Replace("para02", para02);
                        sql_exe = sql_exe.Replace("para03", para03);
                        sql_exe = sql_exe.Replace("para04", para04);
                        sql_exe = sql_exe.Replace("para05", para05);
                        dt_fill = ObjExecute.GetData(sql_exe, server, port, database_name);
                        string html_detail = ObjGenerate.create_table_html(dt_fill, table_header, table_field, i);
                        html = html.Replace(name, html_detail);
                    }

                    bresult = ObjGenerate.SendEmail(email_send_to, email_cc, subject, html, user_send_email, pass_send_email, attached_file);
                }
                // Trả về file_name 
                objResponse.Content = bresult.ToString() + "~Success";
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);

            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE" + "~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE" + "~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }
        public string ImportXuLyLuong(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string result = "";
            try
            {
                import.import_bao_cao_excel_flie objimport = new import.import_bao_cao_excel_flie();
                result = objimport.import_file_excel_into_xuly_luong(dataStream);
            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE";
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string create_file_docx_ccstk(Stream dataStream)
        {
            log.Info("buoc 0.1");
            dynamic objRequest = common_function.read_request_web_service(dataStream);
            string sql_data_header = objRequest.sql_data_header;
            string sql_detail_tscc = objRequest.sql_detail_tscc;
            string server = objRequest.host_name;
            int port = objRequest.port;
            string database_name = objRequest.database_name;
            string mau_bien_ban = objRequest.mau_bien_ban;
            DataTable dt = new DataTable();
            DataTable dt_detail_tscc = new DataTable();
            // Thực thi câu SQL để lấy dữ liệu
            log.Info("buoc 0.10");
            Execute_SQL ObjExecute = new Execute_SQL();

            string file_generate = "";
            try
            {
                dt = ObjExecute.GetData(sql_data_header, server, port, database_name);
                log.Info("buoc 0.20");
                dt_detail_tscc = ObjExecute.GetData(sql_detail_tscc, server, port, database_name);
                log.Info("buoc 0.30");
                // Thực thi tạo file excel
                bien_ban_docx.cam_co_so_tiet_kiem ObjGenerate = new bien_ban_docx.cam_co_so_tiet_kiem();
                log.Info("buoc 0.40");

                file_generate = ObjGenerate.CreateBienBanCCSTK(dt, dt_detail_tscc, mau_bien_ban);
                /// điền thông tin vào bảng danh sách tài sản cầm cố
                if (mau_bien_ban == "001_mau_ccstk_hdtd_ccts_bm01a.docx")
                {
                    file_generate = ObjGenerate.replace_table_tai_san_cam_co(dt, dt_detail_tscc, file_generate, mau_bien_ban, 3);
                }
                else if (mau_bien_ban == "001_mau_ccstk_hdtd_ccts_bm01b.docx")
                {
                    file_generate = ObjGenerate.replace_table_tai_san_cam_co(dt, dt_detail_tscc, file_generate, mau_bien_ban, 2);
                }
                else if (mau_bien_ban == "005_phieu_nhap_kho_tscc_tien_gui_bm07.docx")
                {
                    file_generate = ObjGenerate.replace_table_nhap_kho_tai_san_cam_co(dt, dt_detail_tscc, file_generate, mau_bien_ban, 1);
                }

            }
            catch (Exception ex)
            {
                file_generate = "";
                log.Info("buoc 100 ex: " + ex.ToString());
            }
            // Trả về file_name 
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = file_generate;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string create_file_docx_all_template(Stream dataStream)
        {
            log.Info("buoc 0.1");
            string export_type = "docx";
            bool error = false;
            string file_generate = "";
            string filename_export_multi_page = "";
            string file_generate_tempplate = "";
            bool table_dynamic = true;
            bool is_multi_page = false;
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            //file_generate = dictRequest["mau_bien_ban"];
            //objResponse.Content = "FALSE~" + file_generate;
            //return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            try
            {
                log.Info("buoc 0.02");
                //dynamic objRequest = common_function.read_request_web_service(dataStream);
                Dictionary<string, string> dictRequest = common_function.read_request_web_service_dict(dataStream);
                log.Info("buoc 0.03");

                string sql_data_header = "";
                string server = dictRequest["host_name"];
                int port = Convert.ToInt32(dictRequest["port"]);
                string database_name = dictRequest["database_name"];
                string mau_bien_ban = dictRequest["mau_bien_ban"];
                string para01 = dictRequest["para01"];
                string para02 = dictRequest["para02"];
                string para03 = dictRequest["para03"];
                string para04 = dictRequest["para04"];
                string para05 = dictRequest["para05"];
                DataTable dt = new DataTable();
                DataTable dt_field = new DataTable();
                if (dictRequest.ContainsKey("table_dynamic"))
                {
                    string loai_table = dictRequest["table_dynamic"];
                    table_dynamic = Convert.ToBoolean(loai_table);
                }
                if (dictRequest.ContainsKey("export_type"))
                {
                    export_type = dictRequest["export_type"];
                }

                // Thực thi câu SQL để lấy dữ liệu
                log.Info("buoc 0.10");
                Execute_SQL ObjExecute = new Execute_SQL();
                string sql_header = string.Format("select a.sql_header, a.id, a.is_multi_page, a.file_name_export " +
                    "from dv_export_doc_config_header a " +
                    "where a.table_name = '{0}'", mau_bien_ban);
                DataTable dt_header = ObjExecute.GetData(sql_header, server, port, database_name);
                log.Info(string.Format("buoc 0.11: {0}", sql_header));
                if (dt_header.Rows.Count > 0)
                {
                    log.Info("buoc 0.12");
                    sql_data_header = dt_header.Rows[0]["sql_header"].ToString();
                    log.Info("buoc 0.13");
                    sql_data_header = sql_data_header.Replace("para01", para01);
                    sql_data_header = sql_data_header.Replace("para02", para02);
                    sql_data_header = sql_data_header.Replace("para03", para03);
                    sql_data_header = sql_data_header.Replace("para04", para04);
                    sql_data_header = sql_data_header.Replace("para05", para05);
                    file_generate_tempplate = dt_header.Rows[0]["file_name_export"].ToString();
                    file_generate_tempplate = file_generate_tempplate.Replace("para01", para01);
                    file_generate_tempplate = file_generate_tempplate.Replace("para02", para02);
                    file_generate_tempplate = file_generate_tempplate.Replace("para03", para03);
                    file_generate_tempplate = file_generate_tempplate.Replace("para04", para04);
                    file_generate_tempplate = file_generate_tempplate.Replace("para05", para05);
                }
                else
                {
                    log.Info(string.Format("Khong ton tai ten bao cao trong he thong. Xin vui long kiem tra lai"));
                    objResponse = new System.Dynamic.ExpandoObject();
                    objResponse.Content = file_generate;
                    return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
                }
                log.Info(string.Format("buoc 0.14: {0}", sql_data_header));
                dt = ObjExecute.GetData(sql_data_header, server, port, database_name);
                log.Info("buoc 0.20");
                string sql_field = string.Format("select a.name as replace, a.name_value as value, c.name as type, b.id as export_doc_config_header_id " +
                    ",a.convert_dd_so " +
                    "from dv_export_doc_config_detail a " +
                    "left join dv_export_doc_config_header b on a.export_doc_config_header_id = b.id " +
                    "left join dv_col_type_sql c on a.col_type_sql_id = c.id " +
                    "where b.table_name = '{0}'", mau_bien_ban);
                dt_field = ObjExecute.GetData(sql_field, server, port, database_name);
                log.Info("buoc 0.30");
                // Thực thi tạo file word
                bien_ban_docx.cam_co_so_tiet_kiem ObjGenerate = new bien_ban_docx.cam_co_so_tiet_kiem();
                if (dt_header.Rows.Count > 0)
                {
                    if (dt_header.Rows[0]["is_multi_page"] != System.DBNull.Value)
                        is_multi_page = Convert.ToBoolean(dt_header.Rows[0]["is_multi_page"]);
                    filename_export_multi_page = ObjGenerate.CreateFileNameReport(mau_bien_ban);
                }
                using (DevExpress.Pdf.PdfDocumentProcessor pdfBPT = new DevExpress.Pdf.PdfDocumentProcessor())
                {
                    if (is_multi_page)
                    {
                        pdfBPT.CreateEmptyDocument(filename_export_multi_page);
                    }
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        log.Info("buoc 0.40");
                        DataRow row_header = dt.Rows[i];
                        file_generate = ObjGenerate.CreateBienBanTempalte(row_header, mau_bien_ban, dt_field, file_generate_tempplate);
                        if (dt_field.Rows.Count > 0)
                        {
                            string export_doc_config_header_id = dt_field.Rows[0]["export_doc_config_header_id"].ToString();
                            string sql_table = "select id as export_doc_config_table_id, name, table_index, num_col, sql_exe, num_row, font_size, dong_bd_co_dlieu, so_dong_cho_1_nhom " +
                                " from dv_export_doc_config_table " +
                                " where export_doc_config_header_id  = " + export_doc_config_header_id +
                                " order by table_index";
                            DataTable dt_table = new DataTable();
                            dt_table = ObjExecute.GetData(sql_table, server, port, database_name);
                            int table_deleted_count = 0;
                            for (int row_table = 0; row_table < dt_table.Rows.Count; row_table++)
                            {
                                DataRow row_field = dt_table.Rows[row_table];
                                string export_doc_config_table_id = row_field["export_doc_config_table_id"].ToString();
                                int table_index = Convert.ToInt32(row_field["table_index"].ToString());
                                int num_col = Convert.ToInt32(row_field["num_col"].ToString());
                                int num_row = Convert.ToInt32(row_field["num_row"].ToString());
                                int font_size = Convert.ToInt32(row_field["font_size"].ToString());
                                int dong_bd_co_dlieu = Convert.ToInt32(row_field["dong_bd_co_dlieu"].ToString());
                                int so_dong_cho_1_nhom = Convert.ToInt32(row_field["so_dong_cho_1_nhom"].ToString());
                                string sql_exe = row_field["sql_exe"].ToString();
                                sql_exe = sql_exe.Replace("para01", para01);
                                sql_exe = sql_exe.Replace("para02", para02);
                                sql_exe = sql_exe.Replace("para03", para03);
                                sql_exe = sql_exe.Replace("para04", para04);
                                sql_exe = sql_exe.Replace("para05", para05);
                                /// Thay thế điều kiện header từ câu SQL để lấy dữ liệu vấn tin cho các bảng con liên quan từng báo cáof
                                /// mặt định là para_header_id
                                if (dt.Columns.Contains("para_header_id"))
                                {
                                    string para_header_id = dt.Rows[i]["para_header_id"].ToString();
                                    sql_exe = sql_exe.Replace("para_header_id", para_header_id);
                                }
                                DataTable dt_chitiet = new DataTable();
                                dt_chitiet = ObjExecute.GetData(sql_exe, server, port, database_name);
                                string sql_column = "select a.stt, a.col_width, a.header_text, a.col_type_sql_id, a.field_text, b.name as col_type, a.canh_le " +
                                    ", a.convert_dd_so, a.is_border" +
                                    " from dv_export_doc_config_table_define a " +
                                    " left join dv_col_type_sql b on a.col_type_sql_id = b.id " +
                                    " where a.export_doc_config_table_id = " + export_doc_config_table_id +
                                    " order by a.stt";
                                DataTable dt_column = new DataTable();
                                dt_column = ObjExecute.GetData(sql_column, server, port, database_name);
                                DataTable dt_total = new DataTable();
                                string sql_total = "select a.from_cell, a.to_cell, a.field_replace, a.value_type, a.convert_dd_so, a.sql_base " +
                                    "from dv_export_doc_config_table_total a " +
                                    "where a.export_doc_config_table_id = " + export_doc_config_table_id +
                                    " order by a.from_cell";
                                dt_total = ObjExecute.GetData(sql_total, server, port, database_name);
                                if (table_dynamic)
                                {
                                    file_generate = ObjGenerate.replace_table_all_case_base_define(row_header, dt_field, dt_chitiet, dt_column, dt_total, file_generate, "", table_index, num_col, dong_bd_co_dlieu,
                                        para01, para02, para03, para04, para05, server, port, database_name);
                                }
                                else
                                {
                                    file_generate = ObjGenerate.replace_table_all_case_base_define_not_dynamic(row_header, dt_field, dt_chitiet, dt_column, dt_total, file_generate, "", table_index, num_col, num_row,
                                        font_size, ref table_deleted_count, dong_bd_co_dlieu, so_dong_cho_1_nhom,
                                        para01, para02, para03, para04, para05, server, port, database_name);
                                }
                            }
                        }
                        if (is_multi_page == true)
                        {
                            //RichEditDocumentServer richServer = new RichEditDocumentServer();
                            //richServer.LoadDocument(file_generate);
                            //string fTemp = Path.ChangeExtension(file_generate, ".pdf");
                            //fTemp = fTemp.Replace("WordFile", "PdfFile");
                            //FileStream fOut = File.Open(fTemp, FileMode.Create);
                            //richServer.ExportToPdf(fOut);
                            //fOut.Close();
                            pdfBPT.AppendDocument(file_generate);
                        }

                    }
                }


            }
            catch (Exception ex)
            {
                error = true;
                file_generate = ex.ToString();
                log.Info("buoc 100 ex: " + ex.ToString());
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            if (!error)
            {
                if (export_type == "pdf" && is_multi_page == false)
                {
                    string fPdf = Path.ChangeExtension(file_generate, ".pdf");
                    fPdf = fPdf.Replace("WordFile", "PdfFile");
                    using (RichEditDocumentServer richServer = new RichEditDocumentServer())
                    {
                        richServer.LoadDocument(file_generate);
                        FileStream fOut = File.Open(fPdf, FileMode.Create);
                        richServer.ExportToPdf(fOut);
                        fOut.Close();
                    }
                    objResponse.Content = "TRUE~" + fPdf;
                }
                else if (is_multi_page == true)
                    objResponse.Content = "TRUE~" + filename_export_multi_page;
                else
                    objResponse.Content = "TRUE~" + file_generate;
            }
            else
                objResponse.Content = "FALSE~" + file_generate;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string create_file_docx_all_template_2020(Stream dataStream)
        {
            log.Info("buoc 0.1");
            dynamic objRequest = common_function.read_request_web_service(dataStream);
            string sql_data_header = "";
            string server = objRequest.host_name;
            int port = objRequest.port;
            string database_name = objRequest.database_name;
            string mau_bien_ban = objRequest.mau_bien_ban;
            string para01 = objRequest.para01;
            string para02 = objRequest.para02;
            string para03 = objRequest.para03;
            string para04 = objRequest.para04;
            string para05 = objRequest.para05;
            DataTable dt = new DataTable();
            DataTable dt_field = new DataTable();
            bool table_dynamic = true;
            string loai_table = objRequest.table_dynamic;
            if (!String.IsNullOrEmpty(loai_table))
            {
                table_dynamic = Convert.ToBoolean(loai_table);
            }
            string export_type = "docx";
            string loai_export_type = objRequest.export_type;
            if (!String.IsNullOrEmpty(loai_export_type))
            {
                export_type = loai_export_type;
            }

            // Thực thi câu SQL để lấy dữ liệu
            bool is_multi_page = false;
            log.Info("buoc 0.10");
            Execute_SQL ObjExecute = new Execute_SQL();
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            bool error = false;
            string file_generate = "";
            string filename_export_multi_page = "";
            try
            {
                string sql_header = string.Format("select a.sql_header, a.id, a.is_multi_page " +
                    "from dv_export_doc_config_header a " +
                    "where a.table_name = '{0}'", mau_bien_ban);
                DataTable dt_header = ObjExecute.GetData(sql_header, server, port, database_name);
                if (dt_header.Rows.Count > 0)
                {
                    sql_data_header = dt_header.Rows[0]["sql_header"].ToString();
                    sql_data_header = sql_data_header.Replace("para01", para01);
                    sql_data_header = sql_data_header.Replace("para02", para02);
                    sql_data_header = sql_data_header.Replace("para03", para03);
                    sql_data_header = sql_data_header.Replace("para04", para04);
                    sql_data_header = sql_data_header.Replace("para05", para05);
                }
                else
                {
                    objResponse = new System.Dynamic.ExpandoObject();
                    objResponse.Content = file_generate;
                    return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
                }
                dt = ObjExecute.GetData(sql_data_header, server, port, database_name);
                log.Info("buoc 0.20");
                string sql_field = string.Format("select a.name as replace, a.name_value as value, c.name as type, b.id as export_doc_config_header_id " +
                    "from dv_export_doc_config_detail a " +
                    "left join dv_export_doc_config_header b on a.export_doc_config_header_id = b.id " +
                    "left join dv_col_type_sql c on a.col_type_sql_id = c.id " +
                    "where b.table_name = '{0}'", mau_bien_ban);
                dt_field = ObjExecute.GetData(sql_field, server, port, database_name);
                log.Info("buoc 0.30");
                // Thực thi tạo file word
                bien_ban_docx.cam_co_so_tiet_kiem ObjGenerate = new bien_ban_docx.cam_co_so_tiet_kiem();
                if (dt_header.Rows.Count > 0)
                {
                    if (dt_header.Rows[0]["is_multi_page"] != System.DBNull.Value)
                        is_multi_page = Convert.ToBoolean(dt_header.Rows[0]["is_multi_page"]);
                    filename_export_multi_page = ObjGenerate.CreateFileNameReport(mau_bien_ban);
                }
                using (DevExpress.Pdf.PdfDocumentProcessor pdfBPT = new DevExpress.Pdf.PdfDocumentProcessor())
                {
                    if (is_multi_page)
                    {
                        pdfBPT.CreateEmptyDocument(filename_export_multi_page);
                    }
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        log.Info("buoc 0.40");
                        DataRow row_header = dt.Rows[i];
                        file_generate = ObjGenerate.CreateBienBanTempalte_2020(row_header, mau_bien_ban, dt_field);
                        if (dt_field.Rows.Count > 0)
                        {
                            string export_doc_config_header_id = dt_field.Rows[0]["export_doc_config_header_id"].ToString();
                            string sql_table = "select id as export_doc_config_table_id, name, table_index, num_col, sql_exe, num_row, font_size " +
                                " from dv_export_doc_config_table " +
                                " where export_doc_config_header_id  = " + export_doc_config_header_id +
                                " order by table_index";
                            DataTable dt_table = new DataTable();
                            dt_table = ObjExecute.GetData(sql_table, server, port, database_name);
                            int table_deleted_count = 0;
                            for (int row_table = 0; row_table < dt_table.Rows.Count; row_table++)
                            {
                                DataRow row_field = dt_table.Rows[row_table];
                                string export_doc_config_table_id = row_field["export_doc_config_table_id"].ToString();
                                int table_index = Convert.ToInt32(row_field["table_index"].ToString());
                                int num_col = Convert.ToInt32(row_field["num_col"].ToString());
                                int num_row = Convert.ToInt32(row_field["num_row"].ToString());
                                int font_size = Convert.ToInt32(row_field["font_size"].ToString());

                                string sql_exe = row_field["sql_exe"].ToString();
                                sql_exe = sql_exe.Replace("para01", para01);
                                sql_exe = sql_exe.Replace("para02", para02);
                                sql_exe = sql_exe.Replace("para03", para03);
                                sql_exe = sql_exe.Replace("para04", para04);
                                sql_exe = sql_exe.Replace("para05", para05);
                                /// Thay thế điều kiện header từ câu SQL để lấy dữ liệu vấn tin cho các bảng con liên quan từng báo cáo
                                /// mặt định là para_header_id
                                if (dt.Columns.Contains("para_header_id"))
                                {
                                    string para_header_id = dt.Rows[i]["para_header_id"].ToString();
                                    sql_exe = sql_exe.Replace("para_header_id", para_header_id);
                                }
                                DataTable dt_chitiet = new DataTable();
                                dt_chitiet = ObjExecute.GetData(sql_exe, server, port, database_name);
                                string sql_column = "select a.stt, a.col_width, a.header_text, a.col_type_sql_id, a.field_text, b.name as col_type, a.canh_le " +
                                    ", a.convert_dd_so, a.is_border" +
                                    " from dv_export_doc_config_table_define a " +
                                    " left join dv_col_type_sql b on a.col_type_sql_id = b.id " +
                                    " where a.export_doc_config_table_id = " + export_doc_config_table_id +
                                    " order by a.stt";
                                DataTable dt_column = new DataTable();
                                dt_column = ObjExecute.GetData(sql_column, server, port, database_name);
                                DataTable dt_total = new DataTable();
                                string sql_total = "select a.from_cell, a.to_cell, a.field_replace, a.value_type " +
                                    "from dv_export_doc_config_table_total a " +
                                    "where a.export_doc_config_table_id = " + export_doc_config_table_id +
                                    " order by a.from_cell";
                                dt_total = ObjExecute.GetData(sql_total, server, port, database_name);
                                if (table_dynamic)
                                {
                                    file_generate = ObjGenerate.replace_table_all_case_base_define_2020(row_header, dt_field, dt_chitiet, dt_column, dt_total, file_generate, "", table_index, num_col);
                                }
                                else
                                {
                                    file_generate = ObjGenerate.replace_table_all_case_base_define_not_dynamic_2020(row_header, dt_field, dt_chitiet, dt_column, dt_total, file_generate, "", table_index, num_col, num_row, font_size, ref table_deleted_count);
                                }
                            }
                        }
                        if (is_multi_page == true)
                        {
                            //RichEditDocumentServer richServer = new RichEditDocumentServer();
                            //richServer.LoadDocument(file_generate);
                            //string fTemp = Path.ChangeExtension(file_generate, ".pdf");
                            //fTemp = fTemp.Replace("WordFile", "PdfFile");
                            //FileStream fOut = File.Open(fTemp, FileMode.Create);
                            //richServer.ExportToPdf(fOut);
                            //fOut.Close();
                            pdfBPT.AppendDocument(file_generate);
                        }

                    }
                }


            }
            catch (Exception ex)
            {
                error = true;
                file_generate = ex.ToString();
                log.Info("buoc 100 ex: " + ex.ToString());
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            if (!error)
            {
                if (export_type == "pdf" && is_multi_page == false)
                {
                    string fPdf = Path.ChangeExtension(file_generate, ".pdf");
                    fPdf = fPdf.Replace("WordFile", "PdfFile");
                    using (RichEditDocumentServer richServer = new RichEditDocumentServer())
                    {
                        richServer.LoadDocument(file_generate);
                        FileStream fOut = File.Open(fPdf, FileMode.Create);
                        richServer.ExportToPdf(fOut);
                        fOut.Close();
                    }
                    objResponse.Content = "TRUE~" + fPdf;
                }
                else if (is_multi_page == true)
                    objResponse.Content = "TRUE~" + filename_export_multi_page;
                else
                    objResponse.Content = "TRUE~" + file_generate;
            }
            else
                objResponse.Content = "FALSE~" + file_generate;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string AccessFolderShare(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string result = "";
            bool bresult = true;
            try
            {
                dynamic objRequest = common_function.read_request_web_service(dataStream);
                int port = objRequest.port;
                string database_name = objRequest.database_name;
                Utilities.Network.NetworkDrive nd = new Utilities.Network.NetworkDrive();
                nd.MapNetworkDrive(@"\\10.130.2.14\d$\common\dbfsql", "I:", "administrator", "dtwebserver12!@lien");
                //File.ReadAllText(@"I:\cauva.txt");
                log.Error(string.Format("truowcs khi tao file kiem tra file"));
                File.ReadAllText(@"I:\cauva.txt");
                log.Error(string.Format("truowcs khi tao file kiem tra file"));
                // Trả về file_name 
                objResponse.Content = bresult.ToString() + "~Success";
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);

            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE" + "~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE" + "~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string SyncDBFromFoxPostgreeForDLTHO_CN310(Stream dataStream)
        {
            dynamic objRequest = common_function.read_request_web_service(dataStream);
            string sql_execute = objRequest.sql_execute;
            string server = objRequest.host_name;
            int port = objRequest.port;
            string folder_path = objRequest.folder_path;
            string map_driver = objRequest.map_driver;
            string database_name = objRequest.database_name;
            string folder_path_zip = objRequest.folder_path_zip;
            string host_ftp = objRequest.host_ftp; //"ftpmn.bidvbank.bidv.com";
            string url_ftp = objRequest.url_ftp; //"FTPData/ChiNhanh/MienNam/TPHCM/APP/DLGoc";
            string user_ftp = objRequest.user_ftp; //"user_ftp";
            string pass_ftp = objRequest.pass_ftp; //"pass_ftp";
            string datadate = objRequest.datadate; //"";
            string[] a_date = datadate.Split('-');
            string table_postgree = objRequest.table_postgree;
            string table_fox = objRequest.table_fox;
            string url_dlg_zip = objRequest.url_dlg_zip; //"url_dlg_zip";
            string url_dlg_extract = objRequest.url_dlg_extract; //"url_dlg_extract";
            string get_date_into_sql = objRequest.get_date_into_sql; //"get_date_into_sql";
            string only_data_lastest = objRequest.only_data_lastest; //"only_data_lastest";
            string table_current = objRequest.table_current; //"table_current";
            string id_get_status_cur = objRequest.id_get_status_cur; //id_get_status_cur
            string sync_to_sql_header_id = objRequest.sync_to_sql_header_id; //sync_to_sql_header_id
            string get_data_cur_any_date = objRequest.get_data_cur_any_date; //get_data_cur_any_date
            string username = objRequest.username; //username
            string password = objRequest.password; //password
            string format_date = objRequest.format_date; //format_date
            string num_date_cur = objRequest.num_date_cur; //num_date_cur
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string status_result = "success";
            try
            {

                Utilities.Network.NetworkDrive nd = new Utilities.Network.NetworkDrive();
                //log.Error(string.Format("loi truoc khi nhap: {0}, map driver {1}, user {2}, pass {3}", folder_path, map_driver, username, password));
                nd.MapNetworkDrive(string.Format(@"{0}", folder_path), map_driver + ":", username, password);
                //nd.MapNetworkDrive(@"\\10.130.2.14\d$\common\dbfsql", "I:", "administrator", "dtwebserver12!@lien");
                log.Error(string.Format("dltho hcm: map path: {0}, map driver {1}, user {2}, pass {3}", folder_path, map_driver, username, password));

                DataTable dt = new DataTable();
                DataTable dt_column = new DataTable();
                // Thực thi câu SQL để lấy dữ liệu
                DateTime dDate = new DateTime(Convert.ToInt32(a_date[0]), Convert.ToInt32(a_date[1]), Convert.ToInt32(a_date[2]));
                //dDate = dDate.AddDays(-1);
                string date_dmmyy = string.Format("{0}{1:00}{2}", dDate.Day, dDate.Month, dDate.Year - 2000);
                string date_ddmmyy = string.Format("{0:00}{1:00}{2}", dDate.Day, dDate.Month, dDate.Year - 2000);
                string date_mmddyy = string.Format("{0:00}{1:00}{2}", dDate.Month, dDate.Day, dDate.Year - 2000);
                string date_yymmdd = string.Format("{2}{1:00}{0:00}", dDate.Month, dDate.Day, dDate.Year - 2000);
                string s_yyyy_mm_dd = string.Format("{0}-{1:00}-{2:00}", dDate.Year, dDate.Month, dDate.Day);
                string file_name_fox = string.Format("{0}{1}", date_ddmmyy, table_fox);
                if (format_date == "dmmyy")
                {
                    file_name_fox = table_fox.Replace("dmmyy", date_dmmyy);
                }
                else if (format_date == "ddmmyy")
                {
                    file_name_fox = table_fox.Replace("ddmmyy", date_ddmmyy);
                }
                else if (format_date == "mmddyy")
                {
                    file_name_fox = table_fox.Replace("mmddyy", date_mmddyy);
                }
                else if (format_date == "yymmdd")
                {
                    file_name_fox = table_fox.Replace("yymmdd", date_yymmdd);
                }

                string file_full_name = string.Format(@"{0}:\{1}", map_driver, file_name_fox);
                log.Error(string.Format("dltho hcm: bat dau kiem tra file dbf {0}", file_full_name));
                if (!File.Exists(file_full_name))
                {
                    file_full_name = "";
                }
            
                // thực thi đọc file du lieu goc Date
                DirectoryInfo extract_path = new DirectoryInfo(url_dlg_extract);
                log.Error(string.Format("qua buoc doc file zip {0}", file_full_name));
                bool readdata = false;
                bool file_not_found = false;
                if (file_full_name == "")
                {
                    /// không tồn tại file
                    log.Error(string.Format("không tồn tại file zip {0}", file_full_name));
                    file_not_found = true;
                    status_result = "faile";
                }
                else
                {
                    if (get_date_into_sql == "True")
                    {
                        log.Error(string.Format("tim duoc file va tao file {0}", file_full_name));
                        dt = ParseDBF.ReadDBF(file_full_name);
                        readdata = true;
                        log.Error(string.Format("Da doc file, bat dau dau vao sql"));
                        status_result = sync_database.sync_database_dltho.ExecuteInsertInto_DLTHO(dt, server, port, database_name, table_postgree, file_name_fox, table_fox, s_yyyy_mm_dd, table_current, 0);
                        //File.Delete(path_file_name);
                    }
                    if (only_data_lastest == "True")
                    {
                        log.Error(string.Format("tim duoc file va tao file {0}", file_full_name));
                        string sql = string.Format("select id from {0} where datadate > '{1}' limit 1", table_current, s_yyyy_mm_dd);
                        log.Error(string.Format("tim duoc file va tao sql: {0}", sql));
                        DataTable data = common_sql.GetData(sql, server, port, database_name);
                        log.Error(string.Format("tim duoc file va tao file 100"));
                        if (data.Rows.Count == 0 || get_data_cur_any_date == "True")
                        {
                            if (readdata == false)
                            {
                                dt = ParseDBF.ReadDBF(file_full_name);
                            }
                            log.Error(string.Format("tim duoc file va tao file 200"));
                            status_result = sync_database.sync_database_dltho.ExecuteInsertInto_DLTHOCurrent(dt, server, port, database_name, table_postgree,
                                file_name_fox, table_fox, s_yyyy_mm_dd, table_current, get_data_cur_any_date, num_date_cur);
                        }
                    }
                }
                if ("success" == status_result || file_not_found == true)
                {
                    sql_execute = "select a.id ";
                    sql_execute += "from dv_dlg_get_status_detail a left join dv_dlg_get_status b on a.dlg_get_status_id = b.id ";
                    sql_execute += string.Format("where sync_to_sql_header_id = {0} ", sync_to_sql_header_id);
                    sql_execute += string.Format("and b.datadate = '{0}'", datadate);
                    DataTable data_get = common_sql.GetData(sql_execute, server, port, database_name);
                    id_get_status_cur = "0";
                    if (data_get.Rows.Count > 0)
                    {
                        id_get_status_cur = data_get.Rows[0]["id"].ToString().Trim();
                        if (file_not_found)
                        {
                            sql_execute = string.Format("update dv_dlg_get_status_detail set state = 'draft', int_dlg = 0 where id = {0}", id_get_status_cur);
                        }
                        else
                        {
                            sql_execute = string.Format("update dv_dlg_get_status_detail set state = 'done', int_dlg = 1 where id = {0}", id_get_status_cur);
                        }
                        int result_ex = common_sql.ExecuteNoneQueryPostgree(sql_execute, server, port, database_name);
                    }
                    else
                    {
                        DateTime cur_time = DateTime.Now;
                        string yyyy_mm_dd_hh_mm_ss_cur = string.Format("{0}-{1:00}-{2:00} {3:0}:{4:0}:{5:0}", cur_time.Year, cur_time.Month, cur_time.Day, cur_time.Hour, cur_time.Minute, cur_time.Second);
                        string id_get_status_header_cur = "0";
                        sql_execute = string.Format("select * from dv_dlg_get_status where datadate = '{0}'", datadate);
                        data_get = common_sql.GetData(sql_execute, server, port, database_name);
                        if (data_get.Rows.Count > 0)
                        {
                            id_get_status_header_cur = data_get.Rows[0]["id"].ToString().Trim();
                        }
                        else
                        {
                            sql_execute = string.Format("insert into dv_dlg_get_status (datadate, date_dlg, int_dlg, date_ftp, int_ftp, state, create_date, create_uid) ");
                            sql_execute += string.Format(" values ('{0}', '{1}', {2}, '{3}', {4}, '{5}', '{1}', 1)", datadate, yyyy_mm_dd_hh_mm_ss_cur, 0, yyyy_mm_dd_hh_mm_ss_cur, 0, "draft");
                            id_get_status_header_cur = common_sql.ExecuteExecuteScalarPostgree(sql_execute, server, port, database_name).ToString();
                        }
                        if (file_not_found)
                        {
                            sql_execute = string.Format("insert into dv_dlg_get_status_detail(int_dlg, state, dlg_get_status_id, sync_to_sql_header_id, create_date, create_uid) ");
                            sql_execute += string.Format("values ({0}, '{1}', {2}, {3}, '{4}', 1)",
                                0, "draft", id_get_status_header_cur, sync_to_sql_header_id, yyyy_mm_dd_hh_mm_ss_cur);
                        }
                        else
                        {
                            sql_execute = string.Format("insert into dv_dlg_get_status_detail(int_dlg, state, dlg_get_status_id, sync_to_sql_header_id, create_date, create_uid) ");
                            sql_execute += string.Format("values ({0}, '{1}', {2}, {3}, '{4}', 1)",
                                1, "done", id_get_status_header_cur, sync_to_sql_header_id, yyyy_mm_dd_hh_mm_ss_cur);
                        }
                        id_get_status_cur = common_sql.ExecuteExecuteScalarPostgree(sql_execute, server, port, database_name).ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE" + "~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse.Content = "TRUE" + "~" + status_result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }
        public string CallTimeOut(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string result = "";
            try
            {
                dynamic objRequest = common_function.read_request_web_service(dataStream);
                string sql_email = objRequest.sql_email;
                string email_send_to = objRequest.email_send_to;
                string email_cc = objRequest.email_cc;
                string server = objRequest.host_name;
                string user_send_email = objRequest.user_send_email;
                string pass_send_email = objRequest.pass_send_email;
                string database_name = objRequest.database_name;
                string para01 = objRequest.para01;
                string para02 = objRequest.para02;
                string para03 = objRequest.para03;
                string para04 = objRequest.para04;
                string para05 = objRequest.para05;
                int port = objRequest.port;
                bool bresult = true;
                string str_sql = "insert into dv_dlg_get_status (datadate, int_dlg, state) values ('2020-01-01', 1, 'draft')";
                int return_v = common_sql.ExecuteExecuteScalarPostgree(str_sql, server, port, database_name);
                for (int i = 1; i < 20; i++)
                {
                    System.Threading.Thread.Sleep(1000);
                }
                str_sql = "update dv_dlg_get_status set state ='done' where id = " + return_v;
                common_sql.ExecuteNoneQueryPostgree(str_sql, server, port, database_name).ToString();
                // Trả về file_name 
                objResponse.Content = bresult.ToString() + "~Success";
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);

            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE" + "~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE" + "~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string create_file_chart_nhom_mau(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string result = "";
            try
            {
                dynamic objRequest = common_function.read_request_web_service(dataStream);
                report.nhom_mau_report report_nm = new report.nhom_mau_report();
                bool bresult = report_nm.CreateChartReportNhomMau(objRequest);
                // Trả về file_name
                objResponse.Content = bresult.ToString() + "~Success";

                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);

            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE" + "~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE" + "~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }
        public string create_file_chart_pcr(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string result = "";
            dynamic objRequest = common_function.read_request_web_service(dataStream);
            try
            {
                report.nhom_mau_report report_nm = new report.nhom_mau_report();
                bool bresult = report_nm.CreateChartReportPCR(objRequest);
                // Trả về file_name
                objResponse.Content = bresult.ToString() + "~Success";

                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);

            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                string server = objRequest.host_name;
                string database_name = objRequest.database_name;
                string para05 = objRequest.para05;
                int port = objRequest.port;
                string note = ex.Message.Replace("'", "''");
                string sql = string.Format("update iwkc_xu_ly_phan_tich a set state_xu_ly = 'done', note = 'process fail: {1}'" +
                    " where a.id = {0}" +
                    " "
                    , para05, note);
                common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);

                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE" + "~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE" + "~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string create_file_chart_vi_sinh(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string result = "";
            dynamic objRequest = common_function.read_request_web_service(dataStream);
            try
            {
                report.nhom_mau_report report_nm = new report.nhom_mau_report();
                bool bresult = report_nm.CreateChartReportVisinh(objRequest);
                // Trả về file_name
                objResponse.Content = bresult.ToString() + "~Success";

                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);

            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                string server = objRequest.host_name;
                string database_name = objRequest.database_name;
                string para05 = objRequest.para05;
                int port = objRequest.port;
                string note = ex.Message.Replace("'", "''");
                string sql = string.Format("update iwkc_xu_ly_phan_tich a set state_xu_ly = 'done', note = 'process fail: {1}'" +
                    " where a.id = {0}" +
                    " "
                    , para05, note);
                common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);

                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE" + "~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE" + "~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string create_file_chart_dnm_attm(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string result = "";
            dynamic objRequest = common_function.read_request_web_service(dataStream);
            try
            {
                report.nhom_mau_report report_nm = new report.nhom_mau_report();
                bool bresult = report_nm.CreateChartReportDinhNhomMauATTM(objRequest);
                // Trả về file_name
                objResponse.Content = bresult.ToString() + "~Success";

                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);

            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                string server = objRequest.host_name;
                string database_name = objRequest.database_name;
                string para05 = objRequest.para05;
                int port = objRequest.port;
                string note = ex.Message.Replace("'", "''");
                string sql = string.Format("update iwkc_xu_ly_phan_tich a set state_xu_ly = 'done', note = 'process fail: {1}'" +
                    " where a.id = {0}" +
                    " "
                    , para05, note);
                common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);

                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE" + "~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE" + "~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string create_file_chart_viem_gan_b_c(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string result = "";
            dynamic objRequest = common_function.read_request_web_service(dataStream);
            try
            {
                report.nhom_mau_report report_nm = new report.nhom_mau_report();
                bool bresult = report_nm.CreateChartReportViemGanBC(objRequest);
                // Trả về file_name
                objResponse.Content = bresult.ToString() + "~Success";

                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);

            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                string server = objRequest.host_name;
                string database_name = objRequest.database_name;
                string para05 = objRequest.para05;
                int port = objRequest.port;
                string note = ex.Message.Replace("'", "''");
                string sql = string.Format("update iwkc_xu_ly_phan_tich a set state_xu_ly = 'done', note = 'process fail: {1}'" +
                    " where a.id = {0}" +
                    " "
                    , para05, note);
                common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);

                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE" + "~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE" + "~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string create_file_chart_nuoc_tieu(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string result = "";
            dynamic objRequest = common_function.read_request_web_service(dataStream);
            try
            {
                report.nhom_mau_report report_nm = new report.nhom_mau_report();
                bool bresult = report_nm.CreateChartReportNuocTieu(objRequest);
                // Trả về file_name
                objResponse.Content = bresult.ToString() + "~Success";

                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);

            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                string server = objRequest.host_name;
                string database_name = objRequest.database_name;
                string para05 = objRequest.para05;
                int port = objRequest.port;
                string note = ex.Message.Replace("'", "''");
                string sql = string.Format("update iwkc_xu_ly_phan_tich a set state_xu_ly = 'done', note = 'process fail: {1}'" +
                    " where a.id = {0}" +
                    " "
                    , para05, note);
                common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);

                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE" + "~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE" + "~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string create_file_word_nhom_mau(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            dynamic objRequest = common_function.read_request_web_service(dataStream);
            string result = "";
            try
            {
                report.nhom_mau_report report_nm = new report.nhom_mau_report();
                bool bresult = report_nm.CreateWordReportNhomMau(objRequest);
                // Trả về file_name
                objResponse.Content = bresult.ToString() + "~Success";

                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);

            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                string server = objRequest.host_name;
                string database_name = objRequest.database_name;
                string para05 = objRequest.para05;
                int port = objRequest.port;
                string note = ex.Message.Replace("'", "''");
                string sql = string.Format("update iwkc_xu_ly_phan_tich a set state_xu_ly = 'done', note = 'process fail: {1}'" +
                    " where a.id = {0}" +
                    " "
                    , para05, note);
                common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE" + "~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE" + "~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string create_file_word_pcr(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            dynamic objRequest = common_function.read_request_web_service(dataStream);
            string result = "";
            try
            {
                report.nhom_mau_report report_nm = new report.nhom_mau_report();
                bool bresult = report_nm.CreateWordReportPCR(objRequest);
                // Trả về file_name
                objResponse.Content = bresult.ToString() + "~Success";

                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);

            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                string server = objRequest.host_name;
                string database_name = objRequest.database_name;
                string para05 = objRequest.para05;
                int port = objRequest.port;
                string note = ex.Message.Replace("'", "''");
                string sql = string.Format("update iwkc_xu_ly_phan_tich a set state_xu_ly = 'done', note = 'process fail: {1}'" +
                    " where a.id = {0}" +
                    " "
                    , para05, note);
                common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);

                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE" + "~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE" + "~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string create_file_word_base_kich_ban(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            dynamic objRequest = common_function.read_request_web_service(dataStream);
            string result = "";
            try
            {
                report.nhom_mau_report report_nm = new report.nhom_mau_report();
                bool bresult = report_nm.create_file_word_base_kich_ban(objRequest);
                // Trả về file_name
                objResponse.Content = bresult.ToString() + "~Success";

                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);

            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                string server = objRequest.host_name;
                string database_name = objRequest.database_name;
                string para05 = objRequest.para05;
                int port = objRequest.port;
                string note = ex.Message.Replace("'", "''");
                string sql = string.Format("update iwkc_xu_ly_phan_tich a set state_xu_ly = 'done', note = 'process fail: {1}'" +
                    " where a.id = {0}" +
                    " "
                    , para05, note);
                common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);

                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE" + "~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE" + "~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string noi_file_word_nhom_mau(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            dynamic objRequest = common_function.read_request_web_service(dataStream);
            string result = "";
            try
            {
                report.nhom_mau_report report_nm = new report.nhom_mau_report();
                bool bresult = report_nm.NoiFileBanPhanTich(objRequest);
                // Trả về file_name
                objResponse.Content = bresult.ToString() + "~Success";

                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);

            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                string server = objRequest.host_name;
                string database_name = objRequest.database_name;
                string para05 = objRequest.para05;
                int port = objRequest.port;
                string note = ex.Message.Replace("'", "''");
                string sql = string.Format("update iwkc_xu_ly_phan_tich a set state_xu_ly = 'done', note = 'process fail: {1}'" +
                    " where a.id = {0}" +
                    " "
                    , para05, note);
                common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);

                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE" + "~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE" + "~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string tao_file_tra_ket_qua_nhom_mau(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string result = "";
            try
            {
                dynamic objRequest = common_function.read_request_web_service(dataStream);
                report.nhom_mau_report report_nm = new report.nhom_mau_report();
                string sresult = report_nm.PhieuTraKetQua(objRequest);
                // Trả về file_name
                objResponse.Content = "TRUE~" + sresult;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);

            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string dang_ky_tham_gia_chuong_trinh(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string result = "";
            try
            {
                dynamic objRequest = common_function.read_request_web_service(dataStream);
                xml_rpc_api rpc_api = new xml_rpc_api();
                string sresult = rpc_api.dang_ky_tham_gia_chuong_trinh(objRequest);
                // Trả về file_name
                objResponse.Content = "TRUE~" + sresult;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);

            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }
        public string post_phan_phoi_ws_api(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            dynamic objRequest = common_function.read_request_web_service(dataStream);
            string server = objRequest.host_name_pos;
            string database_name = objRequest.database_name;
            string dot_detail_id = objRequest.dot_detail_id;
            int port = objRequest.port_pos;
            string result = "";
            string sql = "";
            try
            {
                xml_rpc_api rpc_api = new xml_rpc_api();
                string sresult = rpc_api.post_phan_phoi_ws_api(objRequest);
                // Trả về file_name
                string[] a_sresult = sresult.Split('~');
                if (a_sresult[0] == "0")
                {
                    sql = string.Format("update iwkc_dot_detail a set state_xu_ly = 'done', note = 'process fail: {1}'" +
                        " where a.id = {0}" +
                        " "
                        , dot_detail_id, a_sresult[2].Replace("'", "''"));
                    common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
                    objResponse.Content = "FALSE~" + a_sresult[2].Replace("'", "''");
                }
                else
                {
                    objResponse.Content = "TRUE~" + sresult;
                    sql = string.Format("update iwkc_dot_detail a set state_xu_ly = 'done', note = 'process done'" +
                        " where a.id = {0}" +
                        " "
                        , dot_detail_id);
                    common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
                }
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);

            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                string note = ex.Message.Replace("'", "''");
                sql = string.Format("update iwkc_dot_detail a set state_xu_ly = 'done', note = 'process fail: {1}'" +
                    " where a.id = {0}" +
                    " "
                    , dot_detail_id, note);
                common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string post_phan_phoi_all_mau_ws_api(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            dynamic objRequest = common_function.read_request_web_service(dataStream);
            string server = objRequest.host_name_pos;
            string database_name = objRequest.database_name;
            string dot_header_id = objRequest.dot_header_id;
            int port = objRequest.port_pos;
            string result = "";
            string sql = "";
            try
            {
                xml_rpc_api rpc_api = new xml_rpc_api();
                sql = string.Format("select a.id from iwkc_dot_detail a" +
                    " where a.dot_header_id = {0}" +
                    " "
                    , dot_header_id);
                DataTable dt_dot_detail = common_sql.GetData(sql, server, port, database_name);
                string sresult = "";
                for (int i = 0; i < dt_dot_detail.Rows.Count; i++)
                {
                    DataRow row = dt_dot_detail.Rows[i];
                    string dot_detail_id = row["id"].ToString();
                    objRequest.dot_detail_id = dot_detail_id;
                    sresult = rpc_api.post_phan_phoi_ws_api(objRequest);
                    // Trả về file_name
                    string[] a_sresult = sresult.Split('~');
                    if (a_sresult[0] == "0")
                    {
                        sql = string.Format("update iwkc_dot_detail a set state_xu_ly = 'done', note = 'process fail: {1}'" +
                            " where a.id = {0}" +
                            " "
                            , dot_detail_id, a_sresult[2].Replace("'", "''"));
                        common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
                    }
                    else
                    {
                        sql = string.Format("update iwkc_dot_detail a set state_xu_ly = 'done', note = 'process done'" +
                        " where a.id = {0}" +
                        " "
                        , dot_detail_id);
                        common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
                    }
                }
                sql = string.Format("update iwkc_dot_header a set state_xu_ly = 'done', note = 'process done'" +
                " where a.id = {0}" +
                " "
                , dot_header_id);
                common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
                objResponse.Content = "TRUE~" + sresult;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);

            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                string note = ex.Message.Replace("'", "''");
                sql = string.Format("update iwkc_dot_detail a set state_xu_ly = 'done', note = 'process fail: {1}'" +
                    " where a.dot_header_id = {0} and state_xu_ly = ''" +
                    " "
                    , dot_header_id, note);
                common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
                sql = string.Format("update iwkc_dot_header a set state_xu_ly = 'done', note = 'process fail: {1}'" +
                " where a.id = {0}" +
                " "
                , dot_header_id, note);
                common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }
        
        public string dang_ky_tham_gia_one_chuong_trinh_chu_ky(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string result = "";
            try
            {
                dynamic objRequest = common_function.read_request_web_service(dataStream);
                xml_rpc_api rpc_api = new xml_rpc_api();
                string sresult = rpc_api.dang_ky_tham_gia_one_chuong_trinh_chu_ky(objRequest);
                // Trả về file_name
                objResponse.Content = "TRUE~" + sresult;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);

            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }

        public string dang_ky_delete_tham_gia_one_chuong_trinh_chu_ky(Stream dataStream)
        {
            dynamic objResponse = new System.Dynamic.ExpandoObject();
            string result = "";
            try
            {
                dynamic objRequest = common_function.read_request_web_service(dataStream);
                xml_rpc_api rpc_api = new xml_rpc_api();
                string sresult = rpc_api.dang_ky_delete_tham_gia_one_chuong_trinh_chu_ky(objRequest);
                // Trả về file_name
                objResponse.Content = "TRUE~" + sresult;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);

            }
            catch (Exception ex)
            {
                log.Error(string.Format("exception: {0}", ex.Message));
                objResponse = new System.Dynamic.ExpandoObject();
                objResponse.Content = "FALSE~" + ex.Message;
                return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            }
            // Trả về file_name 
            objResponse = new System.Dynamic.ExpandoObject();
            objResponse.Content = "TRUE~" + result;
            return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
        }        
        //End CauVo
        /////////////////////////////////////////////////////////////////////////////////////////////
        //Begin TienND
        //region TienND code
    
        //End TienND
        /////////////////////////////////////////////////////////////////////////////////////////////
        //Begin DiemNTM
        //region DiemNTM code
        //End DiemNTM

    }

}


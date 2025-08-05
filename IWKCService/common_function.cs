using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using OfficeOpenXml;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.IO;
using System.Net;
using System.Text;
using System.Data;
using IWKCService.admin;
using System.IO.Compression;
using System.Globalization;


namespace IWKCService
{
    public class common_function
    {
        static string USER_DB = "openpg";
        static string PASS_DB = "openpgpwd";
        //static public int port = 5432;
        //static public string database_name = "kdt_20151230";
        //static public string server = "localhost";
        static public string FOLDER_FOX = @"\\10.130.2.10\dulieutho$\DuLieuTho\data\DLTho";
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        static public void format_value_folow_colum(ExcelWorksheet worksheet, int max_row, int[] arr_col, string format_string)
        {
            foreach (int col_v in arr_col)
            {
                worksheet.Cells[1, col_v, max_row, col_v].Style.Numberformat.Format = format_string;
            }
        }
        static public dynamic read_request_web_service(Stream dataStream)
        {

            StreamReader reader = new StreamReader(dataStream, Encoding.UTF8);
            string jsonObject = reader.ReadToEnd();
            //Trường hợp truyền tiếng việt
            jsonObject = jsonObject.Replace("\\", "\\\\");
            dynamic objRequest = Newtonsoft.Json.JsonConvert.DeserializeObject(jsonObject);
            return objRequest;
        }

        static public Dictionary<string, string> read_request_web_service_dict(Stream dataStream)
        {

            StreamReader reader = new StreamReader(dataStream, Encoding.UTF8);
            string jsonObject = reader.ReadToEnd();
            //Trường hợp truyền tiếng việt
            jsonObject = jsonObject.Replace("\\", "\\\\");
            Dictionary<string, string> objRequest = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonObject);
            return objRequest;
        }

        static public string read_number_form_db(string value)
        {
            if (value == "") return "0";
            else return value;
        }

        static public string replace_char_special(string value)
        {
            return value.Replace(",", ";").Replace("\"", "'");
        }
        static public string cut_char_with_len(string value, int len)
        {
            if (value.Length > len) return value.Substring(0, len);
            return value;
        }

        static public string convert_date_time_to_yyyy_mm_dd(string value, string templateInput = "ymd")
        {
            if (value == "") return "";
            string[] arr_s = new string[]{};
            string date_ = "";
            if (value.Length > 10)
            {
                arr_s = value.Split(' ');
                date_ = arr_s[0].Replace("-", "/");
            }
            else 
            {
                date_ = value.Replace("-", "/");
            }
            string[] arr_date = date_.Split('/');
            string date_ddmmyy = "";
            if (templateInput == "ymd")
            {
                date_ddmmyy = string.Format("{0}-{1:00}-{2:00}", arr_date[0], arr_date[1], arr_date[2]);
            }
            else
            {
                date_ddmmyy = string.Format("{0}-{1:00}-{2:00}", arr_date[2], arr_date[1], arr_date[0]);
            }
            return date_ddmmyy;
        }

        static public string convert_date_time_to_string_dd_mm_yyyy(DateTime date)
        {
            return string.Format("{0:dd/MM/yyyy}", date);
        }

        static public void format_value_folow_list_colum(ExcelWorksheet worksheet, int min_row, int max_row, List<int> format_col_type, string format_string)
        {
            foreach (int i in format_col_type)
            {
                worksheet.Cells[min_row, i, max_row, i].Style.Numberformat.Format = format_string;
            }
        }

        
        //public static DataTable ReadFileFox(string FileFolder)
        //{
        //    string sFolderPath = FileFolder;
        //    string sConn = "Driver={Microsoft Visual FoxPro Driver};SourceType=DBF;SourceDB=" + sFolderPath + ";Exclusive=No; Collate=Machine;NULL=NO;DELETED=YES;BACKGROUNDFETCH=NO;";
        //    //string sConn = "Driver={dBASE Files};SourceType=DBF;SourceDB=" + sFolderPath + ";Exclusive=No; Collate=Machine;NULL=NO;DELETED=YES;BACKGROUNDFETCH=NO;";
        //    //string sConn = "Provider=Microsoft.ACE.OLEDB.12.0;Extended Properties=dBASE IV;Data Source='" + sFolderPath + "'";
        //    DateTime dDate = DateTime.Now;
        //    dDate = dDate.AddDays(-1);

        //    string date_ddmmyy = string.Format("{0}{1}{2}", dDate.Day, dDate.Month, dDate.Year - 2000);
        //    string SelectQRY = string.Format(@"SELECT * FROM {0}\{1}cif_all_date.310.dbf",FileFolder, date_ddmmyy);
        //    //string InsertQRY = @"Insert Into D:\CauVA\kiemtoan_2015\glhist_xuat_4305.dbf (number) values ('1234-123-1234')";
        //    //string UpdateQRY = @"Update D:\Database\Files\Test.dbf Set number = '9999-999-9999' Where number = '1234-123-1234'";
        //    //string DeleteQRY = @"Delete FROM D:\Database\Files\Test.dbf Where number = '9999-999-9999'";
        //    DataTable dt = new DataTable();
        //    /*Read Example*/
        //    dt = common_sql.GetDataFoxPro(sConn, SelectQRY, true);
        //    ExecuteInsertIntoCifAllDate(dt);
        //    SelectQRY = string.Format(@"SELECT * FROM {0}\\291215cfmast.310.dbf", FileFolder, date_ddmmyy);
        //    dt = common_sql.GetDataFoxPro(sConn, SelectQRY, true);
        //    ExecuteInsertIntoCFMast(dt);
        //    /*Insert Example*/
        //    //dt = RunQuery(sConn, InsertQRY, false);
        //    ///*Delete Example*/
        //    //dt = RunQuery(sConn, DeleteQRY, false);
        //    ///*Update Example*/
        //    //dt = RunQuery(sConn, UpdateQRY, false);
        //    return dt;
        //}

        static public string file_out_dbf_exist_and_wait_until_exist_zip(string path_file_name_zip, 
            string extract_folder, string file_name)
        {
            int icount = 1;
            while (!File.Exists(path_file_name_zip) && icount < 10)
            {
                icount += 1;
                log.Error(string.Format("loop search file: {0}", path_file_name_zip));
                try { 
                    System.Threading.Thread.Sleep(100); 
                } 
                catch (Exception ex) 
                { throw ex; }
            }
            if (icount >= 10)
                return "";
            //DirectoryInfo extract_path = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TempFile"));
            DirectoryInfo extract_path = new DirectoryInfo(extract_folder);
            string path_file_name = string.Format(@"{0}\{1}", extract_folder, file_name);
            File.Delete(path_file_name);
            ZipFile.ExtractToDirectory(path_file_name_zip, extract_folder);

            return path_file_name;
        }
        ///Download File From FTP Server /// 
        ///Base url of FTP Server
        ///if file is in root then write FileName Only if is in use like "subdir1/subdir2/filename.ext"
        ///Username of FTP Server
        ///Password of FTP Server
        ///Folderpath where you want to Download the File
        /// Status String from Server
        public static bool DownloadFile(string FtpUrl, string FileNameToDownload,
                            string userName, string password, string tempDirPath)
        {
            string ResponseDescription = "";
            bool iResult = true;
            string PureFileName = new FileInfo(FileNameToDownload).Name;
            string DownloadedFilePath = tempDirPath + "/" + PureFileName;
            string downloadUrl = String.Format("ftp://{0}/{1}", FtpUrl, FileNameToDownload);
            FtpWebRequest req = (FtpWebRequest)FtpWebRequest.Create(downloadUrl);
            req.Method = WebRequestMethods.Ftp.DownloadFile;
            req.Credentials = new NetworkCredential(userName, password);
            req.UseBinary = true;
            req.Proxy = null;
            int icount = 1;
            bool cont = true;
            while (icount <10 && cont)
            {
                try
                {
                    FtpWebResponse response = (FtpWebResponse)req.GetResponse();
                    Stream stream = response.GetResponseStream();
                    byte[] buffer = new byte[2048];
                    FileStream fs = new FileStream(DownloadedFilePath, FileMode.Create);
                    int ReadCount = stream.Read(buffer, 0, buffer.Length);
                    while (ReadCount > 0)
                    {
                        fs.Write(buffer, 0, ReadCount);
                        ReadCount = stream.Read(buffer, 0, buffer.Length);
                    }
                    ResponseDescription = response.StatusDescription;
                    fs.Close();
                    stream.Close();
                    cont = false;
                }
                catch (Exception e)
                {
                    icount += 1;
                    System.Threading.Thread.Sleep(100); 
                    Console.WriteLine(e.Message);
                }
            }
            if (icount >= 10)
                //// khong lay file thanh cong
                iResult = false;
            return iResult;
        }
        public static string get_file_by_ftp(string host_ftp, string url_ftp,
            string user_ftp, string pass_ftp, string url_download_des, string file_name, string folder_path,
            string url_dlg_zip, string url_dlg_extract){
            bool result = common_function.DownloadFile(host_ftp, string.Format(@"{0}/{1}.zip",
                url_ftp, file_name), user_ftp, pass_ftp, url_dlg_zip);
            string path_file_name = "";
            string path_file_name_zip = "";
            path_file_name_zip = string.Format(@"{0}\{1}.zip", url_dlg_zip, file_name);
            path_file_name = string.Format(@"{0}\{1}.dbf", url_dlg_extract, file_name);
            if (!result)
            {
                if (! File.Exists(path_file_name_zip))
                {
                    if (!File.Exists(path_file_name))
                    {
                        return "";
                    }
                    else
                    {
                        return path_file_name;
                    }
                }
            }
            path_file_name = string.Format(@"{0}\{1}.dbf", folder_path, file_name);
            //string path_file_name_zip = string.Format(@"{0}\{1}.zip", url_dlg_zip, file_name);
            log.Error(string.Format("tim file {0}, {1}", path_file_name_zip, path_file_name));
            try
            {
                path_file_name = common_function.file_out_dbf_exist_and_wait_until_exist_zip(path_file_name_zip, url_dlg_extract, file_name + ".dbf");
            }
            catch (Exception e)
            {
                log.Error(string.Format("Loi doc file sanghix file zip {0}, {1}, {2}, {3}", e.Message, path_file_name_zip, url_dlg_extract, file_name));
            }
            return path_file_name;
        }
        public static string create_folder_file_name(string year, string folder_value)
        {
            int pos = folder_value.LastIndexOf("\\");
            string result = folder_value.Substring(0, pos);
            result = result + "\\" + year + folder_value.Substring(pos + 1);
            return result;
        }
        public static string format_num_to_string(string s_value, string thousand_sparate, bool has_decimal)
        {
            if (!(has_decimal))
            {
                s_value = string.Format("{0:#,##0}", Convert.ToInt64(Convert.ToDouble(s_value)));
            }
            else
            {
                s_value = string.Format("{0:#,##0.##}", Convert.ToDouble(s_value));
            }
            
            if (thousand_sparate == ".")
            {
                s_value = s_value.Replace(".", "-");
                s_value = s_value.Replace(",", ".");
                s_value = s_value.Replace("-", ",");
            }
            return s_value;
        }

        public static string convert_date_of_excel_to_string_yyyy_mm_dd(string date_s)
        {
            string sresult = "";
            string[] arr_s = new string[] { };
            string date_ = "";
            if (date_s.Length > 10)
            {
                arr_s = date_s.Split(' ');
                date_ = arr_s[0].Replace("/", "-");
            }
            else
            {
                date_ = date_s.Replace("/", "-");
            }
            string[] date_a = date_.Replace('/', '-').Split('-');
            DateTime dtemp = DateTime.Now;
            if ("  -   -" == date_s || "" == date_s)
            {
                sresult = "";
            }
            else
            {
                if (date_a[1].Length == 3)
                {
                    if (DateTime.TryParseExact(date_s, "dd-MMM-yy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dtemp))
                    {
                        sresult = string.Format("{0:yyyy-MM-dd}", dtemp);
                    }
                    else
                    {
                        dtemp = new DateTime(Convert.ToInt32(date_a[2]), Convert.ToInt32(date_a[1]), Convert.ToInt32(date_a[0]));
                    }

                }
                else
                {
                    dtemp = new DateTime(Convert.ToInt32(date_a[2]), Convert.ToInt32(date_a[1]), Convert.ToInt32(date_a[0]));
                    sresult = string.Format("{0:yyyy-MM-dd}", dtemp);
                }
            }
            return sresult;
        }
        public static string create_and_check_url_report(string url_put_file, string code_ctck, string code_dot, bool is_delete)
        {
            if (!System.IO.Directory.Exists(url_put_file))
            {
                System.IO.Directory.CreateDirectory(url_put_file);
            }
            url_put_file = string.Format(@"{0}\{1}", url_put_file, code_ctck);
            if (!System.IO.Directory.Exists(url_put_file))
            {
                System.IO.Directory.CreateDirectory(url_put_file);
            }
            url_put_file = string.Format(@"{0}\{1}", url_put_file, code_dot);
            if (!System.IO.Directory.Exists(url_put_file))
            {
                System.IO.Directory.CreateDirectory(url_put_file);
            }
            bool cont = true;
            int i = 0;
            while (cont)
            {
                string folder_count = string.Format("{0:000}", i);
                string url_put_file_temp = string.Format(@"{0}\{1}", url_put_file, folder_count);
                if (!System.IO.Directory.Exists(url_put_file_temp))
                {
                    url_put_file = url_put_file_temp;
                    System.IO.Directory.CreateDirectory(url_put_file);
                    cont = false;
                    while (!System.IO.Directory.Exists(url_put_file_temp))
                    {
                        System.Threading.Thread.Sleep(100); 
                    }
                }
                else if (is_delete)
                {
                    {
                        System.IO.DirectoryInfo di = new DirectoryInfo(url_put_file_temp);
                        foreach (FileInfo file in di.EnumerateFiles())
                        {
                            file.Delete();
                        }
                    }
                    url_put_file = url_put_file_temp;
                    cont = false;
                }
                else
                {
                    i++;
                }
            }
            return url_put_file;
        }

    }
}
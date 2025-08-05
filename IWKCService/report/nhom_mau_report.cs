using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DevExpress.XtraCharts;
using DevExpress.XtraReports.UI;
using System.Data;
using System.IO;
using DevExpress.XtraRichEdit;
using DevExpress.XtraRichEdit.API.Native;
using DevExpress.XtraPrinting;


namespace IWKCService.report
{
    public class nhom_mau_report
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public bool CreateChartReportNhomMau(dynamic objRequest)
        {
            bool result = true;
            
            string server = objRequest.host_name;
            string database_name = objRequest.database_name;
            string nhom_chuong_trinh_id = objRequest.nhom_chuong_trinh_id;
            string sql_chtn = "";
            string sql_abo_rhd = "";
            string dot_header_id = objRequest.dot_header_id;
            string para01 = objRequest.para01;
            string para02 = objRequest.para02;
            string para03 = objRequest.para03;
            string para04 = objRequest.para04;
            string para05 = objRequest.para05;
            int port = objRequest.port;
            string code_ctck = objRequest.code_ctck;
            string code_dot = objRequest.code_dot;
            string nam_trien_khai = objRequest.nam_trien_khai;
            string sql_chuong_trinh = string.Format("select * from iwkc_sql_create_chart where nhom_chuong_trinh_id = {0}", nhom_chuong_trinh_id);
            DataTable data_sql = common_sql.GetData(sql_chuong_trinh, server, port, database_name);
            if (data_sql.Rows.Count == 0)
            {
                //// không tồn tại định nghĩa trong sql
                return false;
            }
            sql_chtn = data_sql.Rows[0]["sql_group_01"].ToString();
            sql_chtn = sql_chtn.Replace("para01", dot_header_id);
            sql_abo_rhd = data_sql.Rows[0]["sql_group_02"].ToString();
            sql_abo_rhd = sql_abo_rhd.Replace("para01", dot_header_id);
            DataTable data_chtn = common_sql.GetData(sql_chtn, server, port, database_name);
            bar_chart_nhom_mau_chtn report = new bar_chart_nhom_mau_chtn();
            XRChart xrchart_chtn = (XRChart)report.FindControl("xrchart_chtn", true);
            Series se_pass = xrchart_chtn.Series["pass"];
            se_pass.Points.Clear();
            Series se_fail = xrchart_chtn.Series["fail"];
            se_fail.Points.Clear();
            Series se_no_point = xrchart_chtn.Series["no_point"];
            se_no_point.Points.Clear();
            DirectoryInfo dirApp = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/"));
            string url_app = dirApp.ToString();
            //string url_app = HttpContext.Current.Server.MapPath("~/");
            string url_put_file = string.Format(@"{0}\ReportData\Chart\{1}", url_app, nam_trien_khai);
            if (!System.IO.Directory.Exists(url_put_file))
            {
                System.IO.Directory.CreateDirectory(url_put_file);
            }
            string cur_time = string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now);
            string file_name_chtn = string.Format(@"{0}_{1}_chtn_{2}.bmp", code_ctck, code_dot, cur_time);
            string file_name_abo = string.Format(@"{0}_{1}_abo_{2}.bmp", code_ctck, code_dot, cur_time);
            string file_name_rhd = string.Format(@"{0}_{1}_rhd_{2}.bmp", code_ctck, code_dot, cur_time);
            string full_name_chtn = string.Format(@"{3}\{0}_{1}_chtn_{2}.bmp", code_ctck, code_dot, cur_time, url_put_file);
            string full_name_abo = string.Format(@"{3}\{0}_{1}_abo_{2}.bmp", code_ctck, code_dot, cur_time, url_put_file);
            string full_name_rhd = string.Format(@"{3}\{0}_{1}_rhd_{2}.bmp", code_ctck, code_dot, cur_time, url_put_file);
            for (int i = 0; i <= data_chtn.Rows.Count - 1; i++)
            {
                string id = data_chtn.Rows[i]["id"].ToString();
                string name = data_chtn.Rows[i]["name"].ToString();
                string state = data_chtn.Rows[i]["state"].ToString();
                string ket_qua_don_vi = data_chtn.Rows[i]["ket_qua_don_vi"].ToString();
                string total_don_vi = data_chtn.Rows[i]["total_don_vi"].ToString();
                string phan_tram_value = data_chtn.Rows[i]["phan_tram_value"].ToString();
                SeriesPoint point = new SeriesPoint(name, phan_tram_value);
                if (state == "pass")
                {
                    se_pass.Points.Add(point);
                }
                else if (state == "fail")
                {
                    se_fail.Points.Add(point);
                }
                else
                {
                    se_no_point.Points.Add(point);
                }
            }
            report.CreateDocument();
            report.ExportToImage(full_name_chtn, System.Drawing.Imaging.ImageFormat.Bmp);
            DataTable data_seri = common_sql.GetData(sql_abo_rhd, server, port, database_name);
            bar_chart_nhom_mau_tong_hop report_abo = new bar_chart_nhom_mau_tong_hop();
            bar_chart_nhom_mau_tong_hop report_rhd = new bar_chart_nhom_mau_tong_hop();
            XRChart xrchart_abo = (XRChart)report_abo.FindControl("xrChart_Tong_Hop", true);
            XRChart xrchart_rhd = (XRChart)report_rhd.FindControl("xrChart_Tong_Hop", true);
            Series se_abo = xrchart_abo.Series["seri_chart"];
            se_abo.Points.Clear();
            Series se_rhd = xrchart_rhd.Series["seri_chart"];
            se_rhd.Points.Clear();
            bool b_exist_abo_fail = false;
            bool b_exist_rhd_fail = false;
            for (int i = 0; i <= data_seri.Rows.Count - 1; i++)
            {
                string id = data_seri.Rows[i]["id"].ToString();
                string name = data_seri.Rows[i]["name"].ToString();
                string code = data_seri.Rows[i]["code"].ToString();
                string state = data_seri.Rows[i]["state"].ToString();
                string ket_qua_don_vi = data_seri.Rows[i]["ket_qua_don_vi"].ToString();
                string total_don_vi = data_seri.Rows[i]["total_don_vi"].ToString();
                string phan_tram_value = data_seri.Rows[i]["phan_tram_value"].ToString();
                if (code == "abo")
                {
                    if (state == "pass")
                    {
                        SeriesPoint point = new SeriesPoint("Đạt", phan_tram_value);
                        se_abo.Points.Add(point);
                    }
                    else if (state == "fail")
                    {
                        b_exist_abo_fail = true;
                        SeriesPoint point = new SeriesPoint("Không đạt", phan_tram_value);
                        se_abo.Points.Add(point);
                    }
                }
                else if (code == "rhd")
                {
                    if (state == "pass")
                    {
                        SeriesPoint point = new SeriesPoint("Đạt", phan_tram_value);
                        se_rhd.Points.Add(point);
                    }
                    else if (state == "fail")
                    {
                        b_exist_rhd_fail = true;
                        SeriesPoint point = new SeriesPoint("Không đạt", phan_tram_value);
                        se_rhd.Points.Add(point);
                    }
                }
            }
            if (! b_exist_abo_fail)
            {
                SeriesPoint point = new SeriesPoint("Không đạt", "0");
                se_abo.Points.Add(point);
            }
            if (!b_exist_rhd_fail)
            {
                SeriesPoint point = new SeriesPoint("Không đạt", "0");
                se_rhd.Points.Add(point);
            }
            report_abo.CreateDocument();
            report_abo.ExportToImage(full_name_abo, System.Drawing.Imaging.ImageFormat.Bmp);
            report_rhd.CreateDocument();
            report_rhd.ExportToImage(full_name_rhd, System.Drawing.Imaging.ImageFormat.Bmp);
            string sql = "";
            ///Cập nhật CHTN
            sql = string.Format("update iwkc_bang_phan_tich_kqxl_header a set file_name_chart = '{0}', full_file_chart = '{2}'" +
                " from iwkc_bang_phan_tich b, iwkc_loai_mau c " +
                " where a.bang_phan_tich_id = b.id" +
                " and a.loai_mau_id = c.id" +
                " and b.dot_header_id = {1}" +
                " and c.code = 'chtn'"
                , file_name_chtn, dot_header_id, full_name_chtn);
            common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
            ///Cập nhật ABO
            sql = string.Format("update iwkc_bang_phan_tich_kqxl_header a set file_name_chart = '{0}', full_file_chart = '{2}'" +
                " from iwkc_bang_phan_tich b, iwkc_loai_mau c " +
                " where a.bang_phan_tich_id = b.id" +
                " and a.loai_mau_id = c.id" +
                " and b.dot_header_id = {1}" +
                " and c.code = 'abo'"
                , file_name_abo, dot_header_id, full_name_abo);
            common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
            ///Cập nhật RHD
            sql = string.Format("update iwkc_bang_phan_tich_kqxl_header a set file_name_chart = '{0}', full_file_chart = '{2}'" +
                " from iwkc_bang_phan_tich b, iwkc_loai_mau c " +
                " where a.bang_phan_tich_id = b.id" +
                " and a.loai_mau_id = c.id" +
                " and b.dot_header_id = {1}" +
                " and c.code = 'rhd'"
                , file_name_rhd, dot_header_id, full_name_rhd);
            common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
            /// Cập nhật trạng thái xử ly
            /// self.write({'state': 'chart', 'state_xu_ly': 'done'})
            sql = string.Format("update iwkc_xu_ly_phan_tich a set state = 'chart', state_xu_ly = 'done', note = 'process success'" +
                " where a.id = {0}" +
                " "
                , para05);
            common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
            return result;
        }

        public bool CreateChartReportPCR(dynamic objRequest)
        {
            bool result = true;

            string server = objRequest.host_name;
            string database_name = objRequest.database_name;
            string sql_dinhtinh = "";
            string sql_dinhluong = "";
            string dot_header_id = objRequest.dot_header_id;
            string para01 = objRequest.para01;
            string para02 = objRequest.para02;
            string para03 = objRequest.para03;
            string para04 = objRequest.para04;
            string para05 = objRequest.para05;
            int port = objRequest.port;
            string code_ctck = objRequest.code_ctck;
            string code_dot = objRequest.code_dot;
            string nam_trien_khai = objRequest.nam_trien_khai;
            string nhom_chuong_trinh_id = objRequest.nhom_chuong_trinh_id;
            string sql = "";
            string sql_chuong_trinh = string.Format("select * from iwkc_sql_create_chart where nhom_chuong_trinh_id = {0}", nhom_chuong_trinh_id);
            DataTable data_sql = common_sql.GetData(sql_chuong_trinh, server, port, database_name);
            if (data_sql.Rows.Count == 0)
            {
                //// không tồn tại định nghĩa trong sql
                return false;
            }
            sql_dinhtinh = data_sql.Rows[0]["sql_group_01"].ToString();
            sql_dinhtinh = sql_dinhtinh.Replace("para01", dot_header_id);
            sql_dinhluong = data_sql.Rows[0]["sql_group_02"].ToString();
            sql_dinhluong = sql_dinhluong.Replace("para01", dot_header_id);

            DataTable data_dinhtinh = common_sql.GetData(sql_dinhtinh, server, port, database_name);
            string label_an_d_all = "Dương tính";
            string total_an_d_all = "0";
            string label_dont_all = "Âm tính";
            string total_dont_all = "0";
            string total_ko_kq_all = "0";
            string name_dung = "";
            string value_show = "";
            string label_khong_kq = "Không trả kết quả";
            string name_loai_bo = "Chưa phát hiện";
            DirectoryInfo dirApp = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/"));
            string url_app = dirApp.ToString();
            string url_put_file = string.Format(@"{0}ReportData\Chart\{1}", url_app, nam_trien_khai);
            url_put_file = common_function.create_and_check_url_report(url_put_file, code_ctck, code_dot, true);
            for (int i = 0; i <= data_dinhtinh.Rows.Count - 1; i++)
            {
                bar_char_pcr_dinh_tinh report = new bar_char_pcr_dinh_tinh();
                XRChart xrchart_main = (XRChart)report.FindControl("xrChartMain", true);
                Series serial_dinh_tinh = xrchart_main.Series["serial_dinh_tinh"];
                serial_dinh_tinh.Points.Clear();
                Series serial_dt_tb = xrchart_main.Series["serial_dt_tb"];
                serial_dt_tb.Points.Clear();
                string cur_time = string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now);
                string id = data_dinhtinh.Rows[i]["id"].ToString(); /// ket quả thông số mode
                string file_name_dinhtinh = string.Format(@"dinhtinh_all_{0}_{1}.bmp", cur_time, id);
                string full_name_dinhtinh = string.Format(@"{0}\{1}", url_put_file, file_name_dinhtinh);
                SeriesPoint point;
                string thong_so_id = data_dinhtinh.Rows[i]["thong_so_id"].ToString();
                string thong_so_ket_luan_id = data_dinhtinh.Rows[i]["thong_so_ket_luan_id"].ToString();
                string dot_detail_id = data_dinhtinh.Rows[i]["dot_detail_id"].ToString();
                string sql_ten_loai_bo = string.Format("select a.name from iwkc_thong_so_ket_luan a where a.thong_so_id = {0} and a.id != {1} and a.hieu_luc = True", thong_so_id, thong_so_ket_luan_id);
                DataTable data_loai_bo = common_sql.GetData(sql_ten_loai_bo, server, port, database_name);
                if (data_loai_bo.Rows.Count > 0)
                {
                    name_loai_bo = data_loai_bo.Rows[0]["name"].ToString();
                }
                if (data_dinhtinh.Rows[i]["lv_xl"].ToString() == "1")
                {
                    name_dung = data_dinhtinh.Rows[i]["ket_luan"].ToString();
                    label_an_d_all = name_dung;
                    label_dont_all = name_loai_bo;
                    value_show = data_dinhtinh.Rows[i]["kq_n"].ToString();
                    total_an_d_all = value_show;
                    point = new SeriesPoint(name_dung, value_show);
                    serial_dinh_tinh.Points.Add(point);
                    string kq_sai = data_dinhtinh.Rows[i]["kq_sai"].ToString();
                    if (kq_sai == "")
                    {
                        kq_sai = "0";
                    }
                    total_dont_all = kq_sai;
                    SeriesPoint point_na = new SeriesPoint(name_loai_bo, kq_sai);
                    serial_dinh_tinh.Points.Add(point_na);

                    /// add giá trị phần không trả kết quả
                    string kq_n_ko_kq = data_dinhtinh.Rows[i]["kq_ko_tra"].ToString();
                    if (kq_n_ko_kq == "")
                    {
                        kq_n_ko_kq = "0";
                    }
                    total_ko_kq_all = kq_n_ko_kq;
                    point_na = new SeriesPoint(label_khong_kq, kq_n_ko_kq);
                    serial_dinh_tinh.Points.Add(point_na);

                    /// add thêm mấy giá trị khởi tạo cho phần thiết bị giá trị là 0
                    point = new SeriesPoint(label_an_d_all, "0");
                    serial_dt_tb.Points.Add(point);
                    point = new SeriesPoint(label_dont_all, "0");
                    serial_dt_tb.Points.Add(point);
                    point = new SeriesPoint(label_khong_kq, "0");
                    serial_dt_tb.Points.Add(point);

                }
                else
                {
                    point = new SeriesPoint(label_an_d_all, total_an_d_all);
                    serial_dinh_tinh.Points.Add(point);
                    point = new SeriesPoint(label_dont_all, total_dont_all);
                    serial_dinh_tinh.Points.Add(point);
                    point = new SeriesPoint(label_khong_kq, total_ko_kq_all);
                    serial_dinh_tinh.Points.Add(point);
                    /// add thông tin cho line thiết bị
                    string kq_dung = data_dinhtinh.Rows[i]["kq_n"].ToString();
                    point = new SeriesPoint(label_an_d_all, kq_dung);
                    serial_dt_tb.Points.Add(point);
                    string kq_sai = data_dinhtinh.Rows[i]["kq_sai"].ToString();
                    if (kq_sai == "")
                    {
                        kq_sai = "0";
                    }
                    point = new SeriesPoint(label_dont_all, kq_sai);
                    serial_dt_tb.Points.Add(point);
                    string kq_n_ko_kq = data_dinhtinh.Rows[i]["kq_ko_tra"].ToString();
                    if (kq_n_ko_kq == "")
                    {
                        kq_n_ko_kq = "0";
                    }
                    point = new SeriesPoint(label_khong_kq, kq_n_ko_kq);
                    serial_dt_tb.Points.Add(point);
                }
                report.CreateDocument();
                report.ExportToImage(full_name_dinhtinh, System.Drawing.Imaging.ImageFormat.Bmp);
                sql = string.Format("update iwkc_xl_mau_ket_qua_thong_so_mode a set file_name_chart = '{0}', full_file_chart = '{1}'" +
                    " where a.id = {2}"
                    , file_name_dinhtinh, full_name_dinhtinh, id);
                common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
            }
            //thực hiện tiếp phần định lượng phần sẽ có 2 phần cấp all thiết bị và cấp chi tiết từng thiết bị tương ứng
            /// xóa các link hình cũ đi
            common_sql.ExecuteNoneQueryPostgree(string.Format("delete from iwkc_bang_phan_tich_file_char a USING iwkc_bang_phan_tich b where a.bang_phan_tich_id = b.id and b.dot_header_id = {0}", dot_header_id), server, port, database_name);

            DataTable data_dinhluong = common_sql.GetData(sql_dinhluong, server, port, database_name);
            
            for (int i = 0; i <= data_dinhluong.Rows.Count - 1; i++)
            {
                DataRow row = data_dinhluong.Rows[i];
                FunctionPCR.ThucHienVeDoThiAllCapPCR(server, port, database_name, nam_trien_khai, code_ctck, code_dot, row, url_put_file);
            }
            /// Cập nhật trạng thái xử ly
            /// self.write({'state': 'chart', 'state_xu_ly': 'done'})
            sql = string.Format("update iwkc_xu_ly_phan_tich a set state = 'chart', state_xu_ly = 'done', note = 'process sucess'" +
                " where a.id = {0}" +
                " "
                , para05);
            common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
            return result;
        }

        public string CreateSQL_DNM_ATTM(string full_name, string ma_thong_so, string export_doc_config_all_report_id, string export_doc_config_header_id, string dot_header_id)
        {
            string sql_ = "";
            sql_ += " insert into iwkc_bang_phan_tich_file_char (name, bang_phan_tich_id, thong_so_id, export_doc_config_all_report_id, export_doc_config_header_id, full_file)";
            sql_ += string.Format(" select distinct 'rId8' as name, b.bang_phan_tich_id, a.thong_so_id, {0} export_doc_config_all_report_id, {1} export_doc_config_header_id", export_doc_config_all_report_id, export_doc_config_header_id);
            sql_ += string.Format(", '{0}' full_file", full_name);
            sql_ += " from iwkc_dang_ky_tb_mau_detail a";
            sql_ += " left join iwkc_dang_ky_tb_mau_header b on a.dang_ky_tb_mau_header_id = b.id";
            sql_ += " left join iwkc_thong_so c on a.thong_so_id = c.id";
            sql_ += " left join iwkc_bang_phan_tich d on b.bang_phan_tich_id = d.id";
            sql_ += string.Format(" where lower(c.code) = '{0}'", ma_thong_so);
            sql_ += string.Format(" and d.dot_header_id = {0}", dot_header_id);
            sql_ += " order by b.bang_phan_tich_id";
            return sql_;
        }

        public string CreateSQL_DinhDanhAB(string full_name, string i_dot_detail_id, string pphap_nhom_vsinh_id, string export_doc_config_header_dinh_danh_id, string dong_thuan)
        {
            string sql_ = "";
            sql_ += " insert into iwkc_bang_phan_tich_file_char (name, dot_detail_id, bang_phan_tich_id, export_doc_config_header_id, full_file)";
            sql_ += string.Format(" select 'rId8' as name, b.dot_detail_id, a.bang_phan_tich_id, {0} export_doc_config_header_id,", export_doc_config_header_dinh_danh_id);
            sql_ += string.Format(" '{0}' full_file", full_name);
            sql_ += " from iwkc_dang_ky_tb_mau_header a";
            sql_ += string.Format(" left join lateral (select * from iwkc_dky_tb_mau_detail_ddanh a1 where a1.dang_ky_tb_mau_header_id = a.id and a1.pphap_nhom_vsinh_id = {0} limit 1) a2 on true", pphap_nhom_vsinh_id);
            sql_ += " left join iwkc_xl_mau_ket_qua b on a.xl_mau_ket_qua_id = b.id";
            sql_ += " left join iwkc_thop_kqua_nhom_dky c on b.thop_kqua_nhom_dky_id = c.id";
            sql_ += string.Format(" where b.dot_detail_id = {0}", i_dot_detail_id);
            sql_ += " and a2.id is not null ";
            sql_ += " and (2 in (select nhom_don_vi_id from iwkc_thop_kqua_xly_nhom_dky a0 where a0.thop_kqua_nhom_dky_id = c.id))";
            sql_ += " and (3 in (select nhom_don_vi_id from iwkc_thop_kqua_xly_nhom_dky a0 where a0.thop_kqua_nhom_dky_id = c.id))";
            sql_ += string.Format(" and b.pphap_nhom_vsinh_id = {0}", pphap_nhom_vsinh_id);
            sql_ += string.Format(" and b.tinh_diem = {0}", dong_thuan);
            return sql_;
        }
        public string CreateSQL_DinhDanhC(string full_name, string i_dot_detail_id, string pphap_nhom_vsinh_id, string export_doc_config_header_dinh_danh_id, string dong_thuan)
        {
            string sql_ = "";
            sql_ += " insert into iwkc_bang_phan_tich_file_char (name, dot_detail_id, bang_phan_tich_id, export_doc_config_header_id, full_file)";
            sql_ += string.Format(" select 'rId8' as name, b.dot_detail_id, a.bang_phan_tich_id, {0} export_doc_config_header_id,", export_doc_config_header_dinh_danh_id);
            sql_ += string.Format(" '{0}' full_file", full_name);
            sql_ += " from iwkc_dang_ky_tb_mau_header a";
            sql_ += string.Format(" left join lateral (select * from iwkc_dky_tb_mau_detail_ddanh a1 where a1.dang_ky_tb_mau_header_id = a.id and a1.pphap_nhom_vsinh_id = {0} limit 1) a2 on true", pphap_nhom_vsinh_id);
            sql_ += " left join iwkc_xl_mau_ket_qua b on a.xl_mau_ket_qua_id = b.id";
            sql_ += " left join iwkc_thop_kqua_nhom_dky c on b.thop_kqua_nhom_dky_id = c.id";
            sql_ += string.Format(" where b.dot_detail_id = {0}", i_dot_detail_id);
            sql_ += " and a2.id is not null ";
            sql_ += " and (4 in (select nhom_don_vi_id from iwkc_thop_kqua_xly_nhom_dky a0 where a0.thop_kqua_nhom_dky_id = c.id))";
            sql_ += string.Format(" and b.pphap_nhom_vsinh_id = {0}", pphap_nhom_vsinh_id);
            sql_ += string.Format(" and b.tinh_diem = {0}", dong_thuan);
            return sql_;
        }
        public bool CreateChartReportDinhNhomMauATTM(dynamic objRequest)
        {
            bool result = true;

            string server = objRequest.host_name;
            string database_name = objRequest.database_name;
            string sql_chart_all = "";
            string dot_header_id = objRequest.dot_header_id;
            string para01 = objRequest.para01;
            string para02 = objRequest.para02;
            string para03 = objRequest.para03;
            string para04 = objRequest.para04;
            string para05 = objRequest.para05;
            int port = objRequest.port;
            string code_ctck = objRequest.code_ctck;
            string code_dot = objRequest.code_dot;
            string nam_trien_khai = objRequest.nam_trien_khai;
            string nhom_chuong_trinh_id = objRequest.nhom_chuong_trinh_id;
            string chuong_trinh_chu_ky_id = objRequest.chuong_trinh_chu_ky_id;
            string sql = "";
            string sql_chuong_trinh = string.Format("select * from iwkc_sql_create_chart where nhom_chuong_trinh_id = {0}", nhom_chuong_trinh_id);
            DataTable data_sql = common_sql.GetData(sql_chuong_trinh, server, port, database_name);
            string export_doc_config_header_all_id = "";
            if (data_sql.Rows.Count == 0)
            {
                //// không tồn tại định nghĩa trong sql
                return false;
            }
            /// Thực hiện xóa hết tất cả đường dẫn của hình ảnh đổi với bảng phân tích
            string sql_delete = "";
            sql_delete = " delete from iwkc_bang_phan_tich_file_char a ";
            sql_delete += " using iwkc_bang_phan_tich b";
            sql_delete += " WHERE a.bang_phan_tich_id = b.id ";
            sql_delete += string.Format(" AND b.dot_header_id = {0}", dot_header_id);
            common_sql.ExecuteNoneQueryPostgree(sql_delete, server, port, database_name);
            //////////////////////////////////////////////////////////////////////////////////////
            //bar_chart_nhom_mau_tong_hop report_abo = new bar_chart_nhom_mau_tong_hop();
            sql_chart_all = data_sql.Rows[0]["sql_group_01"].ToString();
            sql_chart_all = sql_chart_all.Replace("para01", dot_header_id);


            string sql_ = string.Format("select * from dv_export_doc_config_header where name = 'trang_dinh_nhom_mau_attm_cac_mau'");
            DataTable data_cur = common_sql.GetData(sql_, server, port, database_name);
            if (data_cur.Rows.Count == 0)
            {
                //// không tồn tại định nghĩa trong sql
                return false;
            }
            export_doc_config_header_all_id = data_cur.Rows[0]["id"].ToString();
            string id_page_report_p_abo = "16";
            string id_page_report_p_rhd = "17";
            string id_page_report_d_abo = "18";
            string id_page_report_d_rhd = "19";
            string id_page_report_coombs_tt = "20";
            string id_page_report_coombs_gt = "21";
            string id_page_report_slktbt = "22";
            string id_page_report_puhhmd = "23";
            DirectoryInfo dirApp = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/"));
            string url_app = dirApp.ToString();
            string url_put_file = string.Format(@"{0}ReportData\Chart\{1}", url_app, nam_trien_khai);
            url_put_file = common_function.create_and_check_url_report(url_put_file, code_ctck, code_dot, true);

            DataTable data_all = common_sql.GetData(sql_chart_all, server, port, database_name);
            int i = 0;
            int j = 0;
            int n = data_all.Rows.Count;
            Dictionary<string, string> dictValueChart = new Dictionary<string, string>();
            while (i < n)
            {
                string code = data_all.Rows[i]["code"].ToString().ToLower();
                string tong_ko_dat = data_all.Rows[i]["tong_ko_dat"].ToString();
                string tong_dat = data_all.Rows[i]["tong_dat"].ToString();
                dictValueChart[code] = string.Format("{0}-{1}", tong_dat, tong_ko_dat);
                i++;
            }

            SeriesPoint point;
            string []value_cur;
            double gt_dat = 0;
            double gt_ko_dat = 0;
            double pt_dat = 0;
            double pt_ko_dat = 0;
            string file_name;
            string full_name;
            string cur_time = string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now);
            bar_chart_nhom_mau_tong_hop report_all = new bar_chart_nhom_mau_tong_hop();
            XRChart xrchart_all = (XRChart)report_all.FindControl("xrChart_Tong_Hop", true);
            Series se_all = xrchart_all.Series["seri_chart"];
            ///////////////////////////////////////////////////////////
            /// phần vẽ cho char p-abo người nhận
            ///////////////////////////////////////////////////////////
            se_all.Points.Clear();
            if (dictValueChart.ContainsKey("p-abo"))
            {
                value_cur = dictValueChart["p-abo"].Split('-');
                gt_dat = Convert.ToDouble(value_cur[0]);
                gt_ko_dat = Convert.ToDouble(value_cur[1]);
                pt_dat = Math.Round(100 * gt_dat / (gt_dat + gt_ko_dat), 1);
                pt_ko_dat = Math.Round(100 - pt_dat, 1);
                point = new SeriesPoint("Đạt", pt_dat.ToString());
                se_all.Points.Add(point);
                point = new SeriesPoint("Không đạt", pt_ko_dat.ToString());
                se_all.Points.Add(point);
                file_name = string.Format(@"dnm_attm_{0}_{1}.bmp", cur_time, "p-abo");
                full_name = string.Format(@"{0}\{1}", url_put_file, file_name);
                // thực hiện xuất file ra hệ thống
                report_all.CreateDocument();
                report_all.ExportToImage(full_name, System.Drawing.Imaging.ImageFormat.Bmp);
                //#### cập nhật tất cả hình ảnh của phần này
                /// Tìm tất cả bảng phân tích ID mà có thông tin phù hợp với cái này
                sql_ = CreateSQL_DNM_ATTM(full_name, "p-abo", id_page_report_p_abo, export_doc_config_header_all_id, dot_header_id);
                common_sql.ExecuteNoneQueryPostgree(sql_, server, port, database_name);
            }
            ///////////////////////////////////////////////////////////
            /// phần vẽ cho char d-abo người cho
            ///////////////////////////////////////////////////////////
            se_all.Points.Clear();
            if (dictValueChart.ContainsKey("d-abo"))
            {
                value_cur = dictValueChart["d-abo"].Split('-');
                gt_dat = Convert.ToDouble(value_cur[0]);
                gt_ko_dat = Convert.ToDouble(value_cur[1]);
                pt_dat = Math.Round(100 * gt_dat / (gt_dat + gt_ko_dat), 1);
                pt_ko_dat = Math.Round(100 - pt_dat, 1);
                point = new SeriesPoint("Đạt", pt_dat.ToString());
                se_all.Points.Add(point);
                point = new SeriesPoint("Không đạt", pt_ko_dat.ToString());
                se_all.Points.Add(point);
                file_name = string.Format(@"dnm_attm_{0}_{1}.bmp", cur_time, "d-abo");
                full_name = string.Format(@"{0}\{1}", url_put_file, file_name);
                // thực hiện xuất file ra hệ thống
                report_all.CreateDocument();
                report_all.ExportToImage(full_name, System.Drawing.Imaging.ImageFormat.Bmp);
                //#### cập nhật tất cả hình ảnh của phần này
                /// Tìm tất cả bảng phân tích ID mà có thông tin phù hợp với cái này
                sql_ = CreateSQL_DNM_ATTM(full_name, "d-abo", id_page_report_d_abo, export_doc_config_header_all_id, dot_header_id);
                common_sql.ExecuteNoneQueryPostgree(sql_, server, port, database_name);
            }
            ///////////////////////////////////////////////////////////
            /// phần vẽ cho char p-rhd người nhận
            ///////////////////////////////////////////////////////////
            se_all.Points.Clear();
            if (dictValueChart.ContainsKey("p-rhd"))
            {
                value_cur = dictValueChart["p-rhd"].Split('-');
                gt_dat = Convert.ToDouble(value_cur[0]);
                gt_ko_dat = Convert.ToDouble(value_cur[1]);
                pt_dat = Math.Round(100 * gt_dat / (gt_dat + gt_ko_dat), 1);
                pt_ko_dat = Math.Round(100 - pt_dat, 1);
                point = new SeriesPoint("Đạt", pt_dat.ToString());
                se_all.Points.Add(point);
                point = new SeriesPoint("Không đạt", pt_ko_dat.ToString());
                se_all.Points.Add(point);
                file_name = string.Format(@"dnm_attm_{0}_{1}.bmp", cur_time, "p-rhd");
                full_name = string.Format(@"{0}\{1}", url_put_file, file_name);
                // thực hiện xuất file ra hệ thống
                report_all.CreateDocument();
                report_all.ExportToImage(full_name, System.Drawing.Imaging.ImageFormat.Bmp);
                //#### cập nhật tất cả hình ảnh của phần này
                /// Tìm tất cả bảng phân tích ID mà có thông tin phù hợp với cái này
                sql_ = CreateSQL_DNM_ATTM(full_name, "p-rhd", id_page_report_p_rhd, export_doc_config_header_all_id, dot_header_id);
                common_sql.ExecuteNoneQueryPostgree(sql_, server, port, database_name);
            }
            ///////////////////////////////////////////////////////////
            /// phần vẽ cho char d-rhd người cho
            ///////////////////////////////////////////////////////////
            se_all.Points.Clear();
            if (dictValueChart.ContainsKey("d-rhd"))
            {
                value_cur = dictValueChart["d-rhd"].Split('-');
                gt_dat = Convert.ToDouble(value_cur[0]);
                gt_ko_dat = Convert.ToDouble(value_cur[1]);
                pt_dat = Math.Round(100 * gt_dat / (gt_dat + gt_ko_dat), 1);
                pt_ko_dat = Math.Round(100 - pt_dat, 1);
                point = new SeriesPoint("Đạt", pt_dat.ToString());
                se_all.Points.Add(point);
                point = new SeriesPoint("Không đạt", pt_ko_dat.ToString());
                se_all.Points.Add(point);
                file_name = string.Format(@"dnm_attm_{0}_{1}.bmp", cur_time, "d-rhd");
                full_name = string.Format(@"{0}\{1}", url_put_file, file_name);
                // thực hiện xuất file ra hệ thống
                report_all.CreateDocument();
                report_all.ExportToImage(full_name, System.Drawing.Imaging.ImageFormat.Bmp);
                //#### cập nhật tất cả hình ảnh của phần này
                /// Tìm tất cả bảng phân tích ID mà có thông tin phù hợp với cái này
                sql_ = CreateSQL_DNM_ATTM(full_name, "d-rhd", id_page_report_d_rhd, export_doc_config_header_all_id, dot_header_id);
                common_sql.ExecuteNoneQueryPostgree(sql_, server, port, database_name);
            }
            ///////////////////////////////////////////////////////////
            /// phần vẽ cho char coombs_tt
            ///////////////////////////////////////////////////////////
            se_all.Points.Clear();
            if (dictValueChart.ContainsKey("coombs_tt"))
            {
                value_cur = dictValueChart["coombs_tt"].Split('-');
                gt_dat = Convert.ToDouble(value_cur[0]);
                gt_ko_dat = Convert.ToDouble(value_cur[1]);
                pt_dat = Math.Round(100 * gt_dat / (gt_dat + gt_ko_dat), 1);
                pt_ko_dat = Math.Round(100 - pt_dat, 1);
                point = new SeriesPoint("Đạt", pt_dat.ToString());
                se_all.Points.Add(point);
                point = new SeriesPoint("Không đạt", pt_ko_dat.ToString());
                se_all.Points.Add(point);
                file_name = string.Format(@"dnm_attm_{0}_{1}.bmp", cur_time, "coombs_tt");
                full_name = string.Format(@"{0}\{1}", url_put_file, file_name);
                // thực hiện xuất file ra hệ thống
                report_all.CreateDocument();
                report_all.ExportToImage(full_name, System.Drawing.Imaging.ImageFormat.Bmp);
                //#### cập nhật tất cả hình ảnh của phần này
                /// Tìm tất cả bảng phân tích ID mà có thông tin phù hợp với cái này
                sql_ = CreateSQL_DNM_ATTM(full_name, "coombs_tt", id_page_report_coombs_tt, export_doc_config_header_all_id, dot_header_id);
                common_sql.ExecuteNoneQueryPostgree(sql_, server, port, database_name);
            }
            ///////////////////////////////////////////////////////////
            /// phần vẽ cho char coombs_gt
            ///////////////////////////////////////////////////////////
            se_all.Points.Clear();
            if (dictValueChart.ContainsKey("coombs_gt"))
            {
                value_cur = dictValueChart["coombs_gt"].Split('-');
                gt_dat = Convert.ToDouble(value_cur[0]);
                gt_ko_dat = Convert.ToDouble(value_cur[1]);
                pt_dat = Math.Round(100 * gt_dat / (gt_dat + gt_ko_dat), 1);
                pt_ko_dat = Math.Round(100 - pt_dat, 1);
                point = new SeriesPoint("Đạt", pt_dat.ToString());
                se_all.Points.Add(point);
                point = new SeriesPoint("Không đạt", pt_ko_dat.ToString());
                se_all.Points.Add(point);
                file_name = string.Format(@"dnm_attm_{0}_{1}.bmp", cur_time, "coombs_gt");
                full_name = string.Format(@"{0}\{1}", url_put_file, file_name);
                // thực hiện xuất file ra hệ thống
                report_all.CreateDocument();
                report_all.ExportToImage(full_name, System.Drawing.Imaging.ImageFormat.Bmp);
                //#### cập nhật tất cả hình ảnh của phần này
                /// Tìm tất cả bảng phân tích ID mà có thông tin phù hợp với cái này
                sql_ = CreateSQL_DNM_ATTM(full_name, "coombs_gt", id_page_report_coombs_gt, export_doc_config_header_all_id, dot_header_id);
                common_sql.ExecuteNoneQueryPostgree(sql_, server, port, database_name);
            }
            ///////////////////////////////////////////////////////////
            /// phần vẽ cho char slktbt
            ///////////////////////////////////////////////////////////
            se_all.Points.Clear();
            if (dictValueChart.ContainsKey("slktbt"))
            {
                value_cur = dictValueChart["slktbt"].Split('-');
                gt_dat = Convert.ToDouble(value_cur[0]);
                gt_ko_dat = Convert.ToDouble(value_cur[1]);
                pt_dat = Math.Round(100 * gt_dat / (gt_dat + gt_ko_dat), 1);
                pt_ko_dat = Math.Round(100 - pt_dat, 1);
                point = new SeriesPoint("Đạt", pt_dat.ToString());
                se_all.Points.Add(point);
                point = new SeriesPoint("Không đạt", pt_ko_dat.ToString());
                se_all.Points.Add(point);
                file_name = string.Format(@"dnm_attm_{0}_{1}.bmp", cur_time, "slktbt");
                full_name = string.Format(@"{0}\{1}", url_put_file, file_name);
                // thực hiện xuất file ra hệ thống
                report_all.CreateDocument();
                report_all.ExportToImage(full_name, System.Drawing.Imaging.ImageFormat.Bmp);
                //#### cập nhật tất cả hình ảnh của phần này
                /// Tìm tất cả bảng phân tích ID mà có thông tin phù hợp với cái này
                sql_ = CreateSQL_DNM_ATTM(full_name, "slktbt", id_page_report_slktbt, export_doc_config_header_all_id, dot_header_id);
                common_sql.ExecuteNoneQueryPostgree(sql_, server, port, database_name);
            }
            ///////////////////////////////////////////////////////////
            /// phần vẽ cho char puhhmd
            ///////////////////////////////////////////////////////////
            se_all.Points.Clear();
            if (dictValueChart.ContainsKey("puhhmd"))
            {
                value_cur = dictValueChart["puhhmd"].Split('-');
                gt_dat = Convert.ToDouble(value_cur[0]);
                gt_ko_dat = Convert.ToDouble(value_cur[1]);
                pt_dat = Math.Round(100 * gt_dat / (gt_dat + gt_ko_dat), 1);
                pt_ko_dat = Math.Round(100 - pt_dat, 1);
                point = new SeriesPoint("Đạt", pt_dat.ToString());
                se_all.Points.Add(point);
                point = new SeriesPoint("Không đạt", pt_ko_dat.ToString());
                se_all.Points.Add(point);
                file_name = string.Format(@"dnm_attm_{0}_{1}.bmp", cur_time, "puhhmd");
                full_name = string.Format(@"{0}\{1}", url_put_file, file_name);
                // thực hiện xuất file ra hệ thống
                report_all.CreateDocument();
                report_all.ExportToImage(full_name, System.Drawing.Imaging.ImageFormat.Bmp);
                //#### cập nhật tất cả hình ảnh của phần này
                /// Tìm tất cả bảng phân tích ID mà có thông tin phù hợp với cái này
                sql_ = CreateSQL_DNM_ATTM(full_name, "puhhmd", id_page_report_puhhmd, export_doc_config_header_all_id, dot_header_id);
                common_sql.ExecuteNoneQueryPostgree(sql_, server, port, database_name);
            }

            //////////////////////////////////////////////////////////////////////////////////////
            //bar_chart_nhom_mau_tong_hop report_abo = new bar_chart_nhom_mau_tong_hop();
            sql_chart_all = data_sql.Rows[0]["sql_group_02"].ToString();
            sql_chart_all = sql_chart_all.Replace("para01", code_dot);
            sql_chart_all = sql_chart_all.Replace("para02", chuong_trinh_chu_ky_id);
            sql_ = string.Format("select * from dv_export_doc_config_header where name = 'bm02_06_bang_phan_tich_dnhm_attm_page_point'");
            data_cur = common_sql.GetData(sql_, server, port, database_name);
            if (data_cur.Rows.Count == 0)
            {
                //// không tồn tại định nghĩa trong sql
                return false;
            }
            export_doc_config_header_all_id = data_cur.Rows[0]["id"].ToString();
            dinh_nhom_mau_attm_ve_chart_diem_qua_cac_dot(sql_chart_all, code_dot, server, port, database_name, url_put_file, export_doc_config_header_all_id);
            
            /// Cập nhật trạng thái xử ly
            /// self.write({'state': 'chart', 'state_xu_ly': 'done'})
            sql = string.Format("update iwkc_xu_ly_phan_tich a set state = 'chart', state_xu_ly = 'done', note = 'process sucess'" +
                " where a.id = {0}" +
                " "
                , para05);
            common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
            return result;
        }

        public bool CreateChartReportNuocTieu(dynamic objRequest)
        {
            bool result = true;

            string server = objRequest.host_name;
            string database_name = objRequest.database_name;
            string sql_chart_all_thong_so = "";
            string sql_chart_kq_chung = "";
            string dot_header_id = objRequest.dot_header_id;
            string para01 = objRequest.para01;
            string para02 = objRequest.para02;
            string para03 = objRequest.para03;
            string para04 = objRequest.para04;
            string para05 = objRequest.para05;
            int port = objRequest.port;
            string code_ctck = objRequest.code_ctck;
            string code_dot = objRequest.code_dot;
            string nam_trien_khai = objRequest.nam_trien_khai;
            string nhom_chuong_trinh_id = objRequest.nhom_chuong_trinh_id;
            string chuong_trinh_chu_ky_id = objRequest.chuong_trinh_chu_ky_id;
            string sql = "";
            string sql_chuong_trinh = string.Format("select * from iwkc_sql_create_chart where nhom_chuong_trinh_id = {0}", nhom_chuong_trinh_id);
            DataTable data_sql = common_sql.GetData(sql_chuong_trinh, server, port, database_name);
            string export_doc_config_header_all_id = "";
            if (data_sql.Rows.Count == 0)
            {
                //// không tồn tại định nghĩa trong sql
                return false;
            }
            /// Thực hiện xóa hết tất cả đường dẫn của hình ảnh đổi với bảng phân tích
            string sql_delete = "";
            sql_delete = " delete from iwkc_bang_phan_tich_file_char a ";
            sql_delete += " using iwkc_bang_phan_tich b";
            sql_delete += " WHERE a.bang_phan_tich_id = b.id ";
            sql_delete += string.Format(" AND b.dot_header_id = {0}", dot_header_id);
            common_sql.ExecuteNoneQueryPostgree(sql_delete, server, port, database_name);
            //////////////////////////////////////////////////////////////////////////////////////
            //vẽ chart cho các trường hợp qua các đợt của thông số
            sql_chart_all_thong_so = data_sql.Rows[0]["sql_group_01"].ToString();
            sql_chart_all_thong_so = sql_chart_all_thong_so.Replace("para01", dot_header_id);
            sql_chart_all_thong_so = sql_chart_all_thong_so.Replace("para_ma_dot", code_dot);
            sql_chart_all_thong_so = sql_chart_all_thong_so.Replace("para_ctck", chuong_trinh_chu_ky_id);
            string sql_ = string.Format("select * from dv_export_doc_config_header where name = 'trang_nuoc_tieu_cac_thong_so'");
            DataTable data_cur = common_sql.GetData(sql_, server, port, database_name);
            if (data_cur.Rows.Count == 0)
            {
                //// không tồn tại định nghĩa trong sql
                return false;
            }
            export_doc_config_header_all_id = data_cur.Rows[0]["id"].ToString();
            string id_page_report_all_thong_so = "25";
            DirectoryInfo dirApp = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/"));
            string url_app = dirApp.ToString();
            string url_put_file = string.Format(@"{0}ReportData\Chart\{1}", url_app, nam_trien_khai);
            url_put_file = common_function.create_and_check_url_report(url_put_file, code_ctck, code_dot, true);
            //////////////////////////////////////////////////////////////////////////////////////
            //vẽ chart thoong soos qua các đợt
            nuoc_tieu_ve_chart_thong_so_cac_dot(sql_chart_all_thong_so, server, port, database_name, url_put_file, export_doc_config_header_all_id);
            
            //////////////////////////////////////////////////////////////////////////////////////
            //vẽ chart tổng kết các kết quả
            sql_chart_kq_chung = data_sql.Rows[0]["sql_group_02"].ToString();
            sql_chart_kq_chung = sql_chart_kq_chung.Replace("para01", dot_header_id);
            nuoc_tieu_ve_chart_ket_qua_tong_ket(sql_chart_kq_chung, server, port, database_name, url_put_file, export_doc_config_header_all_id);
            /////////////////////

            sql = string.Format("update iwkc_xu_ly_phan_tich a set state = 'chart', state_xu_ly = 'done', note = 'process sucess'" +
                " where a.id = {0}" +
                " "
                , para05);
            common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
            return result;
        }

        public bool CreateChartReportViemGanBC(dynamic objRequest)
        {
            bool result = true;

            string server = objRequest.host_name;
            string database_name = objRequest.database_name;
            string sql_chart_all_thong_so = "";
            string sql_chart_kq_shewhart = "";
            string sql_chart_tong_ket_tso = "";
            string dot_header_id = objRequest.dot_header_id;
            string dot_detail_id = objRequest.dot_detail_id;
            string para01 = objRequest.para01;
            string para02 = objRequest.para02;
            string para03 = objRequest.para03;
            string para04 = objRequest.para04;
            string para05 = objRequest.para05;
            int port = objRequest.port;
            string code_ctck = objRequest.code_ctck;
            string code_dot = objRequest.code_dot;
            string nam_trien_khai = objRequest.nam_trien_khai;
            string nhom_chuong_trinh_id = objRequest.nhom_chuong_trinh_id;
            string chuong_trinh_chu_ky_id = objRequest.chuong_trinh_chu_ky_id;
            string sql = "";
            string sql_chuong_trinh = string.Format("select * from iwkc_sql_create_chart where nhom_chuong_trinh_id = {0}", nhom_chuong_trinh_id);
            DataTable data_sql = common_sql.GetData(sql_chuong_trinh, server, port, database_name);
            string export_doc_config_header_all_id = "";
            if (data_sql.Rows.Count == 0)
            {
                //// không tồn tại định nghĩa trong sql
                return false;
            }
            /// Thực hiện xóa hết tất cả đường dẫn của hình ảnh đổi với bảng phân tích
            string sql_delete = "";
            sql_delete = " delete from iwkc_bang_phan_tich_file_char a ";
            sql_delete += " using iwkc_bang_phan_tich b";
            sql_delete += " WHERE a.bang_phan_tich_id = b.id ";
            sql_delete += string.Format(" AND b.dot_header_id = {0}", dot_header_id);
            common_sql.ExecuteNoneQueryPostgree(sql_delete, server, port, database_name);
            //////////////////////////////////////////////////////////////////////////////////////
            //vẽ chart cho phần định tính của các thông số và cập nhật vào đơn vị cho từng bảng phân tích
            //đang làm đến chổ này bắt đầu thực hiện vẻ char định tính dựa theo cau
            sql_chart_all_thong_so = data_sql.Rows[0]["sql_group_01"].ToString();
            sql_chart_all_thong_so = sql_chart_all_thong_so.Replace("para01", dot_header_id);
            sql_chart_all_thong_so = sql_chart_all_thong_so.Replace("para_ma_dot", code_dot);
            sql_chart_all_thong_so = sql_chart_all_thong_so.Replace("para_ctck", chuong_trinh_chu_ky_id);
            string sql_ = string.Format("select * from dv_export_doc_config_header where name = 'trang_viem_gan_b_c_dinh_tinh'");
            DataTable data_cur = common_sql.GetData(sql_, server, port, database_name);
            if (data_cur.Rows.Count == 0)
            {
                //// không tồn tại định nghĩa trong sql
                return false;
            }
            export_doc_config_header_all_id = data_cur.Rows[0]["id"].ToString();
            //string id_page_report_all_thong_so = "28";
            DirectoryInfo dirApp = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/"));
            string url_app = dirApp.ToString();
            string url_put_file = string.Format(@"{0}ReportData\Chart\{1}", url_app, nam_trien_khai);
            url_put_file = common_function.create_and_check_url_report(url_put_file, code_ctck, code_dot, true);
            //////////////////////////////////////////////////////////////////////////////////////
            //vẽ chart định tính
            viem_gan_bc_ve_chart_dinh_tinh(sql_chart_all_thong_so, server, port, database_name, url_put_file, export_doc_config_header_all_id);

            //////////////////////////////////////////////////////////////////////////////////////
            sql_ = string.Format("select * from dv_export_doc_config_header where name = 'trang_viem_gan_b_c_dinh_luong'");
            data_cur = common_sql.GetData(sql_, server, port, database_name);
            if (data_cur.Rows.Count == 0)
            {
                //// không tồn tại định nghĩa trong sql
                return false;
            }
            export_doc_config_header_all_id = data_cur.Rows[0]["id"].ToString();
            //vẽ chart định lượng shewhart và nồng độ
            sql_chart_kq_shewhart = data_sql.Rows[0]["sql_group_02"].ToString();
            sql_chart_kq_shewhart = sql_chart_kq_shewhart.Replace("para_ct_cky_01", chuong_trinh_chu_ky_id);
            sql_chart_kq_shewhart = sql_chart_kq_shewhart.Replace("para_code_dot", code_dot);
            string sql_so_luong_mau_max = "";
            sql_so_luong_mau_max = " select max(total_mau) total_mau";
            sql_so_luong_mau_max += " from";
            sql_so_luong_mau_max += " (";
            sql_so_luong_mau_max += " select ";
            sql_so_luong_mau_max += " c.dang_ky_tb_header_id";
            sql_so_luong_mau_max += " , a.thong_so_id, count(b.dot_detail_id) total_mau";
            sql_so_luong_mau_max += " from iwkc_dang_ky_tb_mau_detail a";
            sql_so_luong_mau_max += " left join iwkc_dang_ky_tb_mau_header b on a.dang_ky_tb_mau_header_id = b.id";
            sql_so_luong_mau_max += " left join iwkc_bang_phan_tich c on b.bang_phan_tich_id = c.id";
            sql_so_luong_mau_max += " left join iwkc_dang_ky_tb_header d on c.dang_ky_tb_header_id = d.id";
            sql_so_luong_mau_max += " left join iwkc_dot_header e on c.dot_header_id = e.id";
            sql_so_luong_mau_max += " where e.chuong_trinh_chu_ky_id = para_ct_cky_01";
            sql_so_luong_mau_max += " and e.code <= 'para_code_dot'";
            sql_so_luong_mau_max += " group by c.dang_ky_tb_header_id, a.thong_so_id)m";
            sql_so_luong_mau_max = sql_so_luong_mau_max.Replace("para_ct_cky_01", chuong_trinh_chu_ky_id);
            sql_so_luong_mau_max = sql_so_luong_mau_max.Replace("para_code_dot", code_dot);

            viem_gan_bc_ve_chart_shewhart_nong_do(sql_chart_kq_shewhart, server, port, database_name, url_put_file, export_doc_config_header_all_id, sql_so_luong_mau_max);
            /////////////////////
            //vẽ chart định lượng shewhart và nồng độ
            sql_ = string.Format("select * from dv_export_doc_config_header where name = 'trang_vgan_bc_tong_ket_tso'");
            data_cur = common_sql.GetData(sql_, server, port, database_name);
            if (data_cur.Rows.Count == 0)
            {
                //// không tồn tại định nghĩa trong sql
                return false;
            }
            export_doc_config_header_all_id = data_cur.Rows[0]["id"].ToString();
            sql_chart_tong_ket_tso = data_sql.Rows[0]["sql_group_03"].ToString();
            sql_chart_tong_ket_tso = sql_chart_tong_ket_tso.Replace("para01", dot_header_id);
            viem_gan_bc_ve_chart_tket_tso(sql_chart_tong_ket_tso, server, port, database_name, url_put_file, export_doc_config_header_all_id, dot_header_id);
            sql = string.Format("update iwkc_xu_ly_phan_tich a set state = 'chart', state_xu_ly = 'done', note = 'process sucess'" +
                " where a.id = {0}" +
                " "
                , para05);
            common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
            return result;
        }

        public void nuoc_tieu_ve_chart_thong_so_cac_dot(string sql_chart_all_thong_so, string server, int port, string database_name
            , string url_put_file, string export_doc_config_header_all_id)
        {
            string sql_ = "";
            DataTable data_all = common_sql.GetData(sql_chart_all_thong_so, server, port, database_name);
            int i = 0;
            int j = 0;
            int n = data_all.Rows.Count;
            while (i < n)
            {
                SeriesPoint point;
                string[] arr_diem_dv, arr_kq_dvd, arr_gt_andinh;
                string str_diem_dv;
                string file_name;
                string full_name;
                string cur_time = string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now);
                bar_nuoc_tieu_ket_qua_pxn_qua_cac_dot report_all = new bar_nuoc_tieu_ket_qua_pxn_qua_cac_dot();
                XRChart xrchart_all = (XRChart)report_all.FindControl("xrChartMain", true);
                XYDiagram diagram = xrchart_all.Diagram as XYDiagram;
                SecondaryAxisX kq_AxisX = diagram.SecondaryAxesX[0];
                kq_AxisX.CustomLabels.Clear();
                diagram.AxisX.CustomLabels.Clear();
                Series se_tron = xrchart_all.Series["series_tron"];
                Series se_vuong = xrchart_all.Series["series_vuong"];
                se_tron.Points.Clear();
                se_vuong.Points.Clear();
                str_diem_dv = data_all.Rows[i]["arr_diem_dv"].ToString();
                string str_kq_dvd = data_all.Rows[i]["arr_kq_dvd"].ToString();
                string str_gt_andinh = data_all.Rows[i]["arr_gt_andinh"].ToString();
                arr_diem_dv = str_diem_dv.Substring(1, str_diem_dv.Length - 2).Split(',');
                arr_kq_dvd = str_kq_dvd.Substring(1, str_kq_dvd.Length - 2).Split(',');
                str_gt_andinh = str_gt_andinh.Replace("\"", "");
                arr_gt_andinh = str_gt_andinh.Substring(1, str_gt_andinh.Length - 2).Split(',');
                j = 0;
                while (j < arr_diem_dv.Length)
                {
                    point = new SeriesPoint(j, arr_diem_dv[j]);
                    if (arr_kq_dvd[j] != "NULL")
                    {
                        if (Math.Abs(Convert.ToInt32(arr_diem_dv[j])) < 10)
                        {
                            se_tron.Points.Add(point);
                        }
                        else if (Math.Abs(Convert.ToInt32(arr_diem_dv[j])) < 100)
                        {
                            se_vuong.Points.Add(point);
                        }
                        CustomAxisLabel customAxisLabelX = new CustomAxisLabel();
                        customAxisLabelX.AxisValueSerializable = j.ToString();
                        customAxisLabelX.Name = (j + 1).ToString();
                        diagram.AxisX.CustomLabels.Add(customAxisLabelX);
                    }
                    else
                    {
                        CustomAxisLabel customAxisLabelX = new CustomAxisLabel();
                        customAxisLabelX.AxisValueSerializable = j.ToString();
                        customAxisLabelX.Name = "N";
                        diagram.AxisX.CustomLabels.Add(customAxisLabelX);
                    }
                    CustomAxisLabel sdcustomAxisLabelX = new CustomAxisLabel();
                    sdcustomAxisLabelX.AxisValueSerializable = j.ToString();
                    string[] avalue_ad = arr_gt_andinh[j].Split(' ');
                    sdcustomAxisLabelX.Name = avalue_ad[0];
                    kq_AxisX.CustomLabels.Add(sdcustomAxisLabelX);
                    j++;
                }
                string bang_phan_tich_id = data_all.Rows[i]["bang_phan_tich_id"].ToString();
                string thong_so_id = data_all.Rows[i]["thong_so_id"].ToString();
                string dot_detail_id = data_all.Rows[i]["dot_detail_id"].ToString();
                file_name = string.Format(@"nuoc_tieu_{0}_{1}.bmp", cur_time, bang_phan_tich_id);
                full_name = string.Format(@"{0}\{1}", url_put_file, file_name);
                // thực hiện xuất file ra hệ thống
                report_all.CreateDocument();
                report_all.ExportToImage(full_name, System.Drawing.Imaging.ImageFormat.Bmp);
                //#### cập nhật tất cả hình ảnh của phần này
                sql_ = "";
                sql_ += " insert into iwkc_bang_phan_tich_file_char (name, dot_detail_id, bang_phan_tich_id, export_doc_config_header_id, thong_so_id, full_file)";
                sql_ += string.Format("values ('rId9', {0}, {1}, {2}, {3}, '{4}')", dot_detail_id, bang_phan_tich_id, export_doc_config_header_all_id, thong_so_id, full_name);
                common_sql.ExecuteNoneQueryPostgree(sql_, server, port, database_name);
                i++;
            }
            return ;
        }

        public void dinh_nhom_mau_attm_ve_chart_diem_qua_cac_dot(string sql_chart_all_thong_so, string code_dot
            , string server, int port, string database_name
            , string url_put_file, string export_doc_config_header_all_id)
        {
            string sql_ = "";
            DataTable data_all = common_sql.GetData(sql_chart_all_thong_so, server, port, database_name);
            int i = 0;
            int j = 0;
            int n = data_all.Rows.Count;
            string file_name;
            string full_name;
            string thong_so_id;
            string dot_detail_id;
            while (i < n)
            {
                string dang_ky_tb_header_id = data_all.Rows[i]["dang_ky_tb_header_id"].ToString();
                thong_so_id = data_all.Rows[i]["thong_so_id"].ToString();
                j = i;
                bool cont = true;
                SeriesPoint point;
                bar_an_toan_truyenmau_pxn_qua_cac_dot report_all = new bar_an_toan_truyenmau_pxn_qua_cac_dot();
                XRChart xrchart_all = (XRChart)report_all.FindControl("xrChartMain", true);
                XYDiagram diagram = xrchart_all.Diagram as XYDiagram;
                //SecondaryAxisX kq_AxisX = diagram.SecondaryAxesX[0];
                //kq_AxisX.CustomLabels.Clear();
                diagram.AxisX.CustomLabels.Clear();
                Series se_tron = xrchart_all.Series["series_tron"];
                Series se_vuong = xrchart_all.Series["series_vuong"];
                se_tron.Points.Clear();
                se_vuong.Points.Clear();
                int gt_x = 1;
                string bang_phan_tich_id = data_all.Rows[j]["bang_phan_tich_id"].ToString();
                dot_detail_id = data_all.Rows[j]["dot_detail_id"].ToString();
                while (j < n && cont)
                {

                    string dang_ky_tb_header_id_cur = data_all.Rows[j]["dang_ky_tb_header_id"].ToString();
                    string thong_so_id_cur = data_all.Rows[j]["thong_so_id"].ToString();
                    if (dang_ky_tb_header_id_cur == dang_ky_tb_header_id && thong_so_id_cur == thong_so_id)
                    {
                        string diem_dv = "100";
                        if (data_all.Rows[j]["diem_dv"] != System.DBNull.Value)
                        {
                            diem_dv = data_all.Rows[j]["diem_dv"].ToString();
                        }
                        point = new SeriesPoint(gt_x, diem_dv);
                        CustomAxisLabel customAxisLabelX = new CustomAxisLabel();
                        customAxisLabelX.AxisValueSerializable = gt_x.ToString();
                        customAxisLabelX.Name = string.Format("({0})", gt_x);
                        diagram.AxisX.CustomLabels.Add(customAxisLabelX);
                        if (Math.Abs(Convert.ToInt32(diem_dv)) < 10)
                        {
                            se_tron.Points.Add(point);
                        }
                        else if (Math.Abs(Convert.ToInt32(diem_dv)) > 10)
                        {
                            se_vuong.Points.Add(point);
                        }
                        string ma_dot = data_all.Rows[j]["ma_dot"].ToString();
                        if (ma_dot == code_dot)
                        {
                            bang_phan_tich_id = data_all.Rows[j]["bang_phan_tich_id"].ToString();
                            dot_detail_id = data_all.Rows[j]["dot_detail_id"].ToString();
                        }
                        j = j + 1;
                        gt_x = gt_x + 1;
                    }
                    else
                    {
                        cont = false;
                    }
                }
                if (bang_phan_tich_id == "229238" && thong_so_id == "451")
                {
                    int aa = 0;
                }
                string cur_time = string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now);
                file_name = string.Format(@"dnm_attm_poin_all_dot_{0}_pt_{1}_ts_{2}.bmp", cur_time, bang_phan_tich_id, thong_so_id);
                full_name = string.Format(@"{0}\{1}", url_put_file, file_name);
                // thực hiện xuất file ra hệ thống
                report_all.CreateDocument();
                report_all.ExportToImage(full_name, System.Drawing.Imaging.ImageFormat.Bmp);
                //#### cập nhật tất cả hình ảnh của phần này
                sql_ = "";
                sql_ += " insert into iwkc_bang_phan_tich_file_char (name, dot_detail_id, bang_phan_tich_id, export_doc_config_header_id, thong_so_id, full_file)";
                sql_ += string.Format("values ('rId8', null, {1}, {2}, {3}, '{4}')", dot_detail_id, bang_phan_tich_id, export_doc_config_header_all_id, thong_so_id, full_name);
                common_sql.ExecuteNoneQueryPostgree(sql_, server, port, database_name);
                i = j;
            }
            return;
        }

        public void nuoc_tieu_ve_chart_ket_qua_tong_ket(string sql_chart_kq_chung, string server, int port, string database_name
            , string url_put_file, string export_doc_config_header_all_id)
        {
            DataTable data_all = common_sql.GetData(sql_chart_kq_chung, server, port, database_name);
            int i = 0;
            int j = 0;
            int n = data_all.Rows.Count;
            while (i < n)
            {
                SeriesPoint point;
                string file_name;
                string full_name;
                string cur_time = string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now);
                bar_nuoc_tieu_kq_chung report_all = new bar_nuoc_tieu_kq_chung();
                XRChart xrchart_all = (XRChart)report_all.FindControl("xrChartMain", true);
                XYDiagram diagram = xrchart_all.Diagram as XYDiagram;
                diagram.AxisX.CustomLabels.Clear();
                Series se_all = xrchart_all.Series["all"];
                Series se_dvd = xrchart_all.Series["dvd"];
                Series se_dvd_pp = xrchart_all.Series["dvd_pp"];
                Series se_kq_dv = xrchart_all.Series["series_kq_dv"];
                se_all.Points.Clear();
                se_dvd.Points.Clear();
                se_dvd_pp.Points.Clear();
                se_kq_dv.Points.Clear();
                string all_muc_val_l1 = data_all.Rows[i]["all_muc_val_l1"].ToString();
                string all_muc_val_l2 = data_all.Rows[i]["all_muc_val_l2"].ToString();
                string all_muc_val_l3 = data_all.Rows[i]["all_muc_val_l3"].ToString();
                int real_muc_all = 0, real_muc_dvd = 0, real_muc_dvd_pp = 0;
                string slist_kq_dvd = data_all.Rows[i]["list_kq_dvd"].ToString();
                string[] alist_kq_dvd = slist_kq_dvd.Substring(1, slist_kq_dvd.Length - 2).Split(',');
                for (j = 1; j<= 9; j++)
                {
                    CustomAxisLabel customAxisLabelX = new CustomAxisLabel();
                    customAxisLabelX.AxisValueSerializable = j.ToString();
                    customAxisLabelX.Name = string.Format("({0})", j);
                    diagram.AxisX.CustomLabels.Add(customAxisLabelX);
                }
                SecondaryAxisX kq_AxisX = diagram.SecondaryAxesX[0];
                kq_AxisX.CustomLabels.Clear();
                /// Vẽ giá trị mức 1
                j = 1;
                int k = 0;
                string sval_level_kq = data_all.Rows[i]["val_level_kq"].ToString();
                int val_level_kq;
                if (sval_level_kq == "NULL" || sval_level_kq == "")
                {
                    val_level_kq = -1;
                }
                else
                    val_level_kq = Convert.ToInt32(sval_level_kq);
                while (j <= 9)
                {
                    int value_all = Convert.ToInt32(data_all.Rows[i][string.Format("dvd_{0}", j)].ToString());
                    real_muc_all = value_all - Convert.ToInt32(data_all.Rows[i][string.Format("dvd_{0}", j)].ToString());
                    real_muc_dvd = Convert.ToInt32(data_all.Rows[i][string.Format("dvd_{0}", j)].ToString()) - Convert.ToInt32(data_all.Rows[i][string.Format("dvd_pp_{0}", j)].ToString());
                    real_muc_dvd_pp = Convert.ToInt32(data_all.Rows[i][string.Format("dvd_pp_{0}", j)].ToString());
                    if (Convert.ToInt32(data_all.Rows[i][string.Format("all_{0}", j)].ToString()) > 0)
                    {
                        point = new SeriesPoint(j, real_muc_dvd_pp);
                        se_dvd_pp.Points.Add(point);
                        point = new SeriesPoint(j, real_muc_dvd);
                        se_dvd.Points.Add(point);
                        //point = new SeriesPoint(j, real_muc_all);
                        //se_all.Points.Add(point);
                    }
                    if (val_level_kq == j)
                    {
                        int val_cur = Convert.ToInt32(value_all * 0.1);
                        if (val_cur > 10)
                        {
                            val_cur = 4;
                        }
                        else if (val_cur <= 10 && val_cur >= 5) 
                        {
                            val_cur = 2;
                        }
                        else
                            val_cur = 1;
                        point = new SeriesPoint(j, value_all + val_cur);
                        se_kq_dv.Points.Add(point);
                    }
                    /// vẽ các lable cho các giá trị
                    if (all_muc_val_l3[j-1] == '1')
                    {
                        CustomAxisLabel customAxisLabelX = new CustomAxisLabel();
                        customAxisLabelX.AxisValueSerializable = j.ToString();
                        customAxisLabelX.Name = string.Format("{0}", alist_kq_dvd[k]);
                        kq_AxisX.CustomLabels.Add(customAxisLabelX);
                        k++;
                    }
                    j++;
                }
                string bang_phan_tich_id = data_all.Rows[i]["bang_phan_tich_id"].ToString();
                string thong_so_id = data_all.Rows[i]["thong_so_id"].ToString();
                string dot_detail_id = data_all.Rows[i]["dot_detail_id"].ToString();
                if (bang_phan_tich_id == "198096" && thong_so_id == "299")
                {
                    int khung_qua = 0;
                }

                file_name = string.Format(@"nuoc_tieu_{0}_{1}_{2}.bmp", cur_time, bang_phan_tich_id, thong_so_id);
                full_name = string.Format(@"{0}\{1}", url_put_file, file_name);
                // thực hiện xuất file ra hệ thống
                report_all.CreateDocument();
                report_all.ExportToImage(full_name, System.Drawing.Imaging.ImageFormat.Bmp);
                //#### cập nhật tất cả hình ảnh của phần này
                string sql_ = "";
                sql_ += " insert into iwkc_bang_phan_tich_file_char (name, dot_detail_id, bang_phan_tich_id, export_doc_config_header_id, thong_so_id, full_file)";
                sql_ += string.Format("values ('rId8', {0}, {1}, {2}, {3}, '{4}')", dot_detail_id, bang_phan_tich_id, export_doc_config_header_all_id, thong_so_id, full_name);
                common_sql.ExecuteNoneQueryPostgree(sql_, server, port, database_name);
                i++;
            }          
            return;
        }

        public void viem_gan_bc_ve_chart_dinh_tinh(string sql_chart_kq_chung, string server, int port, string database_name
            , string url_put_file, string export_doc_config_header_all_id)
        {
            DataTable data_all = common_sql.GetData(sql_chart_kq_chung, server, port, database_name);
            int i = 0;
            int j = 0;
            int n = data_all.Rows.Count;
            while (i < n)
            {
                SeriesPoint point;
                string file_name;
                string full_name;
                string cur_time = string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now);
                bar_viem_gan_bc_dinh_tinh report_all = new bar_viem_gan_bc_dinh_tinh();
                XRChart xrchart_all = (XRChart)report_all.FindControl("xrChartMain", true);
                XYDiagram diagram = xrchart_all.Diagram as XYDiagram;
                Series se_cap_all = xrchart_all.Series["cap_all"];
                Series se_cap_pp = xrchart_all.Series["cap_pp"];
                Series se_kq_dv = xrchart_all.Series["series_kq_dv"];
                se_cap_all.Points.Clear();
                se_cap_pp.Points.Clear();
                se_kq_dv.Points.Clear();
                ///// Vẽ cho trường hợp các giá trị của các cấp
                int value_all = 0, real_muc_all = 0, value_pp = 0, val_cur = 0;
                int value_no = 0, value_in = 0, value_re = 0, value_max = 0;
                //// vẽ point Non-Reactive
                value_all = Convert.ToInt32(data_all.Rows[i][string.Format("d12", j)].ToString());
                value_no = value_all;
                value_max = value_all;
                value_pp = Convert.ToInt32(data_all.Rows[i][string.Format("d22", j)].ToString());
                real_muc_all = value_all - value_pp;
                point = new SeriesPoint(1, value_pp);
                se_cap_pp.Points.Add(point);
                point = new SeriesPoint(1, real_muc_all);
                se_cap_all.Points.Add(point);
                //// vẽ point Inconclusive
                value_all = Convert.ToInt32(data_all.Rows[i][string.Format("d13", j)].ToString());
                value_in = value_all;
                if (value_max < value_all)
                    value_max = value_all;
                value_pp = Convert.ToInt32(data_all.Rows[i][string.Format("d23", j)].ToString());
                real_muc_all = value_all - value_pp;
                point = new SeriesPoint(2, value_pp);
                se_cap_pp.Points.Add(point);
                point = new SeriesPoint(2, real_muc_all);
                se_cap_all.Points.Add(point);
                //// vẽ point Reactive
                value_all = Convert.ToInt32(data_all.Rows[i][string.Format("d14", j)].ToString());
                value_re = value_all;
                if (value_max < value_all)
                    value_max = value_all;
                value_pp = Convert.ToInt32(data_all.Rows[i][string.Format("d24", j)].ToString());
                real_muc_all = value_all - value_pp;
                point = new SeriesPoint(3, value_pp);
                se_cap_pp.Points.Add(point);
                point = new SeriesPoint(3, real_muc_all);
                se_cap_all.Points.Add(point);
                string phuong_phap_id = data_all.Rows[i]["phuong_phap_id"].ToString();
                string thong_so_id = data_all.Rows[i]["thong_so_id"].ToString();
                string dot_detail_id = data_all.Rows[i]["dot_detail_id"].ToString();
                // add  thêm giá trị của đơn vị trường hợp Non-Reactive
                val_cur = lay_gia_tri_cong_bien_do(value_max);
                point = new SeriesPoint(1, value_no + val_cur);
                se_kq_dv.Points.Add(point);
                // thực hiện xuất file ra Non-Reactive hệ thống
                file_name = string.Format(@"viem_gan_dinh_tinh_no_{0}_{1}_{2}.bmp", cur_time, thong_so_id, phuong_phap_id);
                full_name = string.Format(@"{0}\{1}", url_put_file, file_name);
                report_all.CreateDocument();
                report_all.ExportToImage(full_name, System.Drawing.Imaging.ImageFormat.Bmp);
                //#### cập nhật tất cả hình ảnh của phần này
                string sql_ = "";
                sql_ += " insert into iwkc_bang_phan_tich_file_char (name, dot_detail_id, bang_phan_tich_id, export_doc_config_header_id, thong_so_id, full_file)";
                sql_ += string.Format(" select 'rId8' as name, b.dot_detail_id, b.bang_phan_tich_id, {0} export_doc_config_header_id, a.thong_so_id, '{1}' full_file", export_doc_config_header_all_id, full_name);
                sql_ += " from iwkc_dang_ky_tb_mau_detail a";
                sql_ += " left join iwkc_dang_ky_tb_mau_header b on a.dang_ky_tb_mau_header_id = b.id";
                sql_ += " left join iwkc_thong_so_ket_luan c on a.thong_so_ket_luan_id = c.id";
                sql_ += string.Format(" where b.dot_detail_id = {0}", dot_detail_id);
                sql_ += string.Format(" and a.thong_so_id = {0}", thong_so_id);
                sql_ += string.Format(" and a.phuong_phap_id = {0}", phuong_phap_id);
                sql_ += " and c.code = 'no'";
                common_sql.ExecuteNoneQueryPostgree(sql_, server, port, database_name);
                // add  thêm giá trị của đơn vị trường hợp Inconclusive
                se_kq_dv.Points.Clear();
                val_cur = lay_gia_tri_cong_bien_do(value_max);
                point = new SeriesPoint(2, value_in + val_cur);
                se_kq_dv.Points.Add(point);
                // thực hiện xuất file ra Inconclusive hệ thống
                file_name = string.Format(@"viem_gan_dinh_tinh_in_{0}_{1}_{2}.bmp", cur_time, thong_so_id, phuong_phap_id);
                full_name = string.Format(@"{0}\{1}", url_put_file, file_name);
                report_all.CreateDocument();
                report_all.ExportToImage(full_name, System.Drawing.Imaging.ImageFormat.Bmp);
                //#### cập nhật tất cả hình ảnh của phần này
                sql_ = "";
                sql_ += " insert into iwkc_bang_phan_tich_file_char (name, dot_detail_id, bang_phan_tich_id, export_doc_config_header_id, thong_so_id, full_file)";
                sql_ += string.Format(" select 'rId8' as name, b.dot_detail_id, b.bang_phan_tich_id, {0} export_doc_config_header_id, a.thong_so_id, '{1}' full_file", export_doc_config_header_all_id, full_name);
                sql_ += " from iwkc_dang_ky_tb_mau_detail a";
                sql_ += " left join iwkc_dang_ky_tb_mau_header b on a.dang_ky_tb_mau_header_id = b.id";
                sql_ += " left join iwkc_thong_so_ket_luan c on a.thong_so_ket_luan_id = c.id";
                sql_ += string.Format(" where b.dot_detail_id = {0}", dot_detail_id);
                sql_ += string.Format(" and a.thong_so_id = {0}", thong_so_id);
                sql_ += string.Format(" and a.phuong_phap_id = {0}", phuong_phap_id);
                sql_ += " and c.code = 'in'";
                common_sql.ExecuteNoneQueryPostgree(sql_, server, port, database_name);
                // add  thêm giá trị của đơn vị trường hợp Reactive
                se_kq_dv.Points.Clear();
                val_cur = lay_gia_tri_cong_bien_do(value_max);
                point = new SeriesPoint(3, value_re + val_cur);
                se_kq_dv.Points.Add(point);
                // thực hiện xuất file ra Reactive hệ thống
                file_name = string.Format(@"viem_gan_dinh_tinh_re_{0}_{1}_{2}.bmp", cur_time, thong_so_id, phuong_phap_id);
                full_name = string.Format(@"{0}\{1}", url_put_file, file_name);
                report_all.CreateDocument();
                report_all.ExportToImage(full_name, System.Drawing.Imaging.ImageFormat.Bmp);
                //#### cập nhật tất cả hình ảnh của phần này
                sql_ = "";
                sql_ += " insert into iwkc_bang_phan_tich_file_char (name, dot_detail_id, bang_phan_tich_id, export_doc_config_header_id, thong_so_id, full_file)";
                sql_ += string.Format(" select 'rId8' as name, b.dot_detail_id, b.bang_phan_tich_id, {0} export_doc_config_header_id, a.thong_so_id, '{1}' full_file", export_doc_config_header_all_id, full_name);
                sql_ += " from iwkc_dang_ky_tb_mau_detail a";
                sql_ += " left join iwkc_dang_ky_tb_mau_header b on a.dang_ky_tb_mau_header_id = b.id";
                sql_ += " left join iwkc_thong_so_ket_luan c on a.thong_so_ket_luan_id = c.id";
                sql_ += string.Format(" where b.dot_detail_id = {0}", dot_detail_id);
                sql_ += string.Format(" and a.thong_so_id = {0}", thong_so_id);
                sql_ += string.Format(" and a.phuong_phap_id = {0}", phuong_phap_id);
                sql_ += " and c.code = 're'";
                common_sql.ExecuteNoneQueryPostgree(sql_, server, port, database_name);
                i++;
            }
            return;
        }

        public void viem_gan_bc_ve_chart_tket_tso(string sql_chart, string server, int port, string database_name
    , string url_put_file, string export_doc_config_header_all_id, string dot_header_id)
        {
            DataTable data_all = common_sql.GetData(sql_chart, server, port, database_name);
            int i = 0;
            int j = 0;
            int n = data_all.Rows.Count;
            SeriesPoint point;
            bar_viem_gan_bc_tket_tso report_all = new bar_viem_gan_bc_tket_tso();
            XRChart xrchart_all = (XRChart)report_all.FindControl("xrChartMain", true);
            XYDiagram diagram = xrchart_all.Diagram as XYDiagram;
            diagram.AxisX.CustomLabels.Clear();
            Series tso_dat = xrchart_all.Series["tso_dat"];
            Series tso_ko_dat = xrchart_all.Series["tso_ko_dat"];
            Series se_kq_dv = xrchart_all.Series["series_kq_dv"];
            tso_dat.Points.Clear();
            tso_ko_dat.Points.Clear();
            se_kq_dv.Points.Clear();
            while (i < n)
            {
                //// vẽ point cho các cấp
                /// 1: tương ứng với thông số Anti-HBs; 2 tương ứng với thông số Anti-HCV, 2: tương ướng với thông số Hbg
                int value_tso_ko_dat = 0, value_tso_dat = 0; 
                value_tso_ko_dat = Convert.ToInt32(data_all.Rows[i]["tso_ko_dat"].ToString());
                value_tso_dat = Convert.ToInt32(data_all.Rows[i]["tso_dat"].ToString());
                point = new SeriesPoint(i + 1, value_tso_ko_dat);
                tso_ko_dat.Points.Add(point);
                point = new SeriesPoint(i + 1, value_tso_dat);
                tso_dat.Points.Add(point);
                CustomAxisLabel customAxisLabelX = new CustomAxisLabel();
                customAxisLabelX.AxisValueSerializable = (i + 1).ToString();
                customAxisLabelX.Name = data_all.Rows[i]["name"].ToString();
                diagram.AxisX.CustomLabels.Add(customAxisLabelX);
                i++;
            }
            // thực hiện xuất file ra Non-Reactive hệ thống
            string file_name;
            string full_name;
            string cur_time = string.Format("{0:yyyyMMdd_HHmmssfff}", DateTime.Now);
            file_name = string.Format(@"viem_gan_tong_ket_thong_so_{0}.bmp", cur_time);
            full_name = string.Format(@"{0}\{1}", url_put_file, file_name);
            report_all.CreateDocument();
            report_all.ExportToImage(full_name, System.Drawing.Imaging.ImageFormat.Bmp);
            //#### cập nhật tất cả hình ảnh của phần này
            string sql_ = "";
            sql_ += " insert into iwkc_bang_phan_tich_file_char (name, dot_detail_id, bang_phan_tich_id, export_doc_config_header_id, full_file)";
            sql_ += string.Format(" select distinct 'rId8' as name, b.dot_detail_id, b.bang_phan_tich_id, {0} export_doc_config_header_id, '{1}' full_file", export_doc_config_header_all_id, full_name);
            sql_ += " from iwkc_dang_ky_tb_mau_detail a";
            sql_ += " left join iwkc_dang_ky_tb_mau_header b on a.dang_ky_tb_mau_header_id = b.id";
            sql_ += " left join iwkc_dot_detail d on b.dot_detail_id = d.id";
            sql_ += string.Format(" where d.dot_header_id = {0}", dot_header_id);
            common_sql.ExecuteNoneQueryPostgree(sql_, server, port, database_name);

            return;
        }

        public void viem_gan_bc_ve_chart_shewhart_nong_do(string sql_chart_all_thong_so, string server, int port, string database_name
    , string url_put_file, string export_doc_config_header_all_id, string sql_so_luong_mau_max)
        {
            string sql_ = "";
            DataTable data_all = common_sql.GetData(sql_chart_all_thong_so, server, port, database_name);
            DataTable data_mau_max = common_sql.GetData(sql_so_luong_mau_max, server, port, database_name);
            double max_shewhart = 15;
            if (data_mau_max.Rows.Count > 0)
            {
                max_shewhart = Convert.ToDouble(data_mau_max.Rows[0]["total_mau"]);
            }
            if (max_shewhart < 15)
                max_shewhart = 15;
            double vt_bdau = 0;
            if (max_shewhart > 18)
                vt_bdau = max_shewhart - 18;
                max_shewhart = 18;
            int i = 0;
            int j = 0;
            int n = data_all.Rows.Count;
            ///vẽ chart shewhart
            while (i < n)
            {
                SeriesPoint point;
                string[] arr_bang_phan_tich_id, arr_ten_mau, arr_z_score, arr_gt_an_dinh, arr_dot_detail_id, arr_ket_qua_dvd_chuan;
                string str_bang_phan_tich_id, str_ten_mau, str_z_score, str_gt_an_dinh, str_dot_detail_id, str_ket_qua_dvd_chuan;
                string file_name;
                string full_name;
                string cur_time = string.Format("{0:yyyyMMddHH_mmssfff}", DateTime.Now);
                bar_viem_gan_bc_shewhart report_all = new bar_viem_gan_bc_shewhart();
                XRChart xrchart_all = (XRChart)report_all.FindControl("xrChartMain", true);
                XYDiagram diagram = xrchart_all.Diagram as XYDiagram;
                SecondaryAxisX kq_AxisX = diagram.SecondaryAxesX[0];
                kq_AxisX.CustomLabels.Clear();
                diagram.AxisX.CustomLabels.Clear();
                diagram.AxisX.VisualRange.MinValue = vt_bdau - 0.5;
                diagram.AxisX.WholeRange.MinValue = vt_bdau - 0.5;
                diagram.AxisX.VisualRange.MaxValue = vt_bdau + max_shewhart + 0.5;
                diagram.AxisX.WholeRange.MaxValue = vt_bdau + max_shewhart + 0.5;
                kq_AxisX.VisualRange.MinValue = vt_bdau - 0.5;
                kq_AxisX.WholeRange.MinValue = vt_bdau - 0.5;
                kq_AxisX.VisualRange.MaxValue = vt_bdau + max_shewhart + 0.5;
                kq_AxisX.WholeRange.MaxValue = vt_bdau + max_shewhart + 0.5;
                Series se_tron = xrchart_all.Series["series_tron"];
                Series series_line_zscore = xrchart_all.Series["series_line_zscore"];
                Series se_vuong = xrchart_all.Series["series_vuong"];
                series_line_zscore.Points.Clear();
                se_vuong.Points.Clear();
                se_tron.Points.Clear();
                str_bang_phan_tich_id = data_all.Rows[i]["arr_bang_phan_tich_id"].ToString();
                str_ten_mau = data_all.Rows[i]["arr_ten_mau"].ToString();
                str_z_score = data_all.Rows[i]["arr_z_score"].ToString();
                str_gt_an_dinh = data_all.Rows[i]["arr_gt_an_dinh"].ToString();
                str_dot_detail_id = data_all.Rows[i]["arr_dot_detail_id"].ToString();
                str_ket_qua_dvd_chuan = data_all.Rows[i]["arr_ket_qua_dvd_chuan"].ToString();
                
                arr_bang_phan_tich_id = str_bang_phan_tich_id.Substring(1, str_bang_phan_tich_id.Length - 2).Split(',');
                arr_ten_mau = str_ten_mau.Substring(1, str_ten_mau.Length - 2).Split(',');
                arr_z_score = str_z_score.Substring(1, str_z_score.Length - 2).Split(',');
                arr_gt_an_dinh = str_gt_an_dinh.Substring(1, str_gt_an_dinh.Length - 2).Split(',');
                arr_dot_detail_id = str_dot_detail_id.Substring(1, str_dot_detail_id.Length - 2).Split(',');
                arr_ket_qua_dvd_chuan = str_ket_qua_dvd_chuan.Substring(1, str_ket_qua_dvd_chuan.Length - 2).Split(',');
                j = 0;
                while (j < arr_z_score.Length)
                {
                    if (arr_z_score[j] != "NULL" && arr_ket_qua_dvd_chuan[j] != "0" && arr_ket_qua_dvd_chuan[j] != "0.00")
                    {
                        point = new SeriesPoint(j, arr_z_score[j]);
                        if (Math.Abs(Convert.ToDouble(arr_z_score[j])) < 3)
                        {
                            se_tron.Points.Add(point);
                        }
                        else 
                        {
                            if (Convert.ToDouble(arr_z_score[j]) >= 3)
                                point = new SeriesPoint(j, 3);
                            else
                                point = new SeriesPoint(j, -3);
                            se_vuong.Points.Add(point);
                        }
                        series_line_zscore.Points.Add(point);
                        //// chỉ vẻ khi có kết quả zscore
                        CustomAxisLabel sdcustomAxisLabelX = new CustomAxisLabel();
                        sdcustomAxisLabelX.AxisValue = j;
                        string[] avalue_ad = arr_gt_an_dinh[j].Split(' ');
                        sdcustomAxisLabelX.Name = Math.Round(Convert.ToDouble(avalue_ad[0]),3).ToString();
                        kq_AxisX.CustomLabels.Add(sdcustomAxisLabelX);
                    }
                    else
                    {
                        // không thực hiện vẽ gì hết trên đường thằng
                        //CustomAxisLabel customAxisLabelX = new CustomAxisLabel();
                        //customAxisLabelX.AxisValueSerializable = j.ToString();
                        //customAxisLabelX.Name = "N";
                        //diagram.AxisX.CustomLabels.Add(customAxisLabelX);
                    }
                    CustomAxisLabel customAxisLabelX = new CustomAxisLabel();
                    customAxisLabelX.AxisValue = j;
                    customAxisLabelX.Name = arr_ten_mau[j].ToString();
                    diagram.AxisX.CustomLabels.Add(customAxisLabelX);

                    j++;
                }
                string bang_phan_tich_id = arr_bang_phan_tich_id[0].ToString().Split('~')[0];
                string thong_so_id = data_all.Rows[i]["thong_so_id"].ToString();
                string dot_detail_id = arr_dot_detail_id[0].ToString();
                file_name = string.Format(@"viem_gan_bc_dluong_shewhart_{0}_{1}.bmp", cur_time, bang_phan_tich_id);
                full_name = string.Format(@"{0}\{1}", url_put_file, file_name);
                // thực hiện xuất file ra hệ thống
                report_all.CreateDocument();
                report_all.ExportToImage(full_name, System.Drawing.Imaging.ImageFormat.Bmp);
                //#### cập nhật tất cả hình ảnh của phần này
                sql_ = "";
                sql_ += " insert into iwkc_bang_phan_tich_file_char (name, dot_detail_id, bang_phan_tich_id, export_doc_config_header_id, thong_so_id, full_file)";
                sql_ += string.Format("values ('rId8', {0}, {1}, {2}, {3}, '{4}')", dot_detail_id, bang_phan_tich_id, export_doc_config_header_all_id, thong_so_id, full_name);
                common_sql.ExecuteNoneQueryPostgree(sql_, server, port, database_name);
                i++;
            }
            ///vẽ chart nồng độ
            i = 0;
            j = 0;
            while (i < n)
            {
                SeriesPoint point;
                string[] arr_bang_phan_tich_id, arr_ten_mau, arr_z_score, arr_gt_an_dinh, arr_dot_detail_id, arr_ket_qua_dvd_chuan;
                string str_bang_phan_tich_id, str_ten_mau, str_z_score, str_gt_an_dinh, str_dot_detail_id, str_ket_qua_dvd_chuan;
                string file_name;
                string full_name;
                string cur_time = string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now);
                bar_viem_gan_bc_nong_do report_all = new bar_viem_gan_bc_nong_do();
                XRChart xrchart_all = (XRChart)report_all.FindControl("xrChartMain", true);
                XYDiagram diagram = xrchart_all.Diagram as XYDiagram;
                SecondaryAxisX kq_AxisX = diagram.SecondaryAxesX[0];
                kq_AxisX.CustomLabels.Clear();
                diagram.AxisX.CustomLabels.Clear();
                Series se_tron = xrchart_all.Series["series_tron"];
                Series se_vuong = xrchart_all.Series["series_vuong"];
                se_vuong.Points.Clear();
                se_tron.Points.Clear();
                str_bang_phan_tich_id = data_all.Rows[i]["arr_bang_phan_tich_id"].ToString();
                str_ten_mau = data_all.Rows[i]["arr_ten_mau"].ToString();
                str_z_score = data_all.Rows[i]["arr_z_score"].ToString();
                str_gt_an_dinh = data_all.Rows[i]["arr_gt_an_dinh"].ToString();
                str_dot_detail_id = data_all.Rows[i]["arr_dot_detail_id"].ToString();
                str_ket_qua_dvd_chuan = data_all.Rows[i]["arr_ket_qua_dvd_chuan"].ToString();

                arr_bang_phan_tich_id = str_bang_phan_tich_id.Substring(1, str_bang_phan_tich_id.Length - 2).Split(',');
                arr_ten_mau = str_ten_mau.Substring(1, str_ten_mau.Length - 2).Split(',');
                arr_z_score = str_z_score.Substring(1, str_z_score.Length - 2).Split(',');
                arr_gt_an_dinh = str_gt_an_dinh.Substring(1, str_gt_an_dinh.Length - 2).Split(',');
                arr_dot_detail_id = str_dot_detail_id.Substring(1, str_dot_detail_id.Length - 2).Split(',');
                arr_ket_qua_dvd_chuan = str_ket_qua_dvd_chuan.Substring(1, str_ket_qua_dvd_chuan.Length - 2).Split(',');
                j = 0;
                double max_nong_do = 10;
                while (j < arr_z_score.Length)
                {
                    if (arr_z_score[j] != "NULL" && arr_ket_qua_dvd_chuan[j] != "0" && arr_ket_qua_dvd_chuan[j] != "0.00")
                    {
                        double gt_ad_cur = Convert.ToDouble(arr_gt_an_dinh[j]);
                        if (gt_ad_cur > max_nong_do) max_nong_do = gt_ad_cur;
                        if (Math.Abs(Convert.ToDouble(arr_z_score[j])) < 3)
                        {
                            point = new SeriesPoint(gt_ad_cur, Convert.ToDouble(arr_z_score[j]));
                            se_tron.Points.Add(point);
                        }
                        else
                        {
                            double zscore_over = 3;
                            if (Convert.ToDouble(arr_z_score[j]) > 3)
                                zscore_over = 3;
                            else
                                zscore_over = -3;
                            point = new SeriesPoint(gt_ad_cur, zscore_over);
                            se_vuong.Points.Add(point);
                        }
                    }
                    else
                    {
                        // không thực hiện vẽ gì hết trên đường thằng
                        //CustomAxisLabel customAxisLabelX = new CustomAxisLabel();
                        //customAxisLabelX.AxisValueSerializable = j.ToString();
                        //customAxisLabelX.Name = "N";
                        //diagram.AxisX.CustomLabels.Add(customAxisLabelX);
                    }
                    //CustomAxisLabel customAxisLabelX = new CustomAxisLabel();
                    //customAxisLabelX.AxisValueSerializable = j.ToString();
                    //customAxisLabelX.Name = arr_ten_mau[j + 1].ToString();
                    //diagram.AxisX.CustomLabels.Add(customAxisLabelX);

                    //CustomAxisLabel sdcustomAxisLabelX = new CustomAxisLabel();
                    //sdcustomAxisLabelX.AxisValueSerializable = j.ToString();
                    //string[] avalue_ad = arr_gt_an_dinh[j].Split(' ');
                    //sdcustomAxisLabelX.Name = avalue_ad[0];
                    //kq_AxisX.CustomLabels.Add(sdcustomAxisLabelX);
                    j++;
                }
                max_nong_do = max_nong_do * (1.1);
                diagram.AxisX.VisualRange.MinValue = 0;
                diagram.AxisX.WholeRange.MinValue = 0;
                diagram.AxisX.VisualRange.MaxValue = max_nong_do;
                diagram.AxisX.WholeRange.MaxValue = max_nong_do;
                double value_1_range = Math.Round((max_nong_do / 1.08) / 10, 1);
                /// vẽ lại vùng nồng độ
                double value_cur = value_1_range;
                for (int i1 = 0; i1 <= 9; i1++)
                {
                    CustomAxisLabel customAxisLabelX = new CustomAxisLabel();
                    customAxisLabelX.AxisValueSerializable = value_cur.ToString();
                    customAxisLabelX.Name = value_cur.ToString();
                    diagram.AxisX.CustomLabels.Add(customAxisLabelX);
                    value_cur = value_cur + value_1_range;
                }
                ///// set lại các vùng chạy theo max nồng độ
                Series series_area_2_3 = xrchart_all.Series["series_area_2_3"];
                series_area_2_3.Points.Clear();
                series_area_2_3.Points.Add(new SeriesPoint(-0.5, 2, 3.2));
                series_area_2_3.Points.Add(new SeriesPoint(max_nong_do, 2, 3.2));
                Series series_area_am_2_3 = xrchart_all.Series["series_area_am_2_3"];
                series_area_am_2_3.Points.Clear();
                series_area_am_2_3.Points.Add(new SeriesPoint(-0.5, -2, -3.2));
                series_area_am_2_3.Points.Add(new SeriesPoint(max_nong_do, -2, -3.2));
                Series series_area_1_2 = xrchart_all.Series["series_area_1_2"];
                series_area_1_2.Points.Clear();
                series_area_1_2.Points.Add(new SeriesPoint(-0.5, 1, 2));
                series_area_1_2.Points.Add(new SeriesPoint(max_nong_do, 1, 2));
                Series series_area_am_1_2 = xrchart_all.Series["series_area_am_1_2"];
                series_area_am_1_2.Points.Clear();
                series_area_am_1_2.Points.Add(new SeriesPoint(-0.5, -1, -2));
                series_area_am_1_2.Points.Add(new SeriesPoint(max_nong_do, -1, -2));
                Series series_duong_2 = xrchart_all.Series["series_duong_2"];
                series_duong_2.Points.Clear();
                Series series_0 = xrchart_all.Series["series_0"];
                series_0.Points.Clear();
                Series series_am_2 = xrchart_all.Series["series_am_2"];
                series_am_2.Points.Clear();
                Series series_duong_3 = xrchart_all.Series["series_duong_3"];
                series_duong_3.Points.Clear();
                //series_duong_3.Points.Add(new SeriesPoint(-0.5, 3));
                //series_duong_3.Points.Add(new SeriesPoint(max_nong_do, 3));
                Series series_am_3 = xrchart_all.Series["series_am_3"];
                series_am_3.Points.Clear();
                //series_am_3.Points.Add(new SeriesPoint(-0.5, -3));
                //series_am_3.Points.Add(new SeriesPoint(max_nong_do, -3));
                string bang_phan_tich_id = arr_bang_phan_tich_id[0].ToString().Split('~')[0];
                string thong_so_id = data_all.Rows[i]["thong_so_id"].ToString();
                string dot_detail_id = arr_dot_detail_id[0].ToString();
                file_name = string.Format(@"viem_gan_bc_dluong_nong_do_{0}_{1}.bmp", cur_time, bang_phan_tich_id);
                full_name = string.Format(@"{0}\{1}", url_put_file, file_name);
                // thực hiện xuất file ra hệ thống
                report_all.CreateDocument();
                report_all.ExportToImage(full_name, System.Drawing.Imaging.ImageFormat.Bmp);
                //#### cập nhật tất cả hình ảnh của phần này
                sql_ = "";
                sql_ += " insert into iwkc_bang_phan_tich_file_char (name, dot_detail_id, bang_phan_tich_id, export_doc_config_header_id, thong_so_id, full_file)";
                sql_ += string.Format("values ('rId9', {0}, {1}, {2}, {3}, '{4}')", dot_detail_id, bang_phan_tich_id, export_doc_config_header_all_id, thong_so_id, full_name);
                common_sql.ExecuteNoneQueryPostgree(sql_, server, port, database_name);
                i++;
            }
            return;
        }

        public int lay_gia_tri_cong_bien_do(int value_all)
        {
            int val_cur = Convert.ToInt32(value_all * 0.1);
            if (val_cur > 10)
            {
                val_cur = 4;
            }
            else if (val_cur <= 10 && val_cur >= 5)
            {
                val_cur = 2;
            }
            else
                val_cur = 1;
            return val_cur;

        }
        public bool CreateChartReportVisinh(dynamic objRequest)
        {
            bool result = true;

            string server = objRequest.host_name;
            string database_name = objRequest.database_name;
            string sql_dinh_danh = "";
            string sql_tong_ket = "";
            string dot_header_id = objRequest.dot_header_id;
            string para01 = objRequest.para01;
            string para02 = objRequest.para02;
            string para03 = objRequest.para03;
            string para04 = objRequest.para04;
            string para05 = objRequest.para05;
            int port = objRequest.port;
            string code_ctck = objRequest.code_ctck;
            string code_dot = objRequest.code_dot;
            string nam_trien_khai = objRequest.nam_trien_khai;
            string nhom_chuong_trinh_id = objRequest.nhom_chuong_trinh_id;
            string chuong_trinh_chu_ky_id = objRequest.chuong_trinh_chu_ky_id;
            string sql = "";
            string sql_chuong_trinh = string.Format("select * from iwkc_sql_create_chart where nhom_chuong_trinh_id = {0}", nhom_chuong_trinh_id);
            DataTable data_sql = common_sql.GetData(sql_chuong_trinh, server, port, database_name);
            string export_doc_config_header_dinh_danh_id = "";
            if (data_sql.Rows.Count == 0)
            {
                //// không tồn tại định nghĩa trong sql
                return false;
            }
            /// Thực hiện xóa hết tất cả đường dẫn của hình ảnh đổi với bảng phân tích
            string sql_delete = "";
            sql_delete = " delete from iwkc_bang_phan_tich_file_char a ";
            sql_delete += " using iwkc_bang_phan_tich b";
            sql_delete += " WHERE a.bang_phan_tich_id = b.id ";
            sql_delete += string.Format(" AND b.dot_header_id = {0}", dot_header_id);
            common_sql.ExecuteNoneQueryPostgree(sql_delete, server, port, database_name);
            //////////////////////////////////////////////////////////////////////////////////////
            sql_dinh_danh = data_sql.Rows[0]["sql_group_01"].ToString();
            sql_dinh_danh = sql_dinh_danh.Replace("para01", dot_header_id);
            sql_tong_ket = data_sql.Rows[0]["sql_group_02"].ToString();
            sql_tong_ket = sql_tong_ket.Replace("para_dot_header_id", dot_header_id);
            sql_tong_ket = sql_tong_ket.Replace("para_chuong_trinh_chu_ky_id", chuong_trinh_chu_ky_id);
            sql_tong_ket = sql_tong_ket.Replace("para_code_dot", code_dot);

            string sql_ = string.Format("select * from dv_export_doc_config_header where name = 'vi_sinh_dinh_danh_phan_bo_diem_phan_lap'");
            DataTable data_cur = common_sql.GetData(sql_, server, port, database_name);
            if (data_cur.Rows.Count == 0)
            {
                //// không tồn tại định nghĩa trong sql
                return false;
            }
            export_doc_config_header_dinh_danh_id = data_cur.Rows[0]["id"].ToString();
            sql_ = string.Format("select * from dv_export_doc_config_header where name = 'vi_sinh_tong_ket'");
            data_cur = common_sql.GetData(sql_, server, port, database_name);
            if (data_cur.Rows.Count == 0)
            {
                //// không tồn tại định nghĩa trong sql
                return false;
            }
            string export_doc_config_header_vi_sinh_tong_ket_id = data_cur.Rows[0]["id"].ToString();

            DirectoryInfo dirApp = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/"));
            string url_app = dirApp.ToString();
            string url_put_file = string.Format(@"{0}ReportData\Chart\{1}", url_app, nam_trien_khai);
            url_put_file = common_function.create_and_check_url_report(url_put_file, code_ctck, code_dot, true);

            DataTable data_dinhdanh = common_sql.GetData(sql_dinh_danh, server, port, database_name);
            int i = 0;
            int j = 0;
            int n = data_dinhdanh.Rows.Count;
            while (i < n)
            {
                j = i;
                bool cont = true;
                string i_dot_detail_id = data_dinhdanh.Rows[i]["dot_detail_id"].ToString();
                while (j < n && cont)
                {
                    string j_dot_detail_id = data_dinhdanh.Rows[j]["dot_detail_id"].ToString();
                    if (j_dot_detail_id == i_dot_detail_id)
                    {
                        j = j + 1;
                    }
                    else
                    {
                        cont = false;
                    }
                }
                int max_v_axis_y = 0;
                if (j >= n)
                    j = n - 1;
                else
                    j = j - 1;
                int v_cur = 0;
                /// tìm giá trị max theo trục Y để set giá trị cho max cho 4 đồ thị
                for (int i1 = i; i1 <= j; i1++)
                {
                    v_cur = Convert.ToInt32(data_dinhdanh.Rows[i1]["all_ab"].ToString());
                    if (max_v_axis_y < v_cur)
                    {
                        max_v_axis_y = v_cur;
                    }
                    v_cur = Convert.ToInt32(data_dinhdanh.Rows[i1]["all_c"].ToString());
                    if (max_v_axis_y < v_cur)
                    {
                        max_v_axis_y = v_cur;
                    }
                }
                /// Thực hiện remove hết các điểm trên đồ thị và set giá trị mặt định
                bar_char_dinh_danh_phan_lap report = new bar_char_dinh_danh_phan_lap();
                for (int i1 = 1; i1 <= 4; i1++)
                {
                    XRChart xrchart_main = (XRChart)report.FindControl(string.Format("xrchart_0{0}", i1), true);
                    // set thuộc tính chiều X
                    XYDiagram diagram = xrchart_main.Diagram as XYDiagram;
                    //diagram.AxisX.VisualRange.MinValue = 0;
                    //diagram.AxisX.WholeRange.MinValue = 0;
                    diagram.AxisY.VisualRange.MaxValue = max_v_axis_y;
                    diagram.AxisY.WholeRange.MaxValue = max_v_axis_y + 5;
                    Series serial_dt = xrchart_main.Series["value_dt"];
                    serial_dt.Points.Clear();
                    Series serial_khong_dt = xrchart_main.Series["value_khong_dt"];
                    serial_khong_dt.Points.Clear();
                    Series serial_point_dv = xrchart_main.Series["point_dv"];
                    serial_point_dv.Points.Clear();
                }

                /// Thực hiện vẽ từng đồ thị tương ứng
                int stt_char = 1;
                for (int i1 = i; i1 <= j; i1++)
                {
                    stt_char = Convert.ToInt32(data_dinhdanh.Rows[i1]["stt"].ToString());
                    XRChart xrchart_main = (XRChart)report.FindControl(string.Format("xrchart_0{0}", stt_char), true);
                    string legend_new = data_dinhdanh.Rows[i1]["ten_nhom_pp"].ToString();
                    ChartTitle chartTitleNew = new ChartTitle();
                    chartTitleNew.WordWrap = true;
                    Series serial_dt = xrchart_main.Series["value_dt"];
                    SeriesPoint point = new SeriesPoint("1", data_dinhdanh.Rows[i1]["cn_ab"].ToString());
                    serial_dt.Points.Add(point);
                    point = new SeriesPoint("2", data_dinhdanh.Rows[i1]["cn_c"].ToString());
                    serial_dt.Points.Add(point);
                    Series serial_khong_dt = xrchart_main.Series["value_khong_dt"];
                    point = new SeriesPoint("1", data_dinhdanh.Rows[i1]["ko_cn_ab"].ToString());
                    serial_khong_dt.Points.Add(point);
                    point = new SeriesPoint("2", data_dinhdanh.Rows[i1]["ko_cn_c"].ToString());
                    serial_khong_dt.Points.Add(point);

                    // Define the alignment of the titles.
                    chartTitleNew.Alignment = System.Drawing.StringAlignment.Center;
                    chartTitleNew.Dock = ChartTitleDockStyle.Bottom;
                    // Customize a title's appearance.
                    //chartTitleNew.Antialiasing = true;
                    chartTitleNew.Font = new System.Drawing.Font("Times New Roman", 12, System.Drawing.FontStyle.Regular);
                    //chartTitle1.TextColor = Color.Red;
                    chartTitleNew.Indent = 10;
                    chartTitleNew.Text = legend_new;
                    if (xrchart_main.Titles.Count > 0)
                        xrchart_main.Titles.RemoveAt(0);
                    xrchart_main.Titles.Add(chartTitleNew);
                    stt_char++;
                }
                /// thực hiện tạo file hình ảnh biểu đồ
                string cur_time = string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now);
                string file_name = "";
                string full_name = "";
                for (int i1 = i; i1 <= j; i1++)
                {
                    string pphap_nhom_vsinh_id = data_dinhdanh.Rows[i1]["pphap_nhom_vsinh_id"].ToString();
                    string id = data_dinhdanh.Rows[i1]["dot_detail_id"].ToString(); /// ket quả thông số mode
                    stt_char = Convert.ToInt32(data_dinhdanh.Rows[i1]["stt"].ToString());
                    XRChart xrchart_main = (XRChart)report.FindControl(string.Format("xrchart_0{0}", stt_char), true);
                    Series serial_point = xrchart_main.Series["point_dv"];
                    SeriesPoint point;
                    point = new SeriesPoint("1.3", 0);
                    double value_point_y = 0;
                    int sl_cn_ab = Convert.ToInt32(data_dinhdanh.Rows[i1]["cn_ab"].ToString());
                    int sl_0_cn_ab = Convert.ToInt32(data_dinhdanh.Rows[i1]["ko_cn_ab"].ToString());
                    int sl_cn_c = Convert.ToInt32(data_dinhdanh.Rows[i1]["cn_c"].ToString());
                    int sl_0_cn_c = Convert.ToInt32(data_dinhdanh.Rows[i1]["ko_cn_c"].ToString());
                    // Trường hợp đơn vị thuộc đạt AB
                    bool ve_point;
                    ve_point = false;
                    if (sl_cn_ab / 2 > 1)
                    {
                        value_point_y = Convert.ToInt32(sl_cn_ab / 2);
                        point = new SeriesPoint("1.3", value_point_y);
                        ve_point = true;
                    }
                    else if (sl_cn_ab > 0)
                    {
                        value_point_y = 1;
                        point = new SeriesPoint("1.3", value_point_y);
                        ve_point = true;
                    }
                    if (ve_point)
                    {
                        serial_point.Points.Clear();
                        serial_point.Points.Add(point);
                        file_name = string.Format(@"dinh_danh_dt_ab_{0}_{1}_{2}.bmp", cur_time, id, stt_char);
                        full_name = string.Format(@"{0}\{1}", url_put_file, file_name);
                        // thực hiện xuất file ra hệ thống
                        report.CreateDocument();
                        report.ExportToImage(full_name, System.Drawing.Imaging.ImageFormat.Bmp);
                        //#### cập nhật tất cả hình ảnh của phần này
                        /// Tìm tất cả bảng phân tích ID mà có thông tin phù hợp với cái này
                        sql_ = CreateSQL_DinhDanhAB(full_name, i_dot_detail_id, pphap_nhom_vsinh_id, export_doc_config_header_dinh_danh_id, "true");
                        common_sql.ExecuteNoneQueryPostgree(sql_, server, port, database_name);

                    }
                    // Trường hợp đơn vị đạt C
                    ve_point = false;
                    if (sl_cn_c / 2 > 1)
                    {
                        value_point_y = Convert.ToInt32(sl_cn_c / 2);
                        point = new SeriesPoint("2.3", value_point_y);
                        ve_point = true;
                    }
                    else if (sl_cn_c > 0)
                    {
                        value_point_y = 0.5;
                        point = new SeriesPoint("2.3", value_point_y);
                        ve_point = true;
                    }
                    if (ve_point)
                    {
                        serial_point.Points.Clear();
                        serial_point.Points.Add(point);
                        file_name = string.Format(@"dinh_danh_dt_c_{0}_{1}_{2}.bmp", cur_time, id, stt_char);
                        full_name = string.Format(@"{0}\{1}", url_put_file, file_name);
                        // thực hiện xuất file ra hệ thống
                        report.CreateDocument();
                        report.ExportToImage(full_name, System.Drawing.Imaging.ImageFormat.Bmp);
                        sql_ = CreateSQL_DinhDanhC(full_name, i_dot_detail_id, pphap_nhom_vsinh_id, export_doc_config_header_dinh_danh_id, "true");
                        common_sql.ExecuteNoneQueryPostgree(sql_, server, port, database_name);
                    }
                    // Trường hợp đơn vị khong đạt AB
                    ve_point = false;
                    if (sl_0_cn_ab / 2 > 1)
                    {
                        value_point_y = Convert.ToInt32(sl_0_cn_ab / 2) + sl_cn_ab;
                        point = new SeriesPoint("1.3", value_point_y);
                        ve_point = true;
                    }
                    else if (sl_0_cn_ab > 0)
                    {
                        value_point_y = 0.5 + sl_cn_ab;
                        point = new SeriesPoint("1.3", value_point_y);
                        ve_point = true;
                    }
                    if (ve_point)
                    {
                        serial_point.Points.Clear();
                        serial_point.Points.Add(point);
                        file_name = string.Format(@"dinh_danh_no_dt_ab_{0}_{1}_{2}.bmp", cur_time, id, stt_char);
                        full_name = string.Format(@"{0}\{1}", url_put_file, file_name);
                        // thực hiện xuất file ra hệ thống
                        report.CreateDocument();
                        report.ExportToImage(full_name, System.Drawing.Imaging.ImageFormat.Bmp);
                        sql_ = CreateSQL_DinhDanhAB(full_name, i_dot_detail_id, pphap_nhom_vsinh_id, export_doc_config_header_dinh_danh_id, "false");
                        common_sql.ExecuteNoneQueryPostgree(sql_, server, port, database_name);
                    }
                    // Trường hợp đơn vị khong đạt C
                    ve_point = false;
                    if (sl_0_cn_c / 2 > 5)
                    {
                        value_point_y = Convert.ToInt32(sl_0_cn_c / 2) + sl_cn_c;
                        point = new SeriesPoint("2.3", value_point_y);
                        ve_point = true;
                    }
                    else if (sl_0_cn_c > 0)
                    {
                        value_point_y = 0.5 + sl_cn_c;
                        point = new SeriesPoint("2.3", value_point_y);
                        ve_point = true;
                    }
                    if (ve_point)
                    {
                        serial_point.Points.Clear();
                        serial_point.Points.Add(point);
                        file_name = string.Format(@"dinh_danh_no_dt_c_{0}_{1}_{2}.bmp", cur_time, id, stt_char);
                        full_name = string.Format(@"{0}\{1}", url_put_file, file_name);
                        // thực hiện xuất file ra hệ thống
                        report.CreateDocument();
                        report.ExportToImage(full_name, System.Drawing.Imaging.ImageFormat.Bmp);
                        sql_ = CreateSQL_DinhDanhC(full_name, i_dot_detail_id, pphap_nhom_vsinh_id, export_doc_config_header_dinh_danh_id, "false");
                        common_sql.ExecuteNoneQueryPostgree(sql_, server, port, database_name);
                    }
                    //loại bỏ các điểm của phần đơn vị đi
                    serial_point.Points.Clear();
                }
                //sql = string.Format("update iwkc_xl_mau_ket_qua_thong_so_mode a set file_name_chart = '{0}', full_file_chart = '{1}'" +
                //    " where a.id = {2}"
                //    , file_name_dinhtinh, full_name_dinhtinh, id);
                //common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
                i = j + 1;
            }
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            // kết thúc phần vẻ biểu đồ cho định danh kháng sinh đồ
            // thực hiện vẽ biểu đồ cho phần tổng kết các đợt
            DataTable data_tong_ket = common_sql.GetData(sql_tong_ket, server, port, database_name);
            i = 0;
            j = 0;
            n = data_tong_ket.Rows.Count;
            ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            bar_char_vi_sinh_tong_ket report_tong_ket = new bar_char_vi_sinh_tong_ket();
            string cur_time_vs = string.Format("{0:yyyyMMdd_HHmmssfff}", DateTime.Now);
            while (i < n)
            {
                j = i;
                bool cont = true;
                string i_bpt_id = data_tong_ket.Rows[i]["bpt_id"].ToString();
                XRChart xrchart_gram = (XRChart)report_tong_ket.FindControl(string.Format("xrchart_01"), true);
                Series serial_gram = xrchart_gram.Series["value_point"];
                serial_gram.Points.Clear();
                XRChart xrchart_dlnt = (XRChart)report_tong_ket.FindControl(string.Format("xrchart_02"), true);
                Series serial_dlnt = xrchart_dlnt.Series["value_point"];
                serial_dlnt.Points.Clear();
                XRChart xrchart_dd_01 = (XRChart)report_tong_ket.FindControl(string.Format("xrchart_03"), true);
                Series serial_dd_01 = xrchart_dd_01.Series["value_point"];
                serial_dd_01.Points.Clear();
                XRChart xrchart_dd_02 = (XRChart)report_tong_ket.FindControl(string.Format("xrchart_04"), true);
                Series serial_dd_02 = xrchart_dd_02.Series["value_point"];
                serial_dd_02.Points.Clear();
                XRChart xrchart_dd_03 = (XRChart)report_tong_ket.FindControl(string.Format("xrchart_05"), true);
                Series serial_dd_03 = xrchart_dd_03.Series["value_point"];
                serial_dd_03.Points.Clear();
                SeriesPoint point;
                string value_point = "";
                string ten_dot = "";
                // bắt đầu thực hiện đẩy dữ liệu các điểm lên
                while (j < n && cont)
                {
                    string j_bpt_id = data_tong_ket.Rows[j]["bpt_id"].ToString();
                    if (j_bpt_id == i_bpt_id)
                    {
                        ten_dot = data_tong_ket.Rows[j]["ten_dot"].ToString();
                        //// add point gram
                        value_point = data_tong_ket.Rows[j]["diem_gram"].ToString();
                        value_point = (value_point == "-") ? "0" : value_point;
                        point = new SeriesPoint(ten_dot, value_point);
                        serial_gram.Points.Add(point);
                        //// add point dlnt
                        value_point = data_tong_ket.Rows[j]["diem_dlnt"].ToString();
                        value_point = (value_point == "-") ? "0" : value_point;
                        point = new SeriesPoint(ten_dot, value_point);
                        serial_dlnt.Points.Add(point);
                        //// add point định danh 01
                        value_point = data_tong_ket.Rows[j]["diem_dd_01"].ToString();
                        value_point = (value_point == "-") ? "0" : value_point;
                        point = new SeriesPoint(ten_dot, value_point);
                        serial_dd_01.Points.Add(point);
                        //// add point định danh 02
                        value_point = data_tong_ket.Rows[j]["diem_dd_02"].ToString();
                        value_point = (value_point == "-") ? "0" : value_point;
                        point = new SeriesPoint(ten_dot, value_point);
                        serial_dd_02.Points.Add(point);
                        //// add point định danh 03
                        value_point = data_tong_ket.Rows[j]["diem_dd_03"].ToString();
                        value_point = (value_point == "-") ? "0" : value_point;
                        point = new SeriesPoint(ten_dot, value_point);
                        serial_dd_03.Points.Add(point);
                        j = j + 1;
                    }
                    else
                    {
                        cont = false;
                    }
                }
                string file_name = string.Format(@"visinh_tket_{0}_{1}.bmp", cur_time_vs, i_bpt_id);
                string full_name = string.Format(@"{0}\{1}", url_put_file, file_name);
                // thực hiện xuất file ra hệ thống
                report_tong_ket.CreateDocument();
                report_tong_ket.ExportToImage(full_name, System.Drawing.Imaging.ImageFormat.Bmp);
                //#### cập nhật tất cả hình ảnh của phần này
                sql_ = "";
                sql_ += " insert into iwkc_bang_phan_tich_file_char (name, dot_detail_id, bang_phan_tich_id, export_doc_config_header_id, full_file)";
                sql_ += string.Format("values ('rId8', null, {0}, {1}, '{2}')", i_bpt_id, export_doc_config_header_vi_sinh_tong_ket_id, full_name);
                common_sql.ExecuteNoneQueryPostgree(sql_, server, port, database_name);
                i = j;
            }
            /// Cập nhật trạng thái xử ly
            /// self.write({'state': 'chart', 'state_xu_ly': 'done'})
            sql = string.Format("update iwkc_xu_ly_phan_tich a set state = 'chart', state_xu_ly = 'done', note = 'process sucess'" +
                " where a.id = {0}" +
                " "
                , para05);
            common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
            return result;
        }

        public bool NoiFileBanPhanTich(dynamic objRequest)
        {
            bool result = true;

            string server = objRequest.host_name;
            string database_name = objRequest.database_name;
            string dot_header_id = objRequest.dot_header_id;
            string para01 = objRequest.para01;
            string para02 = objRequest.para02;
            string para03 = objRequest.para03;
            string para04 = objRequest.para04;
            string para05 = objRequest.para05;
            int port = objRequest.port;
            string code_ctck = objRequest.code_ctck;
            string code_dot = objRequest.code_dot;
            string nam_trien_khai = objRequest.nam_trien_khai;
            ///Xóa các bảng report cũ đi
            string mau_bien_ban = "bm02_bang_phan_tich_nhom_mau_all_trang.docx";
            //// Thực hiện tạo bản phân tích file word CHTN

            result = create_report_nhom_mau_ban_phan_tich(server, port, database_name, mau_bien_ban,
            para01, para02, para03, para04, para05,
            nam_trien_khai, code_ctck, code_dot);

            string sql = string.Format("update iwkc_xu_ly_phan_tich a set state = 'done', state_xu_ly = 'done', note = 'process success'" +
                " where a.id = {0}" +
                " "
                , para05);
            common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
            return result;
        }

        public bool create_report_nhom_mau_ban_phan_tich(string server, int port, string database_name, string mau_bien_ban,
string para01, string para02, string para03, string para04, string para05,
string nam_trien_khai, string code_ctck, string code_dot)
        {
            bool result = true;
            string[] array_mau_bien_ban = mau_bien_ban.Split('.');
            string sql_data_header = "";
            //DataTable data_header = common_sql.GetData(sql_header, server, port, database_name);
            string sql_header = string.Format("select a.sql_header, a.id " +
                "from dv_export_doc_config_header a " +
                "where a.table_name = '{0}' ", mau_bien_ban);
            DataTable dt_header = common_sql.GetData(sql_header, server, port, database_name);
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
                return false;
            }
            DataTable data_chtn = common_sql.GetData(sql_data_header, server, port, database_name);
            log.Info("buoc 0.20");
            string sql_field = string.Format("select a.name as replace, a.name_value as value, c.name as type, b.id as export_doc_config_header_id " +
                ", a.repeat_in_loop, a.char_replace_line " +
                "from dv_export_doc_config_detail a " +
                "left join dv_export_doc_config_header b on a.export_doc_config_header_id = b.id " +
                "left join dv_col_type_sql c on a.col_type_sql_id = c.id " +
                "where b.table_name = '{0}' ", mau_bien_ban);
            DataTable dt_field = common_sql.GetData(sql_field, server, port, database_name);

            DirectoryInfo dirInput = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TemplateFile"));
            DirectoryInfo dirTemp = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ReportTemp"));
            DirectoryInfo dirOutput = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ReportData/BangPhanTich"));
            DirectoryInfo dirOutputPDF = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ReportData/PdfFile"));
            string url_put_file = string.Format(@"{0}\{1}", dirOutput, nam_trien_khai);
            url_put_file = common_function.create_and_check_url_report(url_put_file, code_ctck, code_dot, false);
            string url_put_file_pdf = string.Format(@"{0}\{1}", dirOutputPDF, nam_trien_khai);
            url_put_file_pdf = common_function.create_and_check_url_report(url_put_file_pdf, code_ctck, code_dot, true);
            int spt = data_chtn.Rows.Count;
            int i = 0;
            while (i < spt)
            {
                int j = i;
                bool cont = true;
                DataTable data_bpt = data_chtn.Clone();
                int id_bpt = Convert.ToInt32(data_chtn.Rows[i]["id_bpt"].ToString());
                int madonvi = Convert.ToInt32(data_chtn.Rows[i]["madonvi"].ToString());
                string fileName_tempalte = data_chtn.Rows[i]["url_trang_bia_bpt"].ToString();
                while (j < spt && cont)
                {
                    int id_next = Convert.ToInt32(data_chtn.Rows[j]["id_bpt"].ToString());
                    if (id_bpt == id_next)
                    {
                        DataRow nr = data_chtn.Rows[j];
                        data_bpt.Rows.Add(nr.ItemArray);
                        j = j + 1;
                    }
                    else
                    {
                        cont = false;
                    }
                }
                string time_execute = string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now);
                string only_file_name = string.Format("{0}_{1}_bpt_{2}_{3}_{4}", code_ctck, code_dot, madonvi, time_execute, "ban_phan_tich.docx");
                string fileName_output = string.Format(@"{0}\{1}", url_put_file, only_file_name);
                //System.IO.File.Copy(fileName_tempalte, fileName_output, true);
                fileName_output = Path.ChangeExtension(fileName_output, ".pdf");
                result = replace_table_nhom_mau_all_convert_file_to_pdf(data_bpt, dt_field, fileName_output, url_put_file_pdf, 0, 5, false);

                if (result == true)
                {
                    string sql_execute = string.Format("update iwkc_bang_phan_tich set url_bpt = '{0}', state='done' where id = {1}", fileName_output, id_bpt);
                    common_sql.ExecuteExecuteScalarPostgree(sql_execute, server, port, database_name);
                }
                i = j;
            }

            return result;
        }

        public bool replace_table_nhom_mau_all_convert_file_to_pdf(System.Data.DataTable dt_detail, System.Data.DataTable dt_field, string mau_bien_ban,
        string url_put_file_pdf, int stt_table, int total_row_template, bool replace_image)
        {
            int start_i = 0;
            using (DevExpress.Pdf.PdfDocumentProcessor pdfBPT = new DevExpress.Pdf.PdfDocumentProcessor())
            {
                pdfBPT.CreateEmptyDocument(mau_bien_ban);
                RichEditDocumentServer richServer = new RichEditDocumentServer();
                if (dt_detail.Rows.Count > 0)
                {
                    string fileCur = dt_detail.Rows[0]["url_trang_bia_bpt"].ToString();
                    if (fileCur == "")
                    {
                        start_i = 1;
                        fileCur = dt_detail.Rows[0]["full_file"].ToString();
                    }                    
                    richServer.LoadDocument(fileCur);
                    string fTemp = Path.ChangeExtension(fileCur, ".pdf");
                    string[] array_file_name = fTemp.Split('\\');
                    string only_file_name_cur = array_file_name[array_file_name.Length -1];
                    fTemp = string.Format(@"{0}\{1}", url_put_file_pdf, only_file_name_cur);
                    FileStream fOut = File.Open(fTemp, FileMode.Create);
                    richServer.ExportToPdf(fOut);
                    fOut.Close();
                    pdfBPT.AppendDocument(fTemp);
                }
                int i;
                for (i = start_i; i < dt_detail.Rows.Count; i++)
                {
                    string fileCur = dt_detail.Rows[i]["full_file"].ToString();
                    richServer.LoadDocument(dt_detail.Rows[i]["full_file"].ToString());
                    string fTemp = Path.ChangeExtension(fileCur, ".pdf");
                    string[] array_file_name = fTemp.Split('\\');
                    string only_file_name_cur = array_file_name[array_file_name.Length - 1];
                    fTemp = string.Format(@"{0}\{1}", url_put_file_pdf, only_file_name_cur);
                    FileStream fOut = File.Open(fTemp, FileMode.Create);
                    richServer.ExportToPdf(fOut);
                    fOut.Close();
                    pdfBPT.AppendDocument(fTemp);
                }
                int total_page = pdfBPT.Document.Pages.Count;
                for (i = 1; i < pdfBPT.Document.Pages.Count; i++)
                {
                    DevExpress.Pdf.PdfPage currentPage = pdfBPT.Document.Pages[i];
                    using (DevExpress.Pdf.PdfGraphics graph = pdfBPT.CreateGraphics())
                    {
                        using (System.Drawing.Font font1 = new System.Drawing.Font("Times New Roman", 10, System.Drawing.FontStyle.Regular))
                        {
                            DevExpress.Pdf.PdfPoint bottomLeftPage = currentPage.CropBox.TopRight;
                            graph.DrawString(String.Format("{0}/{1}", i+1, total_page), font1, (System.Drawing.SolidBrush)System.Drawing.Brushes.Black, (int)bottomLeftPage.X - 50, (int)bottomLeftPage.Y - 20);
                            graph.AddToPageForeground(currentPage, 72, 72);
                        }
                    }
                }
                pdfBPT.SaveDocument(mau_bien_ban);
            }
            return true;
        }
        public bool CreateWordReportNhomMau(dynamic objRequest)
        {
            bool result = true;

            string server = objRequest.host_name;
            string database_name = objRequest.database_name;
            string dot_header_id = objRequest.dot_header_id;
            string para01 = objRequest.para01;
            string para02 = objRequest.para02;
            string para03 = objRequest.para03;
            string para04 = objRequest.para04;
            string para05 = objRequest.para05;
            int port = objRequest.port;
            string code_ctck = objRequest.code_ctck;
            string code_dot = objRequest.code_dot;
            string nam_trien_khai = objRequest.nam_trien_khai;
            ///Xóa các bảng report cũ đi
            common_sql.ExecuteNoneQueryPostgree(string.Format("delete from iwkc_bang_phan_tich_file_word a USING iwkc_bang_phan_tich b where a.bang_phan_tich_id = b.id and b.dot_header_id = {0}", dot_header_id), server, port, database_name);
            string mau_bien_ban = "bm02_01_bang_phan_tich_nhom_mau_trang_bia.docx";
            //// Thực hiện tạo bản phân tích file word CHTN
            DirectoryInfo dirInput = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TemplateFile"));
            DirectoryInfo dirTemp = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ReportTemp"));
            DirectoryInfo dirOutput = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ReportData/WordFile"));
            string url_put_file = string.Format(@"{0}\{1}", dirOutput, nam_trien_khai);
            url_put_file = common_function.create_and_check_url_report(url_put_file, code_ctck, code_dot, true);

            result = create_report_nhom_mau_trang_bia(server, port, database_name, mau_bien_ban,
            para01, para02, para03, para04, para05,
            nam_trien_khai, code_ctck, code_dot, url_put_file);
            mau_bien_ban = "bm02_02_bang_phan_tich_nhom_mau_chtn.docx";
            //// Thực hiện tạo bản phân tích file word CHTN
            result = create_report_nhom_mau_chtn(server, port, database_name, mau_bien_ban,
            para01, para02, para03, para04, para05,
            nam_trien_khai, code_ctck, code_dot, url_put_file);
            mau_bien_ban = "bm02_03_bang_phan_tich_nhom_mau_abo.docx";
            result = create_report_nhom_mau_abo(server, port, database_name, mau_bien_ban,
            para01, para02, para03, para04, para05,
            nam_trien_khai, code_ctck, code_dot, url_put_file);
            mau_bien_ban = "bm02_04_bang_phan_tich_nhom_mau_rhd.docx";
            result = create_report_nhom_mau_rhd(server, port, database_name, mau_bien_ban,
            para01, para02, para03, para04, para05,
            nam_trien_khai, code_ctck, code_dot, url_put_file);
            mau_bien_ban = "bm02_05_bang_phan_tich_nhom_mau_ket_luan.docx";
            result = create_report_nhom_mau_ket_luan(server, port, database_name, mau_bien_ban,
            para01, para02, para03, para04, para05,
            nam_trien_khai, code_ctck, code_dot, url_put_file);
            string sql = string.Format("update iwkc_xu_ly_phan_tich a set state = 'tao_bpt', state_xu_ly = 'done', note = 'process success'" +
                " where a.id = {0}" +
                " "
                , para05);
            common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
            return result;
        }

        public bool CreateWordReportPCR(dynamic objRequest)
        {
            bool result = true;

            string server = objRequest.host_name;
            string database_name = objRequest.database_name;
            string dot_header_id = objRequest.dot_header_id;
            string para01 = objRequest.para01;
            string para02 = objRequest.para02;
            string para03 = objRequest.para03;
            string para04 = objRequest.para04;
            string para05 = objRequest.para05;
            int port = objRequest.port;
            string code_ctck = objRequest.code_ctck;
            string code_dot = objRequest.code_dot;
            string nam_trien_khai = objRequest.nam_trien_khai;
            string mau_detail;
            ///Xóa các bảng report cũ đi
            common_sql.ExecuteNoneQueryPostgree(string.Format("delete from iwkc_bang_phan_tich_file_word a USING iwkc_bang_phan_tich b where a.bang_phan_tich_id = b.id and b.dot_header_id = {0}", dot_header_id), server, port, database_name);
            string mau_bien_ban = "bm02_01_bang_phan_tich_nhom_mau_trang_bia.docx";
            //// Thực hiện tạo bản phân tích file word CHTN
            DirectoryInfo dirInput = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TemplateFile"));
            DirectoryInfo dirTemp = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ReportTemp"));
            DirectoryInfo dirOutput = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ReportData/WordFile"));
            string url_put_file = string.Format(@"{0}\{1}", dirOutput, nam_trien_khai);
            url_put_file = common_function.create_and_check_url_report(url_put_file, code_ctck, code_dot, true);

            result = create_report_nhom_mau_trang_bia(server, port, database_name, mau_bien_ban,
            para01, para02, para03, para04, para05,
            nam_trien_khai, code_ctck, code_dot, url_put_file);
            mau_bien_ban = "bm03_02_bang_phan_tich_pcr_dinh_tinh.docx";
            mau_detail = "pcr_dinh_tinh_bpt_ket_qua_mau";
            result = create_report_pcr_dinh_tinh(server, port, database_name, mau_bien_ban, mau_detail,
            para01, para02, para03, para04, para05,
            nam_trien_khai, code_ctck, code_dot, url_put_file);
            mau_detail = "pcr_dinh_tinh_bpt_ket_qua_mau_theo_nhom_tb";
            result = create_report_pcr_dinh_tinh(server, port, database_name, mau_bien_ban, mau_detail,
            para01, para02, para03, para04, para05,
            nam_trien_khai, code_ctck, code_dot, url_put_file);
            mau_detail = "pcr_dinh_luong_bpt_ket_qua_mau";
            mau_bien_ban = "bm03_03_bang_phan_tich_pcr_dinh_luong.docx";
            result = create_report_pcr_dinh_luong(server, port, database_name, mau_bien_ban, mau_detail,
            para01, para02, para03, para04, para05,
            nam_trien_khai, code_ctck, code_dot, url_put_file);
            mau_detail = "pcr_dinh_luong_bpt_ket_qua_mau_theo_nhom_tb";
            result = create_report_pcr_dinh_luong(server, port, database_name, mau_bien_ban, mau_detail,
            para01, para02, para03, para04, para05,
            nam_trien_khai, code_ctck, code_dot, url_put_file);
            mau_bien_ban = "bm03_02_bang_phan_tich_vi_sinh_ghi_chu.docx";
            result = create_report_pcr_ghi_chu(server, port, database_name, mau_bien_ban, mau_detail,
            para01, para02, para03, para04, para05,
            nam_trien_khai, code_ctck, code_dot, dot_header_id, url_put_file);

            //mau_bien_ban = "bm03_03_bang_phan_tich_pcr_dinh_luong.docx";
            //result = create_report_nhom_mau_rhd(server, port, database_name, mau_bien_ban,
            //para01, para02, para03, para04, para05,
            //nam_trien_khai, code_ctck, code_dot);
            string sql = string.Format("update iwkc_xu_ly_phan_tich a set state = 'tao_bpt', state_xu_ly = 'done', note = 'process success'" +
                " where a.id = {0}" +
                " " , para05);
            common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
            return result;
        }

        public bool create_file_word_base_kich_ban(dynamic objRequest)
        {
            bool result = true;

            string server = objRequest.host_name;
            string database_name = objRequest.database_name;
            string dot_header_id = objRequest.dot_header_id;
            string para01 = objRequest.para01;
            string para02 = objRequest.para02;
            string para03 = objRequest.para03;
            string para04 = objRequest.para04;
            string para05 = objRequest.para05;
            int port = objRequest.port;
            string code_ctck = objRequest.code_ctck;
            string code_dot = objRequest.code_dot;
            string nam_trien_khai = objRequest.nam_trien_khai;
            string code_bao_cao = objRequest.code_bao_cao;
            string mau_detail;
            DirectoryInfo dirInput = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TemplateFile"));
            DirectoryInfo dirTemp = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ReportTemp"));
            DirectoryInfo dirOutput = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ReportData/WordFile"));
            string url_put_file = string.Format(@"{0}\{1}", dirOutput, nam_trien_khai);
            url_put_file = common_function.create_and_check_url_report(url_put_file, code_ctck, code_dot, true);

            ///Xóa các bảng report cũ đi
            common_sql.ExecuteNoneQueryPostgree(string.Format("delete from iwkc_bang_phan_tich_file_word a USING iwkc_bang_phan_tich b where a.bang_phan_tich_id = b.id and b.dot_header_id = {0}", dot_header_id), server, port, database_name);
            string sql_all_page = string.Format("select a.* " +
                ", b.code " +
                " from dv_export_doc_config_all_report a" +
                " left join dv_export_doc_config_all_page b on a.export_doc_config_all_page_id = b.id " +
                " " +
                " where b.code = '{0}' and a.is_active = True " +
                " order by a.order_page", code_bao_cao);
            DataTable data_all_page = common_sql.GetData(sql_all_page, server, port, database_name);
            int spt = data_all_page.Rows.Count;
            int stt_bc = 0;
            /// vong này là lập theo từng trang của báo cáo
            while (stt_bc < spt)
            {
                string report_one_page_id = data_all_page.Rows[stt_bc]["id"].ToString();
                /// Kiểm tra có định nghĩa riêng cho từng chương trình trang báo cáo không?
                string sql_ = string.Format("select a.chuong_trinh_id " +
                    " " +
                    " from iwkc_chuong_trinh_chu_ky a" +
                    "  " +
                    " where a.code = '{0}' ", code_ctck);
                DataTable data_cur = common_sql.GetData(sql_, server, port, database_name);
                string chuong_trinh_id = "0";
                if (data_cur.Rows.Count >0)
                {
                    chuong_trinh_id = data_cur.Rows[0]["chuong_trinh_id"].ToString();
                }
                if (chuong_trinh_id != "0")
                {
                    sql_ = string.Format("select a.* " +
                        " " +
                        " from dv_export_doc_config_all_report_ctrinh a" +
                        "  " +
                        " where a.export_doc_config_all_report_id = '{0}' and is_active = True ", report_one_page_id);
                    data_cur = common_sql.GetData(sql_, server, port, database_name);
                    if (data_cur.Rows.Count > 0)
                    {
                        sql_ = string.Format("select a.* " +
                            " " +
                            " from dv_export_doc_config_all_report_ctrinh a" +
                            "  " +
                            " where a.export_doc_config_all_report_id = '{0}' and is_active = True and a.chuong_trinh_id = {1}", report_one_page_id, chuong_trinh_id);
                        data_cur = common_sql.GetData(sql_, server, port, database_name);
                        if (data_cur.Rows.Count == 0)
                        {
                            stt_bc = stt_bc + 1;
                            continue;
                        }
                    }

                }

                string export_doc_config_header_ida = data_all_page.Rows[stt_bc]["export_doc_config_header_id"].ToString();

                sql_ = string.Format("select a.* " +
                    " " +
                    " from dv_export_doc_config_all_report_para a" +
                    "  " +
                    " where a.export_doc_config_all_report_id = '{0}' and is_active = True ", report_one_page_id);
                string export_doc_config_header_id = data_all_page.Rows[stt_bc]["export_doc_config_header_id"].ToString();
                DataTable data_para = common_sql.GetData(sql_, server, port, database_name);
                string loop_field = data_all_page.Rows[stt_bc]["loop_field"].ToString();
                string sql_header = data_all_page.Rows[stt_bc]["sql_header"].ToString();
                string order_page = data_all_page.Rows[stt_bc]["order_page"].ToString();
                sql_header = sql_header.Replace("para01", para01);
                sql_header = sql_header.Replace("para02", para02);
                sql_header = sql_header.Replace("para03", para03);
                sql_header = sql_header.Replace("para04", para04);
                sql_header = sql_header.Replace("para05", para05);
                DataTable data_report = common_sql.GetData(sql_header, server, port, database_name);
                int stt_report = 0;
                /// vòng này là loop cho từng bảng phân tích cho một trang của từng đơn vị (bpt)
                /// thực hiện đến đây chuẩn bị lấy para và thay thế cho câu sql cho từng đơn vị
                while (stt_report < data_report.Rows.Count)
                {
                    /// lập cho từng bảng phân tích cho một trang... thay thế mỗi câu sql eader với pharatuowng ứng
                    DataRow row_data = data_report.Rows[stt_report];
                    string thong_so_id = ""; /// Hiện tại set bằng rỗng chưa biết nên để thông số thông tin như thế nào sau này sẽ có thông tin cho từng thông số để add vào vi dụ như các chương trình ngoại kiểm
                    if (data_report.Columns.Contains("thong_so_id"))
                    {
                        thong_so_id = row_data["thong_so_id"].ToString();
                    }
                    string sql_one_page = string.Format("select a.sql_header, a.id, a.is_multi_page, a.file_name_export, a.table_name " +
                        "from dv_export_doc_config_header a " +
                        "where a.id = '{0}'", export_doc_config_header_id);
                    DataTable dt_one_page = common_sql.GetData(sql_one_page, server, port, database_name);
                    if (export_doc_config_header_id == "28")
                    {
                        int aaaa = 0;
                    }
                    string sql_header_one_page = dt_one_page.Rows[0]["sql_header"].ToString();
                    sql_header_one_page = replace_para_report_base_table(server, port, database_name, sql_header_one_page,
                        row_data, data_para);
                    string dot_detail_id = get_dot_detail_in_para(server, port, database_name, row_data, data_para);
                    string file_tempplate_org = dt_one_page.Rows[0]["table_name"].ToString();
                    string file_generate_tempplate = dt_one_page.Rows[0]["file_name_export"].ToString();
                    file_generate_tempplate = replace_para_report_base_table(server, port, database_name, file_generate_tempplate,
                        row_data, data_para);
                    DataTable dt = common_sql.GetData(sql_header_one_page, server, port, database_name);
                    string sql_field = string.Format("select a.name as replace, a.name_value as value, c.name as type, b.id as export_doc_config_header_id " +
                        " ,a.convert_dd_so" +
                        " from dv_export_doc_config_detail a " +
                        " left join dv_export_doc_config_header b on a.export_doc_config_header_id = b.id " +
                        " left join dv_col_type_sql c on a.col_type_sql_id = c.id " +
                        " where b.id = '{0}'", export_doc_config_header_id);
                    DataTable dt_field = common_sql.GetData(sql_field, server, port, database_name);
                    // Thực thi tạo file word 
                    // Tao ten file word de xuat ra
                    string time_execute = string.Format("{0:yyyyMMdd_HHmmssfff}", DateTime.Now);
                    string fileName_tempalte = string.Format(@"{0}\{1}", dirInput, file_tempplate_org);
                    string only_file_name = string.Format("{0}_{1}.docx", file_generate_tempplate, time_execute);
                    string fileName_output = string.Format(@"{0}\{1}", url_put_file, only_file_name);
                    //string fileName_output_ = string.Format(@"{0}\_{1}", url_put_file, only_file_name);
                    //string fileName_output = string.Format(@"{0}\{1}", url_put_file, only_file_name);
                    System.IO.File.Copy(fileName_tempalte, fileName_output, true);

                    bien_ban_docx.cam_co_so_tiet_kiem ObjGenerate = new bien_ban_docx.cam_co_so_tiet_kiem();
                    using (DevExpress.Pdf.PdfDocumentProcessor pdfBPT = new DevExpress.Pdf.PdfDocumentProcessor())
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            /// Lặp theo từng thông số tại đây: hiện tại code này chỉ mới chạy theo từng bảng phân tích cho một thông số
                            log.Info("buoc 0.40");
                            string id_bpt = row_data[loop_field].ToString();
                            DataRow row_header = dt.Rows[i];

                            ObjGenerate.CreateWordDocumentTemplateAll(fileName_output, fileName_output, row_header, dt_field);
                            ObjGenerate.CreateWordDocumentTemplateAllReplaceImage(fileName_output, server, port, database_name, id_bpt, dot_detail_id, thong_so_id, export_doc_config_header_id, report_one_page_id);

                            if (dt_field.Rows.Count > 0)
                            {
                                string sql_table = "select id as export_doc_config_table_id, name, table_index, num_col, sql_exe, num_row, font_size, dong_bd_co_dlieu, so_dong_cho_1_nhom " +
                                    " from dv_export_doc_config_table " +
                                    " where export_doc_config_header_id  = " + export_doc_config_header_id +
                                    " order by table_index";
                                DataTable dt_table = new DataTable();
                                dt_table = common_sql.GetData(sql_table, server, port, database_name);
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
                                    sql_exe = replace_para_report_base_table(server, port, database_name, sql_exe, row_data, data_para);
                                    //sql_exe = sql_exe.Replace("para01", para01);
                                    //sql_exe = sql_exe.Replace("para02", para02);
                                    //sql_exe = sql_exe.Replace("para03", para03);
                                    //sql_exe = sql_exe.Replace("para04", para04);
                                    //sql_exe = sql_exe.Replace("para05", para05);
                                    /// Thay thế điều kiện header từ câu SQL để lấy dữ liệu vấn tin cho các bảng con liên quan từng báo cáo
                                    /// mặt định là para_header_id
                                    if (dt.Columns.Contains("para_header_id"))
                                    {
                                        string para_header_id = dt.Rows[i]["para_header_id"].ToString();
                                        sql_exe = sql_exe.Replace("para_header_id", para_header_id);
                                    }
                                    DataTable dt_chitiet = new DataTable();
                                    dt_chitiet = common_sql.GetData(sql_exe, server, port, database_name);
                                    string sql_column = "select a.stt, a.col_width, a.header_text, a.col_type_sql_id, a.field_text, b.name as col_type, a.canh_le " +
                                        " , a.convert_dd_so, a.is_border" +
                                        " from dv_export_doc_config_table_define a " +
                                        " left join dv_col_type_sql b on a.col_type_sql_id = b.id " +
                                        " where a.export_doc_config_table_id = " + export_doc_config_table_id +
                                        " order by a.stt";
                                    DataTable dt_column = new DataTable();
                                    dt_column = common_sql.GetData(sql_column, server, port, database_name);
                                    DataTable dt_total = new DataTable();
                                    string sql_total = "select a.from_cell, a.to_cell, a.field_replace, a.value_type, a.convert_dd_so, a.sql_base " +
                                        "from dv_export_doc_config_table_total a " +
                                        "where a.export_doc_config_table_id = " + export_doc_config_table_id +
                                        " order by a.from_cell";
                                    dt_total = common_sql.GetData(sql_total, server, port, database_name);
                                    fileName_output = ObjGenerate.replace_table_all_case_base_define_not_dynamic(row_header, dt_field, dt_chitiet, dt_column, dt_total, fileName_output, "", table_index, num_col, num_row,
                                        font_size, ref table_deleted_count, dong_bd_co_dlieu, so_dong_cho_1_nhom,
                                        para01, para02, para03, para04, para05, server, port, database_name);
                                    }
                                }
                            string sql_execute = string.Format("insert into iwkc_bang_phan_tich_file_word (name, thu_tu_sap_xep , bang_phan_tich_id, full_file, create_date, create_uid) ");
                            sql_execute += string.Format(" values ('{0}', {1}, {2}, '{3}', CURRENT_TIMESTAMP, 1)", only_file_name, order_page, id_bpt, fileName_output);
                            int bang_phan_tich_file_word_id = common_sql.ExecuteExecuteScalarPostgree(sql_execute, server, port, database_name);

                            }
                        }
                        stt_report = stt_report + 1;
                    }
                    stt_bc = stt_bc + 1;
                }
            //mau_bien_ban = "bm03_03_bang_phan_tich_pcr_dinh_luong.docx";
            //result = create_report_nhom_mau_rhd(server, port, database_name, mau_bien_ban,
            //para01, para02, para03, para04, para05,
            //nam_trien_khai, code_ctck, code_dot);
            string sql = string.Format("update iwkc_xu_ly_phan_tich a set state = 'tao_bpt', state_xu_ly = 'done', note = 'process success'" +
                " where a.id = {0}" +
                " ", para05);
            common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
            return result;
        }

        public string create_file_docx_all_template_call_base_dict(Dictionary<string, string> dictRequest)
        {
            log.Info("buoc 0.1");
            string export_type = "docx";
            bool error = false;
            string file_generate = "";
            string filename_export_multi_page = "";
            string file_generate_tempplate = "";
            bool table_dynamic = true;
            bool is_multi_page = false;
            string sresult = "";
            //file_generate = dictRequest["mau_bien_ban"];
            //objResponse.Content = "FALSE~" + file_generate;
            //return Newtonsoft.Json.JsonConvert.SerializeObject(objResponse);
            try
            {
                log.Info("buoc 0.02");
                //dynamic objRequest = common_function.read_request_web_service(dataStream);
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
                    return "FALSE~Khong ton tai ten bao cao trong he thong. Xin vui long kiem tra lai";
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
                    sresult = "TRUE~" + fPdf;
                }
                else if (is_multi_page == true)
                    sresult = "TRUE~" + filename_export_multi_page;
                else
                    sresult = "TRUE~" + file_generate;
            }
            else
                sresult = "FALSE~" + file_generate;
            return sresult;
        }

        public bool create_report_nhom_mau_trang_bia(string server, int port, string database_name, string mau_bien_ban,
string para01, string para02, string para03, string para04, string para05,
string nam_trien_khai, string code_ctck, string code_dot, string url_put_file)
        {
            bool result = true;
            string[] array_mau_bien_ban = mau_bien_ban.Split('.');
            string sql_data_header = "";
            //DataTable data_header = common_sql.GetData(sql_header, server, port, database_name);
            DirectoryInfo dirInput = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TemplateFile"));
            DirectoryInfo dirTemp = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ReportTemp"));
            DirectoryInfo dirOutput = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ReportData/WordFile"));

            string sql_header = string.Format("select a.sql_header, a.id " +
                "from dv_export_doc_config_header a " +
                "where a.table_name = '{0}' ", mau_bien_ban);
            DataTable dt_header = common_sql.GetData(sql_header, server, port, database_name);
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
                return false;
            }
            DataTable data_chtn = common_sql.GetData(sql_data_header, server, port, database_name);
            log.Info("buoc 0.20");
            string sql_field = string.Format("select a.name as replace, a.name_value as value, c.name as type, b.id as export_doc_config_header_id " +
                ", a.repeat_in_loop, a.char_replace_line " +
                "from dv_export_doc_config_detail a " +
                "left join dv_export_doc_config_header b on a.export_doc_config_header_id = b.id " +
                "left join dv_col_type_sql c on a.col_type_sql_id = c.id " +
                "where b.table_name = '{0}' ", mau_bien_ban);
            DataTable dt_field = common_sql.GetData(sql_field, server, port, database_name);

            int spt = data_chtn.Rows.Count;
            int i = 0;
            while (i < spt)
            {
                int j = i;
                bool cont = true;
                DataTable data_bpt = data_chtn.Clone();
                int id_bpt = Convert.ToInt32(data_chtn.Rows[i]["id_bpt"].ToString());
                int madonvi = Convert.ToInt32(data_chtn.Rows[i]["madonvi"].ToString());
                while (j < spt && cont)
                {
                    int id_next = Convert.ToInt32(data_chtn.Rows[j]["id_bpt"].ToString());
                    if (id_bpt == id_next)
                    {
                        DataRow nr = data_chtn.Rows[j];
                        data_bpt.Rows.Add(nr.ItemArray);
                        j = j + 1;
                    }
                    else
                    {
                        cont = false;
                    }
                }
                string time_execute = string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now);
                string fileName_tempalte = string.Format(@"{0}\{1}", dirInput, mau_bien_ban);
                if (madonvi == 10012)
                {
                    int aa = 1;
                }
                string only_file_name = string.Format("{0}_{1}_trang_bia_{2}_{3}_{4}", code_ctck, code_dot, madonvi, time_execute, mau_bien_ban);
                string fileName_output = string.Format(@"{0}\{1}", url_put_file, only_file_name);
                System.IO.File.Copy(fileName_tempalte, fileName_output, true);
                result = replace_table_trang_bia(data_bpt, dt_field, fileName_output, 0, 5, false);

                if (result == true)
                {
                    string sql_execute = string.Format("update iwkc_bang_phan_tich set url_trang_bia_bpt = '{0}' where id = {1}", fileName_output, id_bpt);
                    common_sql.ExecuteExecuteScalarPostgree(sql_execute, server, port, database_name);
                }
                i = j;
            }

            return result;
        }

        public bool replace_table_trang_bia(System.Data.DataTable dt_detail, System.Data.DataTable dt_field, string mau_bien_ban,
        int stt_table, int total_row_template, bool replace_image)
        {
            // Modify to suit your machine:
            using (Novacode.DocX dDocument = Novacode.DocX.Load(mau_bien_ban))
            {
                ///điền thông tin không lặp lại
                DataRow row = dt_detail.Rows[0];
                string full_file_chart = "";
                if (replace_image)
                {
                    full_file_chart = dt_detail.Rows[0]["full_file_chart"].ToString();
                }
                int i;
                for (i = 0; i < dt_field.Rows.Count; i++)
                {
                    string field_replace = dt_field.Rows[i]["replace"].ToString();
                    string s_field_value = dt_field.Rows[i]["value"].ToString();
                    string field_type = dt_field.Rows[i]["type"].ToString();
                    bool repeat_in_loop = false;
                    if (dt_field.Rows[i]["repeat_in_loop"].ToString() != "")
                        repeat_in_loop = Convert.ToBoolean(dt_field.Rows[i]["repeat_in_loop"].ToString());
                    string char_replace_line = dt_field.Rows[i]["char_replace_line"].ToString();
                    if (repeat_in_loop == false)
                    {
                        string value = row[s_field_value].ToString();
                        if (char_replace_line != "")
                        {
                            value = value.Replace(char_replace_line, "\n");
                        }
                        if (field_type == "date_t")
                        {
                            dDocument.ReplaceText("<" + field_replace + ">", Convert.ToDateTime(value).ToString("dd/MM/yyyy"));
                        }
                        else if (field_type == "number")
                        {
                            dDocument.ReplaceText("<" + field_replace + ">", common_function.format_num_to_string(Convert.ToDouble(value).ToString(), ".", false));
                        }
                        else
                        {
                            dDocument.ReplaceText("<" + field_replace + ">", value.Trim());
                            dDocument.ReplaceText("<" + field_replace.ToUpper() + ">", value.Trim().ToUpper());
                        }
                    }

                }

                dDocument.Save();
            }
            
            return true;
        }
        public bool create_report_nhom_mau_ket_luan(string server, int port, string database_name, string mau_bien_ban,
string para01, string para02, string para03, string para04, string para05,
string nam_trien_khai, string code_ctck, string code_dot, string url_put_file)
        {
            bool result = true;
            string[] array_mau_bien_ban = mau_bien_ban.Split('.');
            string mau_bb_1 = "nhom_mau_ket_luan_chtn_bpt";
            string mau_bb_2 = "nhom_mau_ket_luan_abo_bpt";
            string mau_bb_3 = "nhom_mau_ket_luan_rhd_bpt";
            string sql_all = "select a.id as id_bpt, a.code_don_vi madonvi from iwkc_bang_phan_tich a where dot_header_id = para01";
            sql_all = sql_all.Replace("para01", para01);
            DataTable data_all = common_sql.GetData(sql_all, server, port, database_name);
            //string sql_data_header = "";
            ////DataTable data_header = common_sql.GetData(sql_header, server, port, database_name);
            //string sql_header = string.Format("select a.sql_header, a.id " +
            //    "from dv_export_doc_config_header a " +
            //    "where a.table_name = '{0}' and name = '{1}'", mau_bien_ban, mau_bb_1);
            //DataTable dt_header = common_sql.GetData(sql_header, server, port, database_name);
            //if (dt_header.Rows.Count > 0)
            //{
            //    sql_data_header = dt_header.Rows[0]["sql_header"].ToString();
            //    sql_data_header = sql_data_header.Replace("para01", para01);
            //    sql_data_header = sql_data_header.Replace("para02", para02);
            //    sql_data_header = sql_data_header.Replace("para03", para03);
            //    sql_data_header = sql_data_header.Replace("para04", para04);
            //    sql_data_header = sql_data_header.Replace("para05", para05);
            //}
            //else
            //{
            //    return false;
            //}
            //DataTable data_chtn = common_sql.GetData(sql_data_header, server, port, database_name);
            //log.Info("buoc 0.20");
            //string sql_field = string.Format("select a.name as replace, a.name_value as value, c.name as type, b.id as export_doc_config_header_id " +
            //    ", a.repeat_in_loop, a.char_replace_line " +
            //    "from dv_export_doc_config_detail a " +
            //    "left join dv_export_doc_config_header b on a.export_doc_config_header_id = b.id " +
            //    "left join dv_col_type_sql c on a.col_type_sql_id = c.id " +
            //    "where b.table_name = '{0}' and b.name = '{1}'", mau_bien_ban, mau_bb_1);
            //DataTable dt_field = common_sql.GetData(sql_field, server, port, database_name);

            DirectoryInfo dirInput = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TemplateFile"));
            int spt = data_all.Rows.Count;
            int i = 0;
            while (i < spt)
            {
                int j = i;
                int id_bpt = Convert.ToInt32(data_all.Rows[i]["id_bpt"].ToString());
                int madonvi = Convert.ToInt32(data_all.Rows[i]["madonvi"].ToString());
                bool cont = true;
                ///// Thưcj hiện phần chtn               
                string time_execute = string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now);
                string fileName_tempalte = string.Format(@"{0}\{1}", dirInput, mau_bien_ban);
                string only_file_name = string.Format("{0}_{1}_ket_luan_{2}_{3}_{4}", code_ctck, code_dot, madonvi, time_execute, mau_bien_ban);
                string fileName_output = string.Format(@"{0}\{1}", url_put_file, only_file_name);
                System.IO.File.Copy(fileName_tempalte, fileName_output, true);
                int stt_table = 0;

                //// Thực hiện thay thế bảng total chtn
                string sql_header_thiet_bi = string.Format("select a.sql_header, a.id " +
                    "from dv_export_doc_config_header a " +
                    "where a.table_name = '{0}' and name = '{1}'", mau_bien_ban, mau_bb_1);
                DataTable dt_header_thiet_bi = common_sql.GetData(sql_header_thiet_bi, server, port, database_name);
                if (dt_header_thiet_bi.Rows.Count > 0)
                {
                    sql_header_thiet_bi = dt_header_thiet_bi.Rows[0]["sql_header"].ToString();
                    sql_header_thiet_bi = sql_header_thiet_bi.Replace("para01", para01);
                    sql_header_thiet_bi = sql_header_thiet_bi.Replace("para02", para02);
                    sql_header_thiet_bi = sql_header_thiet_bi.Replace("para03", para03);
                    sql_header_thiet_bi = sql_header_thiet_bi.Replace("para04", para04);
                    sql_header_thiet_bi = sql_header_thiet_bi.Replace("para05", para05);
                    sql_header_thiet_bi = sql_header_thiet_bi.Replace("para06", id_bpt.ToString());
                }
                else
                {
                    return false;
                }
                DataTable data_thiet_bi = common_sql.GetData(sql_header_thiet_bi, server, port, database_name);
                log.Info("buoc 0.20");
                string sql_field_thiet_bi = string.Format("select a.name as replace, a.name_value as value, c.name as type, b.id as export_doc_config_header_id " +
                    ", a.repeat_in_loop, a.char_replace_line " +
                    "from dv_export_doc_config_detail a " +
                    "left join dv_export_doc_config_header b on a.export_doc_config_header_id = b.id " +
                    "left join dv_col_type_sql c on a.col_type_sql_id = c.id " +
                    "where b.table_name = '{0}' and b.name = '{1}'", mau_bien_ban, mau_bb_2);
                DataTable dt_field_thiet_bi = common_sql.GetData(sql_field_thiet_bi, server, port, database_name);
                result = replace_table_ket_luan(data_thiet_bi, dt_field_thiet_bi, fileName_output, stt_table, 5, false);
                if (data_thiet_bi.Rows.Count > 0)
                {
                    stt_table++;
                }
                // thục hein phan ABO
                sql_header_thiet_bi = string.Format("select a.sql_header, a.id " +
                    "from dv_export_doc_config_header a " +
                    "where a.table_name = '{0}' and name = '{1}'", mau_bien_ban, mau_bb_2);
                dt_header_thiet_bi = common_sql.GetData(sql_header_thiet_bi, server, port, database_name);
                if (dt_header_thiet_bi.Rows.Count > 0)
                {
                    sql_header_thiet_bi = dt_header_thiet_bi.Rows[0]["sql_header"].ToString();
                    sql_header_thiet_bi = sql_header_thiet_bi.Replace("para01", para01);
                    sql_header_thiet_bi = sql_header_thiet_bi.Replace("para02", para02);
                    sql_header_thiet_bi = sql_header_thiet_bi.Replace("para03", para03);
                    sql_header_thiet_bi = sql_header_thiet_bi.Replace("para04", para04);
                    sql_header_thiet_bi = sql_header_thiet_bi.Replace("para05", para05);
                    sql_header_thiet_bi = sql_header_thiet_bi.Replace("para06", id_bpt.ToString());
                }
                else
                {
                    return false;
                }
                data_thiet_bi = common_sql.GetData(sql_header_thiet_bi, server, port, database_name);
                log.Info("buoc 0.20");
                sql_field_thiet_bi = string.Format("select a.name as replace, a.name_value as value, c.name as type, b.id as export_doc_config_header_id " +
                    ", a.repeat_in_loop, a.char_replace_line " +
                    "from dv_export_doc_config_detail a " +
                    "left join dv_export_doc_config_header b on a.export_doc_config_header_id = b.id " +
                    "left join dv_col_type_sql c on a.col_type_sql_id = c.id " +
                    "where b.table_name = '{0}' and b.name = '{1}'", mau_bien_ban, mau_bb_2);
                dt_field_thiet_bi = common_sql.GetData(sql_field_thiet_bi, server, port, database_name);
                result = replace_table_ket_luan(data_thiet_bi, dt_field_thiet_bi, fileName_output, stt_table, 5, false);
                if (data_thiet_bi.Rows.Count > 0)
                {
                    stt_table++;
                }

                // thục hein phan RHD
                sql_header_thiet_bi = string.Format("select a.sql_header, a.id " +
                    "from dv_export_doc_config_header a " +
                    "where a.table_name = '{0}' and name = '{1}'", mau_bien_ban, mau_bb_3);
                dt_header_thiet_bi = common_sql.GetData(sql_header_thiet_bi, server, port, database_name);
                if (dt_header_thiet_bi.Rows.Count > 0)
                {
                    sql_header_thiet_bi = dt_header_thiet_bi.Rows[0]["sql_header"].ToString();
                    sql_header_thiet_bi = sql_header_thiet_bi.Replace("para01", para01);
                    sql_header_thiet_bi = sql_header_thiet_bi.Replace("para02", para02);
                    sql_header_thiet_bi = sql_header_thiet_bi.Replace("para03", para03);
                    sql_header_thiet_bi = sql_header_thiet_bi.Replace("para04", para04);
                    sql_header_thiet_bi = sql_header_thiet_bi.Replace("para05", para05);
                    sql_header_thiet_bi = sql_header_thiet_bi.Replace("para06", id_bpt.ToString());
                }
                else
                {
                    return false;
                }
                data_thiet_bi = common_sql.GetData(sql_header_thiet_bi, server, port, database_name);
                log.Info("buoc 0.20");
                sql_field_thiet_bi = string.Format("select a.name as replace, a.name_value as value, c.name as type, b.id as export_doc_config_header_id " +
                    ", a.repeat_in_loop, a.char_replace_line " +
                    "from dv_export_doc_config_detail a " +
                    "left join dv_export_doc_config_header b on a.export_doc_config_header_id = b.id " +
                    "left join dv_col_type_sql c on a.col_type_sql_id = c.id " +
                    "where b.table_name = '{0}' and b.name = '{1}'", mau_bien_ban, mau_bb_3);
                dt_field_thiet_bi = common_sql.GetData(sql_field_thiet_bi, server, port, database_name);
                result = replace_table_ket_luan(data_thiet_bi, dt_field_thiet_bi, fileName_output, stt_table, 5, false);

                if (result == true)
                {
                    string sql_execute = string.Format("insert into iwkc_bang_phan_tich_file_word (name, thu_tu_sap_xep , bang_phan_tich_id, full_file, create_date, create_uid) ");
                    sql_execute += string.Format(" values ('{0}', {1}, {2}, '{3}', CURRENT_TIMESTAMP, 1)", only_file_name, 4, id_bpt, fileName_output);
                    int bang_phan_tich_file_word_id = common_sql.ExecuteExecuteScalarPostgree(sql_execute, server, port, database_name);
                }
                i = i + 1;
            }

            return result;
        }
        public bool replace_table_ket_luan(System.Data.DataTable dt_detail, System.Data.DataTable dt_field, string mau_bien_ban,
int stt_table, int total_row_template, bool replace_image)
        {
            // Modify to suit your machine:
            Novacode.DocX dDocument = Novacode.DocX.Load(mau_bien_ban);
            Novacode.Table t = dDocument.Tables[stt_table];
            int so_luong_mau = dt_detail.Rows.Count;
            int i;
            bool bresult = true;
            if (dt_detail.Rows.Count == 0 )
            {
                t.Remove();
                bresult = true;
            }
            else
            {
                if (so_luong_mau < total_row_template)
                {
                    int start_i = so_luong_mau + 2;
                    int end_i = total_row_template + 2;
                    for (i = start_i; i < end_i; i++)
                    {
                        t.Rows[start_i].Remove();
                    }
                }
            }
            ///điền thông tin không lặp lại
            if (dt_detail.Rows.Count > 0)
            {
                DataRow row = dt_detail.Rows[0];
                string full_file_chart = "";
                if (replace_image)
                {
                    full_file_chart = dt_detail.Rows[0]["full_file_chart"].ToString();
                }
                for (i = 0; i < dt_field.Rows.Count; i++)
                {
                    string field_replace = dt_field.Rows[i]["replace"].ToString();
                    string s_field_value = dt_field.Rows[i]["value"].ToString();
                    string field_type = dt_field.Rows[i]["type"].ToString();
                    bool repeat_in_loop = false;
                    if (dt_field.Rows[i]["repeat_in_loop"].ToString() != "")
                        repeat_in_loop = Convert.ToBoolean(dt_field.Rows[i]["repeat_in_loop"].ToString());
                    string char_replace_line = dt_field.Rows[i]["char_replace_line"].ToString();
                    if (repeat_in_loop == false)
                    {
                        string value = row[s_field_value].ToString();
                        if (char_replace_line != "")
                        {
                            value = value.Replace(char_replace_line, "\n");
                        }
                        if (field_type == "date_t")
                        {
                            dDocument.ReplaceText("<" + field_replace + ">", Convert.ToDateTime(value).ToString("dd/MM/yyyy"));
                        }
                        else if (field_type == "number")
                        {
                            dDocument.ReplaceText("<" + field_replace + ">", common_function.format_num_to_string(Convert.ToDouble(value).ToString(), ".", false));
                        }
                        else
                        {
                            dDocument.ReplaceText("<" + field_replace + ">", value.Trim());
                            dDocument.ReplaceText("<" + field_replace.ToUpper() + ">", value.Trim().ToUpper());
                        }
                    }

                }

                //điền thông tin lặp lại
                for (i = 1; i < so_luong_mau + 1; i++)
                {
                    row = dt_detail.Rows[i - 1];
                    for (int j = 0; j < dt_field.Rows.Count; j++)
                    {
                        string field_replace = dt_field.Rows[j]["replace"].ToString();
                        string s_field_value = dt_field.Rows[j]["value"].ToString();
                        string field_type = dt_field.Rows[j]["type"].ToString();
                        bool repeat_in_loop = false;
                        if (dt_field.Rows[j]["repeat_in_loop"].ToString() != "")
                            repeat_in_loop = Convert.ToBoolean(dt_field.Rows[j]["repeat_in_loop"].ToString());
                        string char_replace_line = dt_field.Rows[j]["char_replace_line"].ToString();
                        if (repeat_in_loop == true)
                        {
                            string value = row[s_field_value].ToString();
                            if (char_replace_line != "")
                            {
                                value = value.Replace(char_replace_line, "\n");
                            }
                            if (field_type == "date_t")
                            {
                                dDocument.ReplaceText("<" + field_replace + string.Format("_{0:D2}>", i), Convert.ToDateTime(value).ToString("dd/MM/yyyy"));
                            }
                            else if (field_type == "number")
                            {
                                dDocument.ReplaceText("<" + field_replace + string.Format("_{0:D2}>", i), common_function.format_num_to_string(Convert.ToDouble(value).ToString(), ".", false));
                            }
                            else
                            {
                                dDocument.ReplaceText("<" + field_replace + string.Format("_{0:D2}>", i), value.Trim());
                                dDocument.ReplaceText("<" + field_replace.ToUpper() + string.Format("_{0:D2}>", i), value.Trim().ToUpper());
                            }
                        }

                    }

                }

                if (replace_image)
                {
                    for (int f = 0; f < dDocument.Images.Count; f++) //Loop through the images of the document
                    {
                        Novacode.Image imo = dDocument.Images[f]; //Get image of the docuemnt
                        if (imo.Id == "rId8") //Check the id
                        {
                            using (System.Drawing.Image newImg = System.Drawing.Image.FromFile(string.Format(@"{0}", full_file_chart))) //Load the new image for replacement
                            {
                                System.Drawing.Bitmap bMa = new System.Drawing.Bitmap(imo.GetStream(FileMode.Open, FileAccess.ReadWrite));
                                System.Drawing.Graphics graf = System.Drawing.Graphics.FromImage(bMa);
                                graf.Clear(System.Drawing.Color.White); //Set the image of the document all white

                                //Below we insert our new image over the one in the document
                                //We might need to change the image size to fit the area of our existing image
                                //If that were the case we give a function to resize images
                                //System.Drawing.Image newResizeImg = meths.ResizeImage(newImg, newWidth, newHeight);

                                //Below we set the point(0, 0) to overlap the new image from the top left corner
                                graf.DrawImage(newImg, new System.Drawing.Rectangle(new System.Drawing.Point(0, 0), newImg.Size),
                                new System.Drawing.Rectangle(new System.Drawing.Point(), newImg.Size), System.Drawing.GraphicsUnit.Point);
                                bMa.Save(imo.GetStream(FileMode.Create, FileAccess.Write), System.Drawing.Imaging.ImageFormat.Bmp);
                            }

                        }
                    }
                }
            }
            dDocument.Save();
            dDocument.Dispose();
            return bresult;
        }
       
        public bool create_report_nhom_mau_rhd(string server, int port, string database_name, string mau_bien_ban,
    string para01, string para02, string para03, string para04, string para05,
    string nam_trien_khai, string code_ctck, string code_dot, string url_put_file)
        {
            bool result = true;
            string[] array_mau_bien_ban = mau_bien_ban.Split('.');
            string mau_bb_1 = "nhom_mau_rhd_bpt_ket_qua_mau";
            string mau_bb_2 = "nhom_mau_rhd_bpt_thiet_bi";
            string sql_data_header = "";
            //DataTable data_header = common_sql.GetData(sql_header, server, port, database_name);
            string sql_header = string.Format("select a.sql_header, a.id " +
                "from dv_export_doc_config_header a " +
                "where a.table_name = '{0}' and name = '{1}'", mau_bien_ban, mau_bb_1);
            DataTable dt_header = common_sql.GetData(sql_header, server, port, database_name);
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
                return false;
            }
            DataTable data_chtn = common_sql.GetData(sql_data_header, server, port, database_name);
            log.Info("buoc 0.20");
            string sql_field = string.Format("select a.name as replace, a.name_value as value, c.name as type, b.id as export_doc_config_header_id " +
                ", a.repeat_in_loop, a.char_replace_line " +
                "from dv_export_doc_config_detail a " +
                "left join dv_export_doc_config_header b on a.export_doc_config_header_id = b.id " +
                "left join dv_col_type_sql c on a.col_type_sql_id = c.id " +
                "where b.table_name = '{0}' and b.name = '{1}'", mau_bien_ban, mau_bb_1);
            DataTable dt_field = common_sql.GetData(sql_field, server, port, database_name);

            DirectoryInfo dirInput = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TemplateFile"));
            int spt = data_chtn.Rows.Count;
            int i = 0;
            while (i < spt)
            {
                int j = i;
                bool cont = true;
                DataTable data_bpt = data_chtn.Clone();
                int id_bpt = Convert.ToInt32(data_chtn.Rows[i]["id_bpt"].ToString());
                int madonvi = Convert.ToInt32(data_chtn.Rows[i]["madonvi"].ToString());
                   
                string dot_detail_id = data_chtn.Rows[i]["dot_detail_id"].ToString();
                while (j < spt && cont)
                {
                    int id_next = Convert.ToInt32(data_chtn.Rows[j]["id_bpt"].ToString());
                    if (id_bpt == id_next)
                    {
                        DataRow nr = data_chtn.Rows[j];
                        data_bpt.Rows.Add(nr.ItemArray);
                        j = j + 1;
                    }
                    else
                    {
                        cont = false;
                    }
                }
                string time_execute = string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now);
                string fileName_tempalte = string.Format(@"{0}\{1}", dirInput, mau_bien_ban);
                string only_file_name = string.Format("{0}_{1}_rhd_{2}_{3}_{4}", code_ctck, code_dot, madonvi, time_execute, mau_bien_ban);
                string fileName_output = string.Format(@"{0}\{1}", url_put_file, only_file_name);
                System.IO.File.Copy(fileName_tempalte, fileName_output, true);
                result = replace_table_abo_kq(data_bpt, dt_field, fileName_output, 1, 5, true);
                //// Thực hiện thay thế bảng total
                string sql_header_thiet_bi = string.Format("select a.sql_header, a.id " +
                    "from dv_export_doc_config_header a " +
                    "where a.table_name = '{0}' and name = '{1}'", mau_bien_ban, mau_bb_2);
                DataTable dt_header_thiet_bi = common_sql.GetData(sql_header_thiet_bi, server, port, database_name);
                if (dt_header_thiet_bi.Rows.Count > 0)
                {
                    sql_header_thiet_bi = dt_header_thiet_bi.Rows[0]["sql_header"].ToString();
                    sql_header_thiet_bi = sql_header_thiet_bi.Replace("para06", dot_detail_id);
                }
                else
                {
                    return false;
                }
                DataTable data_thiet_bi = common_sql.GetData(sql_header_thiet_bi, server, port, database_name);
                log.Info("buoc 0.20");
                string sql_field_thiet_bi = string.Format("select a.name as replace, a.name_value as value, c.name as type, b.id as export_doc_config_header_id " +
                    ", a.repeat_in_loop, a.char_replace_line " +
                    "from dv_export_doc_config_detail a " +
                    "left join dv_export_doc_config_header b on a.export_doc_config_header_id = b.id " +
                    "left join dv_col_type_sql c on a.col_type_sql_id = c.id " +
                    "where b.table_name = '{0}' and b.name = '{1}'", mau_bien_ban, mau_bb_2);
                DataTable dt_field_thiet_bi = common_sql.GetData(sql_field_thiet_bi, server, port, database_name);
                result = replace_table_abo_kq(data_thiet_bi, dt_field_thiet_bi, fileName_output, 0, 10, false);

                if (result == true)
                {
                    string sql_execute = string.Format("insert into iwkc_bang_phan_tich_file_word (name, thu_tu_sap_xep , bang_phan_tich_id, full_file, create_date, create_uid) ");
                    sql_execute += string.Format(" values ('{0}', {1}, {2}, '{3}', CURRENT_TIMESTAMP, 1)", only_file_name, 3, id_bpt, fileName_output);
                    int bang_phan_tich_file_word_id = common_sql.ExecuteExecuteScalarPostgree(sql_execute, server, port, database_name);
                }
                i = j;
            }

            return result;
        }
                
        public bool create_report_nhom_mau_abo(string server, int port, string database_name, string mau_bien_ban,
string para01, string para02, string para03, string para04, string para05,
string nam_trien_khai, string code_ctck, string code_dot, string url_put_file)
        {
            bool result = true;
            string[] array_mau_bien_ban = mau_bien_ban.Split('.');
            string mau_bb_1 = "nhom_mau_abo_bpt_ket_qua_mau";
            string mau_bb_2 = "nhom_mau_abo_bpt_thiet_bi";
            string sql_data_header = "";
            //DataTable data_header = common_sql.GetData(sql_header, server, port, database_name);
            string sql_header = string.Format("select a.sql_header, a.id " +
                "from dv_export_doc_config_header a " +
                "where a.table_name = '{0}' and name = '{1}'", mau_bien_ban, mau_bb_1);
            DataTable dt_header = common_sql.GetData(sql_header, server, port, database_name);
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
                return false;
            }
            DataTable data_chtn = common_sql.GetData(sql_data_header, server, port, database_name);
            log.Info("buoc 0.20");
            string sql_field = string.Format("select a.name as replace, a.name_value as value, c.name as type, b.id as export_doc_config_header_id " +
                ", a.repeat_in_loop, a.char_replace_line " +
                "from dv_export_doc_config_detail a " +
                "left join dv_export_doc_config_header b on a.export_doc_config_header_id = b.id " +
                "left join dv_col_type_sql c on a.col_type_sql_id = c.id " +
                "where b.table_name = '{0}' and b.name = '{1}'", mau_bien_ban, mau_bb_1);
            DataTable dt_field = common_sql.GetData(sql_field, server, port, database_name);

            DirectoryInfo dirInput = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TemplateFile"));
            int spt = data_chtn.Rows.Count;
            int i = 0;
            while (i < spt)
            {
                int j = i;
                bool cont = true;
                DataTable data_bpt = data_chtn.Clone();
                int id_bpt = Convert.ToInt32(data_chtn.Rows[i]["id_bpt"].ToString());
                int madonvi = Convert.ToInt32(data_chtn.Rows[i]["madonvi"].ToString());
                string dot_detail_id = data_chtn.Rows[i]["dot_detail_id"].ToString();
                while (j < spt && cont)
                {
                    int id_next = Convert.ToInt32(data_chtn.Rows[j]["id_bpt"].ToString());
                    if (id_bpt == id_next)
                    {
                        DataRow nr = data_chtn.Rows[j];
                        data_bpt.Rows.Add(nr.ItemArray);
                        j = j + 1;
                    }
                    else
                    {
                        cont = false;
                    }
                }
                string time_execute = string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now);
                string fileName_tempalte = string.Format(@"{0}\{1}", dirInput, mau_bien_ban);
                string only_file_name = string.Format("{0}_{1}_abo_{2}_{3}_{4}", code_ctck, code_dot, madonvi, time_execute, mau_bien_ban);
                string fileName_output = string.Format(@"{0}\{1}", url_put_file, only_file_name);
                System.IO.File.Copy(fileName_tempalte, fileName_output, true);
                result = replace_table_abo_kq(data_bpt, dt_field, fileName_output, 1, 5, true);
                //// Thực hiện thay thế bảng total
                string sql_header_thiet_bi = string.Format("select a.sql_header, a.id " +
                    "from dv_export_doc_config_header a " +
                    "where a.table_name = '{0}' and name = '{1}'", mau_bien_ban, mau_bb_2);
                DataTable dt_header_thiet_bi = common_sql.GetData(sql_header_thiet_bi, server, port, database_name);
                if (dt_header_thiet_bi.Rows.Count > 0)
                {
                    sql_header_thiet_bi = dt_header_thiet_bi.Rows[0]["sql_header"].ToString();
                    sql_header_thiet_bi = sql_header_thiet_bi.Replace("para06", dot_detail_id);
                }
                else
                {
                    return false;
                }
                DataTable data_thiet_bi = common_sql.GetData(sql_header_thiet_bi, server, port, database_name);
                log.Info("buoc 0.20");
                string sql_field_thiet_bi = string.Format("select a.name as replace, a.name_value as value, c.name as type, b.id as export_doc_config_header_id " +
                    ", a.repeat_in_loop, a.char_replace_line " +
                    "from dv_export_doc_config_detail a " +
                    "left join dv_export_doc_config_header b on a.export_doc_config_header_id = b.id " +
                    "left join dv_col_type_sql c on a.col_type_sql_id = c.id " +
                    "where b.table_name = '{0}' and b.name = '{1}'", mau_bien_ban, mau_bb_2);
                DataTable dt_field_thiet_bi = common_sql.GetData(sql_field_thiet_bi, server, port, database_name);
                result = replace_table_abo_kq(data_thiet_bi, dt_field_thiet_bi, fileName_output, 0, 10, false);

                if (result == true)
                {
                    string sql_execute = string.Format("insert into iwkc_bang_phan_tich_file_word (name, thu_tu_sap_xep , bang_phan_tich_id, full_file, create_date, create_uid) ");
                    sql_execute += string.Format(" values ('{0}', {1}, {2}, '{3}', CURRENT_TIMESTAMP, 1)", only_file_name, 2, id_bpt, fileName_output);
                    int bang_phan_tich_file_word_id = common_sql.ExecuteExecuteScalarPostgree(sql_execute, server, port, database_name);
                }
                i = j;
            }

            return result;
        }

        public bool create_report_pcr_dinh_tinh(string server, int port, string database_name, string mau_bien_ban,
            string mau_bb_1,
            string para01, string para02, string para03, string para04, string para05,
            string nam_trien_khai, string code_ctck, string code_dot, string url_put_file)
        {
            bool result = true;
            string[] array_mau_bien_ban = mau_bien_ban.Split('.');
            //string mau_bb_2 = "nhom_mau_abo_bpt_thiet_bi";
            string sql_data_header = "";
            //DataTable data_header = common_sql.GetData(sql_header, server, port, database_name);
            string sql_header = string.Format("select a.sql_header, a.id, a.order_page " +
                "from dv_export_doc_config_header a " +
                "where a.table_name = '{0}' and name = '{1}'", mau_bien_ban, mau_bb_1);
            DataTable dt_header = common_sql.GetData(sql_header, server, port, database_name);
            int order_page = 0;
            if (dt_header.Rows.Count > 0)
            {
                sql_data_header = dt_header.Rows[0]["sql_header"].ToString();
                sql_data_header = sql_data_header.Replace("para01", para01);
                sql_data_header = sql_data_header.Replace("para02", para02);
                sql_data_header = sql_data_header.Replace("para03", para03);
                sql_data_header = sql_data_header.Replace("para04", para04);
                sql_data_header = sql_data_header.Replace("para05", para05);
                order_page = Convert.ToInt32(dt_header.Rows[0]["order_page"].ToString());
            }
            else
            {
                return false;
            }
            DataTable data_report = common_sql.GetData(sql_data_header, server, port, database_name);
            log.Info("buoc 0.20");
            string sql_field = string.Format("select a.name as replace, a.name_value as value, c.name as type, b.id as export_doc_config_header_id " +
                ", a.repeat_in_loop, a.char_replace_line " +
                "from dv_export_doc_config_detail a " +
                "left join dv_export_doc_config_header b on a.export_doc_config_header_id = b.id " +
                "left join dv_col_type_sql c on a.col_type_sql_id = c.id " +
                "where b.table_name = '{0}' and b.name = '{1}'", mau_bien_ban, mau_bb_1);
            DataTable dt_field = common_sql.GetData(sql_field, server, port, database_name);
            DirectoryInfo dirInput = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TemplateFile"));
            int spt = data_report.Rows.Count;
            int i = 0;
            while (i < spt)
            {
                int j = i;
                bool cont = true;
                DataTable data_bpt = data_report.Clone();
                int id_bpt = Convert.ToInt32(data_report.Rows[i]["id_bpt"].ToString());
                int madonvi = Convert.ToInt32(data_report.Rows[i]["madonvi"].ToString());

                string dot_detail_id = data_report.Rows[i]["dot_detail_id"].ToString();
                string thiet_bi_id = data_report.Rows[i]["thiet_bi_id"].ToString();
                int sl_trong_cung_bpt = 0;
                while (j < spt && cont)
                {
                    int id_next = Convert.ToInt32(data_report.Rows[j]["id_bpt"].ToString());
                    dot_detail_id = data_report.Rows[j]["dot_detail_id"].ToString();
                    if (id_bpt == id_next)
                    {
                        DataRow nr = data_report.Rows[j];
                        bool has_tb = false;
                        string full_file_chart_tb = "";
                        string sql = string.Format("select a.file_name_chart, a.full_file_chart " +
                            " from iwkc_xl_mau_ket_qua_thong_so_mode a " +
                            " left join iwkc_thong_so b on a.thong_so_id = b.id" +
                            " where a.dot_detail_id = {0} " +
                            " and b.code = 'pcr_dt'" +
                            " and (a.thiet_bi_id = {1} or '{1}' = any(string_to_array(a.lst_thiet_bi_id, ';')))" +
                            " and a.lv_xl = '3'", dot_detail_id, thiet_bi_id);
                        DataTable data = common_sql.GetData(sql, server, port, database_name);
                        if (data.Rows.Count > 0)
                        {
                            has_tb = true;
                            full_file_chart_tb = data.Rows[0]["full_file_chart"].ToString();
                        }

                        string time_execute = string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now);
                        string fileName_tempalte = string.Format(@"{0}\{1}", dirInput, mau_bien_ban);
                        string only_file_name = string.Format("{0}_{1}_abo_{2}_{3}_{4}", code_ctck, code_dot, madonvi, time_execute, mau_bien_ban);
                        string fileName_output = string.Format(@"{0}\{1}", url_put_file, only_file_name);
                        System.IO.File.Copy(fileName_tempalte, fileName_output, true);
                        result = replace_table_pcr_dinh_tinh_kq(nr, dt_field, fileName_output, 1, 5, true, "", server, port, database_name, full_file_chart_tb);
                        if (result == true)
                        {
                            string sql_execute = string.Format("insert into iwkc_bang_phan_tich_file_word (name, thu_tu_sap_xep , bang_phan_tich_id, full_file, create_date, create_uid) ");
                            sql_execute += string.Format(" values ('{0}', {1}, {2}, '{3}', CURRENT_TIMESTAMP, 1)", only_file_name, order_page * 10 + sl_trong_cung_bpt, id_bpt, fileName_output);
                            int bang_phan_tich_file_word_id = common_sql.ExecuteExecuteScalarPostgree(sql_execute, server, port, database_name);
                            sl_trong_cung_bpt++;
                        }
                        j = j + 1;
                    }
                    else
                    {
                        cont = false;
                    }
                }
                i = j;
            }

            return result;
        }

        public bool create_report_pcr_dinh_luong(string server, int port, string database_name, string mau_bien_ban,
            string mau_bb_1,
            string para01, string para02, string para03, string para04, string para05,
            string nam_trien_khai, string code_ctck, string code_dot, string url_put_file)
        {
            bool result = true;
            string[] array_mau_bien_ban = mau_bien_ban.Split('.');
            //string mau_bb_2 = "nhom_mau_abo_bpt_thiet_bi";
            string sql_data_header = "";
            //DataTable data_header = common_sql.GetData(sql_header, server, port, database_name);
            string sql_header = string.Format("select a.sql_header, a.id, a.order_page " +
                "from dv_export_doc_config_header a " +
                "where a.table_name = '{0}' and name = '{1}'", mau_bien_ban, mau_bb_1);
            DataTable dt_header = common_sql.GetData(sql_header, server, port, database_name);
            int order_page = 0;
            if (dt_header.Rows.Count > 0)
            {
                sql_data_header = dt_header.Rows[0]["sql_header"].ToString();
                sql_data_header = sql_data_header.Replace("para01", para01);
                sql_data_header = sql_data_header.Replace("para02", para02);
                sql_data_header = sql_data_header.Replace("para03", para03);
                sql_data_header = sql_data_header.Replace("para04", para04);
                sql_data_header = sql_data_header.Replace("para05", para05);
                order_page = Convert.ToInt32(dt_header.Rows[0]["order_page"].ToString());
            }
            else
            {
                return false;
            }
            DataTable data_report = common_sql.GetData(sql_data_header, server, port, database_name);
            log.Info("buoc 0.20");
            string sql_field = string.Format("select a.name as replace, a.name_value as value, c.name as type, b.id as export_doc_config_header_id " +
                ", a.repeat_in_loop, a.char_replace_line " +
                "from dv_export_doc_config_detail a " +
                "left join dv_export_doc_config_header b on a.export_doc_config_header_id = b.id " +
                "left join dv_col_type_sql c on a.col_type_sql_id = c.id " +
                "where b.table_name = '{0}' and b.name = '{1}'", mau_bien_ban, mau_bb_1);
            DataTable dt_field = common_sql.GetData(sql_field, server, port, database_name);

            DirectoryInfo dirInput = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TemplateFile"));
            int spt = data_report.Rows.Count;
            int i = 0;
            while (i < spt)
            {
                int j = i;
                bool cont = true;
                DataTable data_bpt = data_report.Clone();
                int id_bpt = Convert.ToInt32(data_report.Rows[i]["id_bpt"].ToString());
                int madonvi = Convert.ToInt32(data_report.Rows[i]["madonvi"].ToString());
                string dot_detail_id = data_report.Rows[i]["dot_detail_id"].ToString();
                string thiet_bi_id = data_report.Rows[i]["thiet_bi_id"].ToString();
                string thong_so_id = data_report.Rows[i]["thong_so_id"].ToString();
                int sl_trong_cung_bpt = 0;
                while (j < spt && cont)
                {
                    int id_next = Convert.ToInt32(data_report.Rows[j]["id_bpt"].ToString());
                    dot_detail_id = data_report.Rows[j]["dot_detail_id"].ToString();
                    thong_so_id = data_report.Rows[j]["thong_so_id"].ToString();
                    if (id_bpt == id_next)
                    {
                        DataRow nr = data_report.Rows[j];
                        bool has_tb = false;
                        string full_file_chart_tb = "";
                        string sql = string.Format("select a.file_name_chart, a.full_file_chart " +
                            " from iwkc_xl_mau_ket_qua_thong_so_mode a " +
                            " left join iwkc_thong_so b on a.thong_so_id = b.id" +
                            " where a.dot_detail_id = {0} " +
                            " and b.code = 'pcr_dl'" +
                            " and (a.thiet_bi_id = {1} or '{1}' = any(string_to_array(a.lst_thiet_bi_id, ';')))" +
                            " and a.kq_n >= 5" +
                            " and a.lv_xl = '3'", dot_detail_id, thiet_bi_id);
                        DataTable data = common_sql.GetData(sql, server, port, database_name);
                        if (data.Rows.Count > 0)
                        {
                            has_tb = true;
                            full_file_chart_tb = data.Rows[0]["full_file_chart"].ToString();
                        }
                        string mau_bien_ban_cur = "";
                        if (has_tb)
                            mau_bien_ban_cur = mau_bien_ban.Replace("bang_phan_tich_pcr_dinh_luong", "bang_phan_tich_pcr_dinh_luong_have_tb");
                        else
                            mau_bien_ban_cur = mau_bien_ban.Replace("bang_phan_tich_pcr_dinh_luong", "bang_phan_tich_pcr_dinh_luong_donot_tb");

                        string time_execute = string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now);
                        string fileName_tempalte = string.Format(@"{0}\{1}", dirInput, mau_bien_ban_cur);

                        string only_file_name = string.Format("{0}_{1}_abo_{2}_{3}_{4}", code_ctck, code_dot, madonvi, time_execute, mau_bien_ban_cur);
                        string fileName_output = string.Format(@"{0}\{1}", url_put_file, only_file_name);
                        System.IO.File.Copy(fileName_tempalte, fileName_output, true);
                        result = replace_table_pcr_dinh_luong_kq(nr, dt_field, fileName_output, 1, 5, true, full_file_chart_tb, server, port, database_name, id_bpt, thong_so_id);
                        if (result == true)
                        {
                            string sql_execute = string.Format("insert into iwkc_bang_phan_tich_file_word (name, thu_tu_sap_xep , bang_phan_tich_id, full_file, create_date, create_uid) ");
                            sql_execute += string.Format(" values ('{0}', {1}, {2}, '{3}', CURRENT_TIMESTAMP, 1)", only_file_name, order_page * 10 + sl_trong_cung_bpt, id_bpt, fileName_output);
                            int bang_phan_tich_file_word_id = common_sql.ExecuteExecuteScalarPostgree(sql_execute, server, port, database_name);
                            sl_trong_cung_bpt++;
                        }
                        j = j + 1;
                    }
                    else
                    {
                        cont = false;
                    }
                }
                i = j;
            }

            return result;
        }

        public bool create_report_pcr_ghi_chu(string server, int port, string database_name, string mau_bien_ban,
    string mau_bb_1,
    string para01, string para02, string para03, string para04, string para05,
    string nam_trien_khai, string code_ctck, string code_dot, string dot_header_id, string url_put_file)
        {
            bool result = true;
            string[] array_mau_bien_ban = mau_bien_ban.Split('.');
            //string mau_bb_2 = "nhom_mau_abo_bpt_thiet_bi";
            string sql_data_header = "";
            //DataTable data_header = common_sql.GetData(sql_header, server, port, database_name);
            string sql_all_bpt = string.Format("select a.id as id_bpt, " +
                " a.code_don_vi madonvi, h.code ma_ctck, b.code ma_dot, d.code as ky_thuat, " +
                " e.name ten_chuong_trinh, a.dot_header_id" +
                " from iwkc_bang_phan_tich a" +
                " left join iwkc_dot_header b on a.dot_header_id = b.id" +
                " left join iwkc_chuong_trinh_chu_ky h on b.chuong_trinh_chu_ky_id = h.id" +
                " left join iwkc_dang_ky_tb_header c on a.dang_ky_tb_header_id = c.id" +
                " left join iwkc_thiet_bi d on c.thiet_bi_id = d.id" +
                " left join iwkc_chuong_trinh e on h.chuong_trinh_id = e.id" +
                " where" +
                " b.id = {0}" +
                " order by a.code_don_vi" +
                "", dot_header_id);
            DataTable dt_all_bpt = common_sql.GetData(sql_all_bpt, server, port, database_name);
            string sql_header = string.Format("select a.sql_header, a.id, a.order_page " +
                "from dv_export_doc_config_header a " +
                "where a.table_name = '{0}' ", mau_bien_ban);
            DataTable dt_header = common_sql.GetData(sql_header, server, port, database_name);
            int order_page = 0;
            if (dt_header.Rows.Count > 0)
            {
                sql_data_header = dt_header.Rows[0]["sql_header"].ToString();
                order_page = Convert.ToInt32(dt_header.Rows[0]["order_page"].ToString());
            }
            else
            {
                return false;
            }
            DataTable data_report = new DataTable();
            log.Info("buoc 0.20");
            string sql_field = string.Format("select a.name as replace, a.name_value as value, c.name as type, b.id as export_doc_config_header_id " +
                " ,a.convert_dd_so" +
                ", a.repeat_in_loop, a.char_replace_line " +
                "from dv_export_doc_config_detail a " +
                "left join dv_export_doc_config_header b on a.export_doc_config_header_id = b.id " +
                "left join dv_col_type_sql c on a.col_type_sql_id = c.id " +
                "where b.table_name = '{0}' ", mau_bien_ban);
            DataTable dt_field = common_sql.GetData(sql_field, server, port, database_name);

            DirectoryInfo dirInput = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TemplateFile"));
            int spt = dt_all_bpt.Rows.Count;
            int i = 0;
            while (i < spt)
            {
                int j = i;
                bool cont = true;
                int id_bpt = Convert.ToInt32(dt_all_bpt.Rows[i]["id_bpt"].ToString());
                int madonvi = Convert.ToInt32(dt_all_bpt.Rows[i]["madonvi"].ToString());
                string sql_data_header_cur = sql_data_header.Replace("para_bpt_id", id_bpt.ToString());
                sql_data_header_cur = sql_data_header_cur.Replace("para_dot_header_id", dot_header_id);
                data_report = common_sql.GetData(sql_data_header_cur, server, port, database_name);
                while (j < spt && cont && data_report.Rows.Count > 0)
                {
                    int id_next = Convert.ToInt32(dt_all_bpt.Rows[j]["id_bpt"].ToString());
                    if (id_bpt == id_next)
                    {
                        j = j + 1;
                    }
                    else
                    {
                        if (data_report.Rows[0]["ghi_chu"].ToString() != "")
                        {
                            string mau_bien_ban_cur = mau_bien_ban;
                            string time_execute = string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now);
                            string fileName_tempalte = string.Format(@"{0}\{1}", dirInput, mau_bien_ban_cur);
                            string only_file_name = string.Format("{0}_{1}_ghichu_{2}_{3}_{4}", code_ctck, code_dot, madonvi, time_execute, mau_bien_ban_cur);
                            string fileName_output = string.Format(@"{0}\{1}", url_put_file, only_file_name);
                            System.IO.File.Copy(fileName_tempalte, fileName_output, true);
                            bien_ban_docx.cam_co_so_tiet_kiem ObjGenerate = new bien_ban_docx.cam_co_so_tiet_kiem();
                            ObjGenerate.CreateWordDocumentTemplateAll(fileName_output, fileName_output, data_report.Rows[0], dt_field);
                            string sql_execute = string.Format("insert into iwkc_bang_phan_tich_file_word (name, thu_tu_sap_xep , bang_phan_tich_id, full_file, create_date, create_uid) ");
                            sql_execute += string.Format(" values ('{0}', {1}, {2}, '{3}', CURRENT_TIMESTAMP, 1)", only_file_name, order_page, id_bpt, fileName_output);
                            int bang_phan_tich_file_word_id = common_sql.ExecuteExecuteScalarPostgree(sql_execute, server, port, database_name);
                        }
                        cont = false;
                    }
                }
                i = j;
            }

            return result;
        }

        public bool create_report_nhom_mau_chtn(string server, int port, string database_name, string mau_bien_ban,
            string para01, string para02, string para03, string para04, string para05,
            string nam_trien_khai, string code_ctck, string code_dot, string url_put_file)
        {
            bool result = true;
            string[] array_mau_bien_ban = mau_bien_ban.Split('.');
            string sql_data_header = "";
            //DataTable data_header = common_sql.GetData(sql_header, server, port, database_name);
            string sql_header = string.Format("select a.sql_header, a.id " +
                "from dv_export_doc_config_header a " +
                "where a.table_name = '{0}'", mau_bien_ban);
            DataTable dt_header = common_sql.GetData(sql_header, server, port, database_name);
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
                return false;
            }
            DataTable data_chtn = common_sql.GetData(sql_data_header, server, port, database_name);
            log.Info("buoc 0.20");
            string sql_field = string.Format("select a.name as replace, a.name_value as value, c.name as type, b.id as export_doc_config_header_id " +
                ", a.repeat_in_loop, a.char_replace_line " +
                "from dv_export_doc_config_detail a " +
                "left join dv_export_doc_config_header b on a.export_doc_config_header_id = b.id " +
                "left join dv_col_type_sql c on a.col_type_sql_id = c.id " +
                "where b.table_name = '{0}'", mau_bien_ban);
            DataTable dt_field = common_sql.GetData(sql_field, server, port, database_name);

            int spt = data_chtn.Rows.Count;
            int i = 0;
            while (i < spt)
            {
                int j = i;
                bool cont = true;
                DataTable data_bpt = data_chtn.Clone();
                int id_bpt = Convert.ToInt32(data_chtn.Rows[i]["id_bpt"].ToString());
                int madonvi = Convert.ToInt32(data_chtn.Rows[i]["madonvi"].ToString());
                while (j < spt && cont)
                {
                    int id_next = Convert.ToInt32(data_chtn.Rows[j]["id_bpt"].ToString());
                    if (id_bpt == id_next)
                    {
                        DataRow nr = data_chtn.Rows[j];
                        data_bpt.Rows.Add(nr.ItemArray);
                        j = j + 1;
                    }
                    else
                    {
                        cont = false;
                    }
                }
                DirectoryInfo dirInput = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TemplateFile"));
                string time_execute = string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now);
                string fileName_tempalte = string.Format(@"{0}\{1}", dirInput, mau_bien_ban);
                string only_file_name = string.Format("{0}_{1}_chtn_{2}_{3}_{4}", code_ctck, code_dot, madonvi, time_execute, mau_bien_ban);
                string fileName_output = string.Format(@"{0}\{1}", url_put_file, only_file_name);
                System.IO.File.Copy(fileName_tempalte, fileName_output, true);
                result = replace_table_chtn(data_bpt, dt_field, fileName_output, 0, 1);
                if (result == true)
                {
                    string sql_execute = string.Format("insert into iwkc_bang_phan_tich_file_word (name, thu_tu_sap_xep , bang_phan_tich_id, full_file, create_date, create_uid) ");
                    sql_execute += string.Format(" values ('{0}', {1}, {2}, '{3}', CURRENT_TIMESTAMP, 1)", only_file_name, 1, id_bpt, fileName_output);
                    int bang_phan_tich_file_word_id = common_sql.ExecuteExecuteScalarPostgree(sql_execute, server, port, database_name);
                }
                i = j;
            }

            return result;
        }
        public bool replace_table_abo_kq(System.Data.DataTable dt_detail, System.Data.DataTable dt_field, string mau_bien_ban,
        int stt_table, int total_row_template, bool replace_image)
        {
            // Modify to suit your machine:
            Novacode.DocX dDocument = Novacode.DocX.Load(mau_bien_ban);
            Novacode.Table t = dDocument.Tables[stt_table];
            int so_luong_mau = dt_detail.Rows.Count;
            int i;
            if (so_luong_mau < total_row_template)
            {
                int start_i = so_luong_mau + 1;
                int end_i = total_row_template + 1;
                for (i = start_i; i < end_i; i++)
                {
                    t.Rows[start_i].Remove();
                }
            }
            ///điền thông tin không lặp lại
            DataRow row = dt_detail.Rows[0];
            string full_file_chart = "";
            if (replace_image)
            {
                full_file_chart = dt_detail.Rows[0]["full_file_chart"].ToString();
            }
            for (i = 0; i < dt_field.Rows.Count; i++)
            {
                string field_replace = dt_field.Rows[i]["replace"].ToString();
                string s_field_value = dt_field.Rows[i]["value"].ToString();
                string field_type = dt_field.Rows[i]["type"].ToString();
                bool repeat_in_loop  = false;
                if (dt_field.Rows[i]["repeat_in_loop"].ToString() != "")
                    repeat_in_loop = Convert.ToBoolean(dt_field.Rows[i]["repeat_in_loop"].ToString());
                string char_replace_line = dt_field.Rows[i]["char_replace_line"].ToString();
                if (repeat_in_loop == false)
                {
                    string value = row[s_field_value].ToString();
                    if (char_replace_line != "")
                    {
                        value = value.Replace(char_replace_line, "\n");
                    }
                    if (field_type == "date_t")
                    {
                        dDocument.ReplaceText("<" + field_replace + ">", Convert.ToDateTime(value).ToString("dd/MM/yyyy"));
                    }
                    else if (field_type == "number")
                    {
                        dDocument.ReplaceText("<" + field_replace + ">", common_function.format_num_to_string(Convert.ToDouble(value).ToString(), ".", false));
                    }
                    else
                    {
                        dDocument.ReplaceText("<" + field_replace + ">", value.Trim());
                        dDocument.ReplaceText("<" + field_replace.ToUpper() + ">", value.Trim().ToUpper());
                    }
                }

            }

            //điền thông tin lặp lại
            for (i = 1; i < so_luong_mau + 1; i++)
            {
                row = dt_detail.Rows[i - 1];
                for (int j = 0; j < dt_field.Rows.Count; j++)
                {
                    string field_replace = dt_field.Rows[j]["replace"].ToString();
                    string s_field_value = dt_field.Rows[j]["value"].ToString();
                    string field_type = dt_field.Rows[j]["type"].ToString();
                    bool repeat_in_loop = false;
                    if (dt_field.Rows[j]["repeat_in_loop"].ToString() != "")
                        repeat_in_loop = Convert.ToBoolean(dt_field.Rows[j]["repeat_in_loop"].ToString());
                    string char_replace_line = dt_field.Rows[j]["char_replace_line"].ToString();
                    if (repeat_in_loop == true)
                    {
                        string value = row[s_field_value].ToString();
                        if (char_replace_line != "")
                        {
                            value = value.Replace(char_replace_line, "\n");
                        }
                        if (field_type == "date_t")
                        {
                            dDocument.ReplaceText("<" + field_replace + string.Format("_{0:D2}>", i), Convert.ToDateTime(value).ToString("dd/MM/yyyy"));
                        }
                        else if (field_type == "number")
                        {
                            dDocument.ReplaceText("<" + field_replace + string.Format("_{0:D2}>", i), common_function.format_num_to_string(Convert.ToDouble(value).ToString(), ".", false));
                        }
                        else
                        {
                            dDocument.ReplaceText("<" + field_replace + string.Format("_{0:D2}>", i), value.Trim());
                            dDocument.ReplaceText("<" + field_replace.ToUpper() + string.Format("_{0:D2}>", i), value.Trim().ToUpper());
                        }
                    }

                }

            }

            if (replace_image)
            {
                for (int f = 0; f < dDocument.Images.Count; f++) //Loop through the images of the document
                {
                    Novacode.Image imo = dDocument.Images[f]; //Get image of the docuemnt
                    if (imo.Id == "rId8") //Check the id
                    {
                        using (System.Drawing.Image newImg = System.Drawing.Image.FromFile(string.Format(@"{0}", full_file_chart))) //Load the new image for replacement
                        {
                            System.Drawing.Bitmap bMa = new System.Drawing.Bitmap(imo.GetStream(FileMode.Open, FileAccess.ReadWrite));
                            System.Drawing.Graphics graf = System.Drawing.Graphics.FromImage(bMa);
                            graf.Clear(System.Drawing.Color.White); //Set the image of the document all white

                            //Below we insert our new image over the one in the document
                            //We might need to change the image size to fit the area of our existing image
                            //If that were the case we give a function to resize images
                            //System.Drawing.Image newResizeImg = meths.ResizeImage(newImg, newWidth, newHeight);

                            //Below we set the point(0, 0) to overlap the new image from the top left corner
                            graf.DrawImage(newImg, new System.Drawing.Rectangle(new System.Drawing.Point(0, 0), newImg.Size),
                            new System.Drawing.Rectangle(new System.Drawing.Point(), newImg.Size), System.Drawing.GraphicsUnit.Pixel);
                            bMa.Save(imo.GetStream(FileMode.Create, FileAccess.Write), System.Drawing.Imaging.ImageFormat.Bmp);
                        }

                    }
                }
            }
            dDocument.Save();
            dDocument.Dispose();
            return true;
        }

        public bool replace_table_pcr_dinh_tinh_kq(System.Data.DataRow row, System.Data.DataTable dt_field, string mau_bien_ban,
int stt_table, int total_row_template, bool replace_image, string full_file_chart, string server, int port, string database_name, string full_file_chart_tb)
        {
            // Modify to suit your machine:
            Novacode.DocX dDocument = Novacode.DocX.Load(mau_bien_ban);
            int i;
            for (i = 0; i < dt_field.Rows.Count; i++)
            {
                string field_replace = dt_field.Rows[i]["replace"].ToString();
                string s_field_value = dt_field.Rows[i]["value"].ToString();
                string field_type = dt_field.Rows[i]["type"].ToString();
                bool repeat_in_loop = false;
                if (dt_field.Rows[i]["repeat_in_loop"].ToString() != "")
                    repeat_in_loop = Convert.ToBoolean(dt_field.Rows[i]["repeat_in_loop"].ToString());
                string char_replace_line = dt_field.Rows[i]["char_replace_line"].ToString();
                if (repeat_in_loop == false)
                {
                    string value = row[s_field_value].ToString();
                    if (char_replace_line != "")
                    {
                        value = value.Replace(char_replace_line, "\n");
                    }
                    if (field_type == "date_t")
                    {
                        dDocument.ReplaceText("<" + field_replace + ">", Convert.ToDateTime(value).ToString("dd/MM/yyyy"));
                    }
                    else if (field_type == "number")
                    {
                        dDocument.ReplaceText("<" + field_replace + ">", common_function.format_num_to_string(Convert.ToDouble(value).ToString(), ".", false));
                    }
                    else
                    {
                        dDocument.ReplaceText("<" + field_replace + ">", value.Trim());
                        dDocument.ReplaceText("<" + field_replace.ToUpper() + ">", value.Trim().ToUpper());
                    }
                }

            }

            if (replace_image)
            {
                //string dot_detail_id = row["dot_detail_id"].ToString();
                //string sql = string.Format("select a.file_name_chart, a.full_file_chart " +
                //    " from iwkc_xl_mau_ket_qua_thong_so_mode a " +
                //    " left join iwkc_thong_so b on a.thong_so_id = b.id" +
                //    " where a.dot_detail_id = {0} " +
                //    " and b.code = 'pcr_dt'" +
                //    " and a.lv_xl = '1'", dot_detail_id);
                //DataTable data = common_sql.GetData(sql, server, port, database_name);
                //full_file_chart = "";
                //if (data.Rows.Count > 0)
                //{
                //    full_file_chart = data.Rows[0]["full_file_chart"].ToString();
                //}
                full_file_chart = full_file_chart_tb;
                for (int f = 0; f < dDocument.Images.Count; f++) //Loop through the images of the document
                {
                    if (full_file_chart != "")
                    {
                        Novacode.Image imo = dDocument.Images[f]; //Get image of the docuemnt
                        if (imo.Id == "rId8") //Check the id
                        {
                            using (System.Drawing.Image newImg = System.Drawing.Image.FromFile(string.Format(@"{0}", full_file_chart))) //Load the new image for replacement
                            {
                                System.Drawing.Bitmap bMa = new System.Drawing.Bitmap(imo.GetStream(FileMode.Open, FileAccess.ReadWrite));
                                System.Drawing.Graphics graf = System.Drawing.Graphics.FromImage(bMa);
                                graf.Clear(System.Drawing.Color.White); //Set the image of the document all white

                                //Below we insert our new image over the one in the document
                                //We might need to change the image size to fit the area of our existing image
                                //If that were the case we give a function to resize images
                                //System.Drawing.Image newResizeImg = meths.ResizeImage(newImg, newWidth, newHeight);

                                //Below we set the point(0, 0) to overlap the new image from the top left corner
                                graf.DrawImage(newImg, new System.Drawing.Rectangle(new System.Drawing.Point(0, 0), newImg.Size),
                                new System.Drawing.Rectangle(new System.Drawing.Point(), newImg.Size), System.Drawing.GraphicsUnit.Pixel);
                                bMa.Save(imo.GetStream(FileMode.Create, FileAccess.Write), System.Drawing.Imaging.ImageFormat.Bmp);
                            }
                        }
                    }
                }
            }
            dDocument.Save();
            dDocument.Dispose();
            return true;
        }

        public bool replace_table_pcr_dinh_luong_kq(System.Data.DataRow row, System.Data.DataTable dt_field, string mau_bien_ban,
            int stt_table, int total_row_template, bool replace_image, string full_file_chart, string server, int port, string database_name, int id_bpt,
            string thong_so_id)
        {
            // tim mau co nhom thiet bi hoac khong
            bool has_tb = false;
            string dot_detail_id = row["dot_detail_id"].ToString();
            string full_file_chart_tb = "";
            DataTable data;
            if (full_file_chart != "")
            {
                has_tb = true;
                full_file_chart_tb = full_file_chart;
            }
            Novacode.DocX dDocument = Novacode.DocX.Load(mau_bien_ban);
            int i;
            for (i = 0; i < dt_field.Rows.Count; i++)
            {
                string field_replace = dt_field.Rows[i]["replace"].ToString();
                string s_field_value = dt_field.Rows[i]["value"].ToString();
                string field_type = dt_field.Rows[i]["type"].ToString();
                bool repeat_in_loop = false;
                if (dt_field.Rows[i]["repeat_in_loop"].ToString() != "")
                    repeat_in_loop = Convert.ToBoolean(dt_field.Rows[i]["repeat_in_loop"].ToString());
                string char_replace_line = dt_field.Rows[i]["char_replace_line"].ToString();
                if (repeat_in_loop == false)
                {
                    string value = row[s_field_value].ToString();
                    if (char_replace_line != "")
                    {
                        value = value.Replace(char_replace_line, "\n");
                    }
                    if (field_type == "date_t")
                    {
                        dDocument.ReplaceText("<" + field_replace + ">", Convert.ToDateTime(value).ToString("dd/MM/yyyy"));
                    }
                    else if (field_type == "number")
                    {
                        dDocument.ReplaceText("<" + field_replace + ">", common_function.format_num_to_string(Convert.ToDouble(value).ToString(), ".", false));
                    }
                    else
                    {
                        dDocument.ReplaceText("<" + field_replace + ">", value.Trim());
                        dDocument.ReplaceText("<" + field_replace.ToUpper() + ">", value.Trim().ToUpper());
                    }
                }

            }

            if (replace_image)
            {
                string sql = string.Format("select a.name, a.dot_detail_id, a.thong_so_id, a.full_file " +
                    " from iwkc_bang_phan_tich_file_char a " +
                    " where a.dot_detail_id = {0} " +
                    " and a.thong_so_id = {1}" +
                    " and a.bang_phan_tich_id = {2}" +
                    " ", dot_detail_id, thong_so_id, id_bpt);
                data = common_sql.GetData(sql, server, port, database_name);
                int tti = 0;
                var dictionary = new Dictionary<string, string>();
                while (tti < data.Rows.Count)
                {
                    dictionary.Add(data.Rows[tti]["name"].ToString().ToLower(), data.Rows[tti]["full_file"].ToString());
                    tti++;
                }
                Novacode.Image imo;
                for (int f = 0; f < dDocument.Images.Count; f++) //Loop through the images of the document
                {
                    imo = dDocument.Images[f];
                    string id_hinh = imo.Id.ToLower();
                    if (dictionary.ContainsKey(id_hinh))
                    {
                        string full_file_hinh = dictionary[id_hinh];
                        using (System.Drawing.Image newImg = System.Drawing.Image.FromFile(string.Format(@"{0}", full_file_hinh))) //Load the new image for replacement
                        {
                            System.Drawing.Bitmap bMa = new System.Drawing.Bitmap(imo.GetStream(FileMode.Open, FileAccess.ReadWrite));
                            System.Drawing.Graphics graf = System.Drawing.Graphics.FromImage(bMa);
                            graf.Clear(System.Drawing.Color.White); //Set the image of the document all white

                            //Below we insert our new image over the one in the document
                            //We might need to change the image size to fit the area of our existing image
                            //If that were the case we give a function to resize images
                            //System.Drawing.Image newResizeImg = meths.ResizeImage(newImg, newWidth, newHeight);

                            //Below we set the point(0, 0) to overlap the new image from the top left corner
                            graf.DrawImage(newImg, new System.Drawing.Rectangle(new System.Drawing.Point(0, 0), newImg.Size),
                            new System.Drawing.Rectangle(new System.Drawing.Point(), newImg.Size), System.Drawing.GraphicsUnit.Pixel);
                            bMa.Save(imo.GetStream(FileMode.Create, FileAccess.Write), System.Drawing.Imaging.ImageFormat.Bmp);
                        }
                    }
                }
            }
            dDocument.Save();
            dDocument.Dispose();
            return true;
        }

        public bool replace_table_chtn(System.Data.DataTable dt_detail, System.Data.DataTable dt_field, string mau_bien_ban,
        int stt_table, int num_col)
        {
            // Modify to suit your machine:
            Novacode.DocX dDocument = Novacode.DocX.Load(mau_bien_ban);
            Novacode.Table t = dDocument.Tables[stt_table];
            int so_luong_mau = dt_detail.Rows.Count;
            int i;
            if (so_luong_mau < 4)
            {
                int start_i = so_luong_mau * 5;
                int end_i = 20;
                for (i = start_i; i < end_i; i++)
                {
                    t.Rows[start_i].Remove();
                }
            }
            DataRow row = dt_detail.Rows[0];
            string full_file_chart = dt_detail.Rows[0]["full_file_chart"].ToString();
            for (i = 0; i < dt_field.Rows.Count; i++)
            {
                string field_replace = dt_field.Rows[i]["replace"].ToString();
                string s_field_value = dt_field.Rows[i]["value"].ToString();
                string field_type = dt_field.Rows[i]["type"].ToString();
                bool repeat_in_loop = false;
                if (dt_field.Rows[i]["repeat_in_loop"].ToString() != "")
                    repeat_in_loop = Convert.ToBoolean(dt_field.Rows[i]["repeat_in_loop"].ToString());
                string char_replace_line = dt_field.Rows[i]["char_replace_line"].ToString();
                if (repeat_in_loop == false)
                {
                    string value = row[s_field_value].ToString();
                    if (char_replace_line != "")
                    {
                        value = value.Replace(char_replace_line, "\n");
                    }
                    if (field_type == "date_t")
                    {
                        dDocument.ReplaceText("<" + field_replace + ">", Convert.ToDateTime(value).ToString("dd/MM/yyyy"));
                    }
                    else if (field_type == "number")
                    {
                        dDocument.ReplaceText("<" + field_replace + ">", common_function.format_num_to_string(Convert.ToDouble(value).ToString(), ".", false));
                    }
                    else
                    {
                        dDocument.ReplaceText("<" + field_replace + ">", value.Trim());
                        dDocument.ReplaceText("<" + field_replace.ToUpper() + ">", value.Trim().ToUpper());
                    }
                }

            }

            for (i = 1; i < so_luong_mau + 1; i++)
            {
                row = dt_detail.Rows[i - 1];
                for (int j = 0; j < dt_field.Rows.Count; j++)
                {
                    string field_replace = dt_field.Rows[j]["replace"].ToString();
                    string s_field_value = dt_field.Rows[j]["value"].ToString();
                    string field_type = dt_field.Rows[j]["type"].ToString();
                    bool repeat_in_loop = false;
                    if (dt_field.Rows[j]["repeat_in_loop"].ToString() != "")
                        repeat_in_loop = Convert.ToBoolean(dt_field.Rows[j]["repeat_in_loop"].ToString());
                    string char_replace_line = dt_field.Rows[j]["char_replace_line"].ToString();
                    if (repeat_in_loop == true)
                    {
                        string value = row[s_field_value].ToString();
                        if (char_replace_line != "")
                        {
                            value = value.Replace(char_replace_line, "\n");
                        }
                        if (field_type == "date_t")
                        {
                            dDocument.ReplaceText("<" + field_replace + string.Format("_{0:D2}>", i), Convert.ToDateTime(value).ToString("dd/MM/yyyy"));
                        }
                        else if (field_type == "number")
                        {
                            dDocument.ReplaceText("<" + field_replace + string.Format("_{0:D2}>", i), common_function.format_num_to_string(Convert.ToDouble(value).ToString(), ".", false));
                        }
                        else
                        {
                            dDocument.ReplaceText("<" + field_replace + string.Format("_{0:D2}>", i), value.Trim());
                            dDocument.ReplaceText("<" + field_replace.ToUpper() + string.Format("_{0:D2}>", i), value.Trim().ToUpper());
                        }
                    }

                }

                //string mau_so = dt_detail.Rows[i - 1]["mau_so"].ToString();
                //string tinh_huong = dt_detail.Rows[i - 1]["tinh_huong"].ToString();
                //string danh_sach_cac_lua_chon = dt_detail.Rows[i - 1]["danh_sach_cac_lua_chon"].ToString();
                //string lua_chon_cua_mau = dt_detail.Rows[i - 1]["lua_chon_cua_mau"].ToString();
                //string lua_chon_cua_don_vi = dt_detail.Rows[i - 1]["lua_chon_cua_don_vi"].ToString();
                //string cpoint = dt_detail.Rows[i - 1]["cpoint"].ToString();
                //string state = dt_detail.Rows[i - 1]["state"].ToString();
                //template.ReplaceText(string.Format("<mau_so_{0:D2}>", i), mau_so);
                //template.ReplaceText(string.Format("<tinh_huong_{0:D2}>", i), tinh_huong);
                //template.ReplaceText(string.Format("<lua_chon_cua_mau_{0:D2}>", i), lua_chon_cua_mau);
                //template.ReplaceText(string.Format("<lua_chon_cua_don_vi_{0:D2}>",i), lua_chon_cua_don_vi);
                //template.ReplaceText(string.Format("<cpoint_{0:D2}>",i), cpoint);
                //template.ReplaceText(string.Format("<state_{0:D2}>",i), state);
                //danh_sach_cac_lua_chon = danh_sach_cac_lua_chon.Trim(';');
                //danh_sach_cac_lua_chon = danh_sach_cac_lua_chon.Replace(";","\n");
                //template.ReplaceText(string.Format("<danh_sach_cac_lua_chon_{0:D2}>",i), danh_sach_cac_lua_chon);
            }

            for (int f = 0; f < dDocument.Images.Count; f++) //Loop through the images of the document
            {
                Novacode.Image imo = dDocument.Images[f]; //Get image of the docuemnt
                if (imo.Id == "rId8") //Check the id
                {
                    if (full_file_chart != "" )
                    {
                        using (System.Drawing.Image newImg = System.Drawing.Image.FromFile(string.Format(@"{0}", full_file_chart))) //Load the new image for replacement
                        {
                            System.Drawing.Bitmap bMa = new System.Drawing.Bitmap(imo.GetStream(FileMode.Open, FileAccess.ReadWrite));
                            System.Drawing.Graphics graf = System.Drawing.Graphics.FromImage(bMa);
                            graf.Clear(System.Drawing.Color.White); //Set the image of the document all white

                            //Below we insert our new image over the one in the document
                            //We might need to change the image size to fit the area of our existing image
                            //If that were the case we give a function to resize images
                            //System.Drawing.Image newResizeImg = meths.ResizeImage(newImg, newWidth, newHeight);

                            //Below we set the point(0, 0) to overlap the new image from the top left corner
                            graf.DrawImage(newImg, new System.Drawing.Rectangle(new System.Drawing.Point(0, 0), newImg.Size),
                            new System.Drawing.Rectangle(new System.Drawing.Point(), newImg.Size), System.Drawing.GraphicsUnit.Pixel);
                            bMa.Save(imo.GetStream(FileMode.Create, FileAccess.Write), System.Drawing.Imaging.ImageFormat.Bmp);
                        }
                    }
                }
            }

            dDocument.Save();
            dDocument.Dispose();
            return true;
        }
        public string PhieuTraKetQua(dynamic objRequest)
        {
            bool result = true;

            string server = objRequest.host_name;
            string database_name = objRequest.database_name;
            string dot_header_id = objRequest.dot_header_id;
            string para01 = objRequest.para01;
            string para02 = objRequest.para02;
            string para03 = objRequest.para03;
            string para04 = objRequest.para04;
            string para05 = objRequest.para05;
            int port = objRequest.port;
            string code_ctck = objRequest.code_ctck;
            string code_dot = objRequest.code_dot;
            string nam_trien_khai = objRequest.nam_trien_khai;
            string code_don_vi = objRequest.code_don_vi;
            string bang_phan_tich_id = objRequest.bang_phan_tich_id;
            ///Xóa các bảng report cũ đi
            //common_sql.ExecuteNoneQueryPostgree(string.Format("delete from iwkc_bang_phan_tich_file_word a USING iwkc_bang_phan_tich b where a.bang_phan_tich_id = b.id and b.dot_header_id = {0}", dot_header_id), server, port, database_name);
            DirectoryInfo dirInput = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TemplateFile"));
            DirectoryInfo dirTemp = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ReportTemp"));
            DirectoryInfo dirOutput = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ReportData/PhieuKQ/WordFile"));
            DirectoryInfo dirOutputPdf = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ReportData/PhieuKQ/PdfFile"));
            string url_put_file = string.Format(@"{0}\{1}", dirOutput, nam_trien_khai);
            url_put_file = common_function.create_and_check_url_report(url_put_file, code_ctck, code_dot, false);
            string url_put_file_pdf = string.Format(@"{0}\{1}", dirOutputPdf, nam_trien_khai);
            url_put_file_pdf = common_function.create_and_check_url_report(url_put_file_pdf, code_ctck, code_dot, false);
            ////////////////////////////////////////////////////////////////////////////////////////
            string mau_bien_ban = "bm01_phieu_tra_ket_qua_nhom_mau.docx";
            string time_execute = string.Format("{0:yyyy-MM-dd HH_mm_ss_fff}", DateTime.Now);
            string fileName_tempalte = string.Format(@"{0}\{1}", dirInput, mau_bien_ban);
            string only_file_name = string.Format("{0}_{1}_phieu_tra_kq_{2}_{3}_{4}", code_ctck, code_dot, code_don_vi, time_execute, mau_bien_ban);
            string fileName_output = string.Format(@"{0}\{1}", url_put_file, only_file_name);
            System.IO.File.Copy(fileName_tempalte, fileName_output, true);
            using (Novacode.DocX dDocument = Novacode.DocX.Load(fileName_output))
            {
                /// thay thế bảng câu hỏi trắc nghiệm
                mau_bien_ban = "bm01_phieu_tra_ket_qua_nhom_mau.docx";
                result = replace_table_phieu_tra_ket_qua(server, port, database_name, mau_bien_ban,
                    para01, para02, para03, para04, para05,
                    nam_trien_khai, code_ctck, code_dot, dDocument,
                    1, false);
                mau_bien_ban = "bm01_phieu_tra_ket_qua_nhom_mau_abo.docx";
                result = replace_table_phieu_tra_ket_qua(server, port, database_name, mau_bien_ban,
                    para01, para02, para03, para04, para05,
                    nam_trien_khai, code_ctck, code_dot, dDocument,
                    2, false);
                mau_bien_ban = "bm01_phieu_tra_ket_qua_nhom_mau_rhd.docx";
                result = replace_table_phieu_tra_ket_qua(server, port, database_name, mau_bien_ban,
                    para01, para02, para03, para04, para05,
                    nam_trien_khai, code_ctck, code_dot, dDocument,
                    3, false);
                dDocument.Save();
            }
            string fPdf = Path.ChangeExtension(fileName_output, ".pdf");
            fPdf = fPdf.Replace("WordFile", "PdfFile");
            using (RichEditDocumentServer richServer = new RichEditDocumentServer())
            {
                richServer.LoadDocument(fileName_output);
                FileStream fOut = File.Open(fPdf, FileMode.Create);
                richServer.ExportToPdf(fOut);
                fOut.Close();
            }
            string sql = string.Format("update iwkc_bang_phan_tich a set url_phieu_kq = '{0}' " +
                " where a.id = {1}" +
                " "
                , fPdf, bang_phan_tich_id);
            common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
            return fPdf;
        }
        public bool replace_table_phieu_tra_ket_qua(string server, int port, string database_name, string mau_bien_ban,
            string para01, string para02, string para03, string para04, string para05,
            string nam_trien_khai, string code_ctck, string code_dot, Novacode.DocX dDocument,
        int stt_table, bool replace_image)
        {
            System.Data.DataTable dt_detail;
            System.Data.DataTable dt_field;
            string sql_data_header;
            string sql_header = string.Format("select a.sql_header, a.id, a.num_row_template_isvalue, a.num_row_template_novalue, a.num_row_template_novalue_end " +
                " ,a.num_row_template_isvalue_lv2, a.num_row_template_novalue_header from dv_export_doc_config_header a " +
                " where a.table_name = '{0}'", mau_bien_ban);
            DataTable dt_header = common_sql.GetData(sql_header, server, port, database_name);
            int num_row_template_isvalue = 0;
            int num_row_template_novalue = 0;
            int num_row_template_novalue_end = 0;
            int num_row_template_isvalue_lv2 = 0;
            int num_row_template_novalue_header = 0;
            if (dt_header.Rows.Count > 0)
            {
                sql_data_header = dt_header.Rows[0]["sql_header"].ToString();
                sql_data_header = sql_data_header.Replace("para01", para01);
                sql_data_header = sql_data_header.Replace("para02", para02);
                sql_data_header = sql_data_header.Replace("para03", para03);
                sql_data_header = sql_data_header.Replace("para04", para04);
                sql_data_header = sql_data_header.Replace("para05", para05);
                num_row_template_isvalue = Convert.ToInt32(dt_header.Rows[0]["num_row_template_isvalue"].ToString());
                num_row_template_isvalue_lv2 = Convert.ToInt32(dt_header.Rows[0]["num_row_template_isvalue_lv2"].ToString());
                num_row_template_novalue_header = Convert.ToInt32(dt_header.Rows[0]["num_row_template_novalue_header"].ToString());
                num_row_template_novalue = Convert.ToInt32(dt_header.Rows[0]["num_row_template_novalue"].ToString());
                num_row_template_novalue_end = Convert.ToInt32(dt_header.Rows[0]["num_row_template_novalue_end"].ToString());
            }
            else
            {
                return false;
            }
            log.Info("buoc 0.19");
            Novacode.Table t_cur = dDocument.Tables[stt_table];
            dt_detail = common_sql.GetData(sql_data_header, server, port, database_name);
            if (dt_detail.Rows.Count ==0 )
            {
                //t_cur.Remove();
                int total_row = t_cur.RowCount;
                for (int i1 = 1; i1 < total_row; i1++)
                {
                    t_cur.Rows[1].Remove();
                }
                return true;
            }
            log.Info("buoc 0.20");
            string sql_field = string.Format("select a.name as replace, a.name_value as value, c.name as type, b.id as export_doc_config_header_id " +
                ", a.repeat_in_loop, a.repeat_in_loop_lv2, a.char_replace_line " +
                "from dv_export_doc_config_detail a " +
                "left join dv_export_doc_config_header b on a.export_doc_config_header_id = b.id " +
                "left join dv_col_type_sql c on a.col_type_sql_id = c.id " +
                "where b.table_name = '{0}'", mau_bien_ban);
            dt_field = common_sql.GetData(sql_field, server, port, database_name);

            log.Info("buoc 0.21");
            string sql_lv2 = string.Format("select a.name as replace, a.name_value as value, c.name as type, b.id as export_doc_config_header_id " +
                ", a.repeat_in_loop, a.repeat_in_loop_lv2, a.char_replace_line " +
                "from dv_export_doc_config_detail a " +
                "left join dv_export_doc_config_header b on a.export_doc_config_header_id = b.id " +
                "left join dv_col_type_sql c on a.col_type_sql_id = c.id " +
                "where b.table_name = '{0}' and repeat_in_loop_lv2 = true limit 1", mau_bien_ban);
            DataTable dt_lv2 = common_sql.GetData(sql_lv2, server, port, database_name);
            int i;
            DataRow row = dt_detail.Rows[0];
            for (i = 0; i < dt_field.Rows.Count; i++)
            {
                string field_replace = dt_field.Rows[i]["replace"].ToString();
                string s_field_value = dt_field.Rows[i]["value"].ToString();
                string field_type = dt_field.Rows[i]["type"].ToString();
                bool repeat_in_loop = false;
                if (dt_field.Rows[i]["repeat_in_loop"].ToString() != "")
                    repeat_in_loop = Convert.ToBoolean(dt_field.Rows[i]["repeat_in_loop"].ToString());
                string char_replace_line = dt_field.Rows[i]["char_replace_line"].ToString();
                if (repeat_in_loop == false)
                {
                    string value = row[s_field_value].ToString();
                    if (char_replace_line != "")
                    {
                        value = value.Replace(char_replace_line, "\n");
                    }
                    if (field_type == "date_t")
                    {
                        dDocument.ReplaceText("<" + field_replace + ">", Convert.ToDateTime(value).ToString("dd/MM/yyyy"));
                    }
                    else if (field_type == "number")
                    {
                        dDocument.ReplaceText("<" + field_replace + ">", common_function.format_num_to_string(Convert.ToDouble(value).ToString(), ".", false));
                    }
                    else
                    {
                        dDocument.ReplaceText("<" + field_replace + ">", value.Trim());
                        dDocument.ReplaceText("<" + field_replace.ToUpper() + ">", value.Trim().ToUpper());
                    }
                }

            }
            log.Info("buoc 0.31");
            if (dt_lv2.Rows.Count > 0)
            {
                ////fill 2 level
                // Modify to suit your machine:
                Dictionary<string, int> dict_key_loop = new Dictionary<string, int>();
                string sql_lv1 = string.Format("select a.name as replace, a.name_value as value, c.name as type, b.id as export_doc_config_header_id " +
                    ", a.repeat_in_loop, a.repeat_in_loop_lv2, a.char_replace_line " +
                    "from dv_export_doc_config_detail a " +
                    "left join dv_export_doc_config_header b on a.export_doc_config_header_id = b.id " +
                    "left join dv_col_type_sql c on a.col_type_sql_id = c.id " +
                    "where b.table_name = '{0}' and repeat_in_loop = true and repeat_in_loop_lv2 = false limit 1", mau_bien_ban);
                DataTable dt_lv1 = common_sql.GetData(sql_lv1, server, port, database_name);
                string field_loop_lv = dt_lv1.Rows[0]["value"].ToString();
                int so_luong_dong = dt_detail.Rows.Count;
                i = 0;
                int sl_loop_lv2 = 0;
                while (i < so_luong_dong)
                {
                    int j = i;
                    sl_loop_lv2++;
                    bool cont = true;
                    DataTable data_one_group = dt_detail.Clone();
                    string s_key_value = dt_detail.Rows[i][field_loop_lv].ToString();
                    while (j < so_luong_dong && cont)
                    {
                        string s_key_next = dt_detail.Rows[j][field_loop_lv].ToString();
                        if (s_key_value == s_key_next)
                        {
                            DataRow nr = dt_detail.Rows[j];
                            data_one_group.Rows.Add(nr.ItemArray);
                            j = j + 1;
                        }
                        else
                        {
                            cont = false;
                        }
                    }
                    dict_key_loop[s_key_value] = j - i;
                    for (int k1 = 0; k1 < data_one_group.Rows.Count; k1++)
                    {
                        DataRow rowk = data_one_group.Rows[k1];
                        for (int k2 = 0; k2 < dt_field.Rows.Count; k2++)
                        {
                            string field_replace = dt_field.Rows[k2]["replace"].ToString();
                            string s_field_value = dt_field.Rows[k2]["value"].ToString();
                            string field_type = dt_field.Rows[k2]["type"].ToString();
                            bool repeat_in_loop = false;
                            if (dt_field.Rows[k2]["repeat_in_loop"].ToString() != "")
                                repeat_in_loop = Convert.ToBoolean(dt_field.Rows[k2]["repeat_in_loop"].ToString());
                            bool repeat_in_loop_lv2 = false;
                            if (dt_field.Rows[k2]["repeat_in_loop_lv2"].ToString() != "")
                                repeat_in_loop_lv2 = Convert.ToBoolean(dt_field.Rows[k2]["repeat_in_loop_lv2"].ToString());
                            string char_replace_line = dt_field.Rows[k2]["char_replace_line"].ToString();
                            string value = rowk[s_field_value].ToString();
                            if (char_replace_line != "")
                            {
                                value = value.Replace(char_replace_line, "\n");
                            }
                            if (repeat_in_loop == true)
                            {
                                if (repeat_in_loop_lv2 == false)
                                {
                                    if (field_type == "date_t")
                                    {
                                        dDocument.ReplaceText("<" + field_replace + string.Format("_{0:D2}>", sl_loop_lv2), Convert.ToDateTime(value).ToString("dd/MM/yyyy")); //// số ký tự tự tăng
                                    }
                                    else if (field_type == "number")
                                    {
                                        dDocument.ReplaceText("<" + field_replace + string.Format("_{0:D2}>", sl_loop_lv2), common_function.format_num_to_string(Convert.ToDouble(value).ToString(), ".", false));
                                    }
                                    else
                                    {
                                        dDocument.ReplaceText("<" + field_replace + string.Format("_{0:D2}>", sl_loop_lv2), value.Trim());
                                        dDocument.ReplaceText("<" + field_replace.ToUpper() + string.Format("_{0:D2}>", sl_loop_lv2), value.Trim().ToUpper());
                                    }
                                }
                                else
                                {
                                    if (field_type == "date_t")
                                    {
                                        dDocument.ReplaceText("<" + field_replace + string.Format("_{0:D2}_{1:D2}>", sl_loop_lv2, k1+1), Convert.ToDateTime(value).ToString("dd/MM/yyyy")); //// số ký tự tự tăng
                                    }
                                    else if (field_type == "number")
                                    {
                                        dDocument.ReplaceText("<" + field_replace + string.Format("_{0:D2}_{1:D2}>", sl_loop_lv2, k1+1), common_function.format_num_to_string(Convert.ToDouble(value).ToString(), ".", false));
                                    }
                                    else
                                    {
                                        dDocument.ReplaceText("<" + field_replace + string.Format("_{0:D2}_{1:D2}>", sl_loop_lv2, k1+1), value.Trim());
                                        dDocument.ReplaceText("<" + field_replace.ToUpper() + string.Format("_{0:D2}_{1:D2}>", sl_loop_lv2, k1+1), value.Trim().ToUpper());
                                    }
                                }
                            }
                        }
                    }                    
                    i = j;
                }
                //// sau khi điền xong tất cả giá trị thì mới xóa các dòng không có ý nghĩa
                //// begin
                //// thực hiện xóa các loop lv2 chưa sử dụng
                if (dict_key_loop.Keys.Count < num_row_template_isvalue_lv2)
                {
                    int start_i = num_row_template_novalue_header + dict_key_loop.Keys.Count * ( num_row_template_isvalue + num_row_template_novalue + num_row_template_novalue_end);
                    int end_i = num_row_template_novalue_header + num_row_template_isvalue_lv2 * (num_row_template_isvalue + num_row_template_novalue + num_row_template_novalue_end);
                    for (i = start_i; i < end_i; i++)
                    {
                        t_cur.Rows[start_i].Remove();
                    }
                }
                int vt_group = dict_key_loop.Keys.Count - 1;
                foreach (var item in dict_key_loop.OrderByDescending(key => key.Key))
                {
                    int start_i = num_row_template_novalue_header + vt_group * (num_row_template_isvalue + num_row_template_novalue + num_row_template_novalue_end) + item.Value + num_row_template_novalue;
                    int end_i = num_row_template_novalue_header + (vt_group + 1) * (num_row_template_isvalue + num_row_template_novalue + num_row_template_novalue_end);
                    for (i = start_i; i < end_i; i++)
                    {
                        t_cur.Rows[start_i].Remove();
                    }
                    vt_group--;
                } 
                ////end

            }
            else
            {
                // Modify to suit your machine:
                int so_luong_dong = dt_detail.Rows.Count;
                if (so_luong_dong < num_row_template_isvalue)
                {
                    int start_i = so_luong_dong + num_row_template_novalue_header;
                    int end_i = num_row_template_isvalue + num_row_template_novalue_header;
                    for (i = start_i; i < end_i; i++)
                    {
                        t_cur.Rows[start_i].Remove();
                    }
                }
                int stt_loop = 1;
                for (i = num_row_template_novalue; i < so_luong_dong + num_row_template_novalue; i++)
                {
                    row = dt_detail.Rows[i - num_row_template_novalue];
                    for (int j = 0; j < dt_field.Rows.Count; j++)
                    {
                        string field_replace = dt_field.Rows[j]["replace"].ToString();
                        string s_field_value = dt_field.Rows[j]["value"].ToString();
                        string field_type = dt_field.Rows[j]["type"].ToString();
                        bool repeat_in_loop = false;
                        if (dt_field.Rows[j]["repeat_in_loop"].ToString() != "")
                            repeat_in_loop = Convert.ToBoolean(dt_field.Rows[j]["repeat_in_loop"].ToString());
                        string char_replace_line = dt_field.Rows[j]["char_replace_line"].ToString();
                        if (repeat_in_loop == true)
                        {
                            string value = row[s_field_value].ToString();
                            if (char_replace_line != "")
                            {
                                value = value.Replace(char_replace_line, "\n");
                            }
                            if (field_type == "date_t")
                            {
                                dDocument.ReplaceText("<" + field_replace + string.Format("_{0:D2}>", stt_loop), Convert.ToDateTime(value).ToString("dd/MM/yyyy")); //// số ký tự tự tăng
                            }
                            else if (field_type == "number")
                            {
                                dDocument.ReplaceText("<" + field_replace + string.Format("_{0:D2}>", stt_loop), common_function.format_num_to_string(Convert.ToDouble(value).ToString(), ".", false));
                            }
                            else
                            {
                                dDocument.ReplaceText("<" + field_replace + string.Format("_{0:D2}>", stt_loop), value.Trim());
                                dDocument.ReplaceText("<" + field_replace.ToUpper() + string.Format("_{0:D2}>", stt_loop), value.Trim().ToUpper());
                            }
                        }
                    }
                    stt_loop++;
                }
            }
            return true;
        }
        public string replace_para_report_base_table(string server, int port, string database_name,
           string sql_replace,
           DataRow row_data, DataTable t_para)
        {
            int i = 0;
            while (i < t_para.Rows.Count)
            {
                string para = t_para.Rows[i]["name"].ToString();
                string value = row_data[para].ToString();
                sql_replace = sql_replace.Replace(string.Format("para_{0}", para), value);
                i = i + 1;
            }
            return sql_replace;
        }
        public string get_dot_detail_in_para(string server, int port, string database_name,
           DataRow row_data, DataTable t_para)
        {
            string dot_detail_id = "";
            int i = 0;
            bool cont = true;
            while (i < t_para.Rows.Count && cont)
            {
                string para = t_para.Rows[i]["name"].ToString();
                if ("dot_detail_id" == para)
                {
                    dot_detail_id = row_data[para].ToString();
                    cont = false;
                }
                else
                {
                    i = i + 1;
                }
                
            }
            return dot_detail_id;
        }

    }
}
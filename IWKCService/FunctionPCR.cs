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

namespace IWKCService
{
    public class FunctionPCR
    {
        static public bool ThucHienVeDoThiAllCapPCR(string server, int port, string database_name,
            string nam_trien_khai, string code_ctck, string code_dot, DataRow row, string url_put_file)
        {
            string lv_xl = row["lv_xl"].ToString();
            string thiet_bi_id = row["thiet_bi_id"].ToString();
            string nhom_thiet_bi_id = row["nhom_thiet_bi_id"].ToString();
            string lst_thiet_bi_id = row["lst_thiet_bi_id"].ToString();
            string thong_so_id = row["thong_so_id"].ToString();
            bar_char_pcr_dinh_luong report = new bar_char_pcr_dinh_luong();
            XRChart xrchart_main = (XRChart)report.FindControl("xrChartMain", true);
            Series serial_bar_all_value = xrchart_main.Series["bar_all_value"];
            serial_bar_all_value.Points.Clear();

            string cur_time = string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now);
            string id = row["id"].ToString(); /// ket quả thông số mode
            string file_name_only= string.Format(@"para01_dinhluong_{0}_{1}.bmp", cur_time, id);
            string full_name = string.Format(@"{0}\{1}", url_put_file, file_name_only);

            DataTable data_sql;
            string sql = "";
            string dot_detail_id = row["dot_detail_id"].ToString();
            double kq_avalue = Convert.ToDouble(row["kq_avalue"].ToString());
            double kq_from = Convert.ToDouble(row["kq_from"].ToString());
            double kq_to = Convert.ToDouble(row["kq_to"].ToString());
            string select_sql = "select  min(a.ket_qua_dvd_chuan) min_value, max(a.ket_qua_dvd_chuan) max_value";
            if (lv_xl == "1")
            {
                sql = string.Format("" +
                    " from iwkc_dang_ky_tb_mau_detail a " +
                    " left join iwkc_dang_ky_tb_mau_header b on a.dang_ky_tb_mau_header_id = b.id" +
                    " left join iwkc_thong_so c on a.thong_so_id = c.id " +
                    " where b.dot_detail_id = {0} " +
                    " and c.code = 'pcr_dl'", dot_detail_id);
            }
            else
            {
                if (thiet_bi_id != "")
                {
                    sql = string.Format("" +
                        " from iwkc_dang_ky_tb_mau_detail a " +
                        " left join iwkc_dang_ky_tb_mau_header b on a.dang_ky_tb_mau_header_id = b.id" +
                        " left join iwkc_thong_so c on a.thong_so_id = c.id " +
                        " left join iwkc_bang_phan_tich d on b.bang_phan_tich_id = d.id " +
                        " left join iwkc_dang_ky_tb_header e on d.dang_ky_tb_header_id = e.id " +
                        " where b.dot_detail_id = {0} " +
                        " and e.thiet_bi_id = {1} " +
                        " and c.code = 'pcr_dl'", dot_detail_id, thiet_bi_id);
                }
                else if (nhom_thiet_bi_id != "")
                {
                    sql = string.Format("" +
                        " from iwkc_dang_ky_tb_mau_detail a " +
                        " left join iwkc_dang_ky_tb_mau_header b on a.dang_ky_tb_mau_header_id = b.id" +
                        " left join iwkc_thong_so c on a.thong_so_id = c.id " +
                        " left join iwkc_bang_phan_tich d on b.bang_phan_tich_id = d.id " +
                        " left join iwkc_dang_ky_tb_header e on d.dang_ky_tb_header_id = e.id " +
                        " left join iwkc_thiet_bi f on e.thiet_bi_id = f.id " +
                        " where b.dot_detail_id = {0} " +
                        " and f.nhom_thiet_bi_id = {1} " +
                        " and c.code = 'pcr_dl'", dot_detail_id, nhom_thiet_bi_id);
                }
            }
            data_sql = common_sql.GetData(string.Format("{0} {1}",select_sql, sql), server, port, database_name);
            double min_value = 0;
            double max_value = 0;
            if (data_sql.Rows.Count > 0)
            {
                min_value = Convert.ToDouble(data_sql.Rows[0]["min_value"].ToString());
                max_value = Convert.ToDouble(data_sql.Rows[0]["max_value"].ToString());
            }
            int so_lan = 0;
            if (min_value < kq_from)
                so_lan = Convert.ToInt32((kq_from - min_value) / 0.2);
            if ((kq_from - so_lan * 0.2) > min_value)
            {
                so_lan++;
            }
            double cur_value = Math.Round(kq_from - 0.2 * so_lan, 2);
            XYDiagram diagram = xrchart_main.Diagram as XYDiagram;
            diagram.AxisX.NumericScaleOptions.GridOffset = cur_value - 0.2;
            diagram.AxisX.NumericScaleOptions.GridSpacing = 0.2;
            double min_range = cur_value - 0.2;
            double max_tb = 0;
            SeriesPoint point_s = new SeriesPoint(cur_value, 0);
            serial_bar_all_value.Points.Add(point_s);
            while (cur_value < max_value)
            {
                select_sql = "select  count(a.id) as so_tb";
                string sql_detail = string.Format("{0} {1} " +
                    " and a.ket_qua_dvd_chuan >= {2} " +
                    " and a.ket_qua_dvd_chuan < {3} " +
                    " ", select_sql, sql, cur_value, cur_value + 0.2);
                data_sql = common_sql.GetData(sql_detail, server, port, database_name);
                int so_tb = 0;
                if (data_sql.Rows.Count > 0)
                {
                    so_tb = Convert.ToInt32(data_sql.Rows[0]["so_tb"].ToString());
                    if (so_tb > max_tb)
                        max_tb = so_tb;
                }
                SeriesPoint point_1 = new SeriesPoint(cur_value, so_tb);
                serial_bar_all_value.Points.Add(point_1);
                SeriesPoint point_2 = new SeriesPoint(cur_value + 0.2, so_tb);
                serial_bar_all_value.Points.Add(point_2);
                if (so_tb > 0)
                {
                    SeriesPoint point_3 = new SeriesPoint(cur_value + 0.2, 0);
                    serial_bar_all_value.Points.Add(point_3);
                }
                cur_value += 0.2;
            }
            double max_range = cur_value + 0.2;

            int total_left = Convert.ToInt32((kq_from - min_range) / 0.2);
            int total_right = Convert.ToInt32((max_range - kq_to) / 0.2);
            int total_max = total_left;
            if (max_range < total_right)
                total_max = total_right;
            //total_max = total_max - 1;
            min_range = kq_from - total_max * 0.2;
            max_range = kq_to + total_max * 0.2;
            // set thuộc tính chiều X
            diagram.AxisX.VisualRange.MinValue = min_range - 0.1;
            diagram.AxisX.WholeRange.MinValue = min_range - 0.1;

            diagram.AxisX.VisualRange.MaxValue = max_range;
            diagram.AxisX.WholeRange.MaxValue = max_range;
            double max_tb_visible = max_tb;
            //set thuoc tinh chiều Y
            if (max_tb < 10)
            {
                max_tb = max_tb + 1;
                max_tb_visible = max_tb_visible + 2;
            }
            else
            {
                max_tb_visible = max_tb_visible + 3;
            }
            double bien_do = max_tb / 10;
            diagram.AxisY.NumericScaleOptions.GridOffset = 0;
            diagram.AxisY.NumericScaleOptions.GridSpacing = 1;
            diagram.AxisY.VisualRange.MinValue = -0.9;
            diagram.AxisY.WholeRange.MinValue = -0.9;
            diagram.AxisY.VisualRange.MaxValue = max_tb_visible;
            diagram.AxisY.WholeRange.MaxValue = max_tb_visible;

            /// vẽ tiếp phần char khoản ấn định so sánh
            SeriesPoint point_all;
            Series serial_an_dinh_min = xrchart_main.Series["an_dinh_min"];
            serial_an_dinh_min.Points.Clear();
            point_all = new SeriesPoint(kq_from, -0.5);
            serial_an_dinh_min.Points.Add(point_all);
            point_all = new SeriesPoint(kq_from, max_tb);
            serial_an_dinh_min.Points.Add(point_all);
            Series serial_an_dinh_max = xrchart_main.Series["an_dinh_max"];
            serial_an_dinh_max.Points.Clear();
            point_all = new SeriesPoint(kq_to, -0.5);
            serial_an_dinh_max.Points.Add(point_all);
            point_all = new SeriesPoint(kq_to, max_tb);
            serial_an_dinh_max.Points.Add(point_all);
            Series serial_an_dinh_khoan = xrchart_main.Series["an_dinh_khoan"];
            serial_an_dinh_khoan.Points.Clear();
            //point_all = new SeriesPoint(kq_from, -1 * bien_do);
            point_all = new SeriesPoint(kq_from, max_tb + 1);
            serial_an_dinh_khoan.Points.Add(point_all);
            //point_all = new SeriesPoint(kq_to, -1 * bien_do);
            point_all = new SeriesPoint(kq_to, max_tb + 1);
            serial_an_dinh_khoan.Points.Add(point_all);
            //PieSeriesView myView = (PieSeriesView)serial_an_dinh_khoan.View;
            //myView.Titles[0].Visible = false;
            ///////////////////////////////////////////////////////////////////////
            //// Thực hiện tạo từng biểu đồ ứng với từng đơn vị
            if (lv_xl == "1")
            {
                sql = string.Format("" +
                    " select c.ket_qua_dvd_chuan, a.code_don_vi, b.dang_ky_tb_header_id, " +
                    " a.bang_phan_tich_id, c.thong_so_id, 'rId9' as id_hinh " +
                    " from iwkc_dang_ky_tb_mau_header a  " +
                    " left join iwkc_bang_phan_tich b on a.bang_phan_tich_id = b.id " +
                    " left join LATERAL  " +
                    " (SELECT * " +
                    " FROM iwkc_dang_ky_tb_mau_detail c1 " +
                    " WHERE c1.dang_ky_tb_mau_header_id = a.id " +
                    " and c1.thong_so_id = {1} " +
                    " LIMIT 1) as c ON a.id = c.dang_ky_tb_mau_header_id " +
                    " left join iwkc_dang_ky_tb_header d on b.dang_ky_tb_header_id = d.id " +
                    " where a.dot_detail_id = {0} " +
                    " ", dot_detail_id, thong_so_id);
            }
            else
            {
                if (thiet_bi_id != "")
                {
                    sql = string.Format("" +
                        " select c.ket_qua_dvd_chuan, a.code_don_vi, b.dang_ky_tb_header_id, " +
                        " a.bang_phan_tich_id, c.thong_so_id, 'rId8' as id_hinh " +
                        " from iwkc_dang_ky_tb_mau_header a  " +
                        " left join iwkc_bang_phan_tich b on a.bang_phan_tich_id = b.id " +
                        " left join LATERAL  " +
                        " (SELECT * " +
                        " FROM iwkc_dang_ky_tb_mau_detail c1 " +
                        " WHERE c1.dang_ky_tb_mau_header_id = a.id " +
                        " and c1.thong_so_id = {1} " +
                        " LIMIT 1) as c ON a.id = c.dang_ky_tb_mau_header_id " +
                        " left join iwkc_dang_ky_tb_header d on b.dang_ky_tb_header_id = d.id " +
                        " left join iwkc_thiet_bi e on d.thiet_bi_id = e.id " +
                        " where a.dot_detail_id = {0} " +
                        " and d.thiet_bi_id = {2} ", dot_detail_id, thong_so_id, thiet_bi_id);
                }
                else if (nhom_thiet_bi_id != "")
                {
                sql = string.Format("" +
                    " select c.ket_qua_dvd_chuan, a.code_don_vi, b.dang_ky_tb_header_id, " +
                    " a.bang_phan_tich_id, c.thong_so_id, 'rId8' as id_hinh " +
                    " from iwkc_dang_ky_tb_mau_header a  " +
                    " left join iwkc_bang_phan_tich b on a.bang_phan_tich_id = b.id " +
                    " left join LATERAL  " +
                    " (SELECT * " +
                    " FROM iwkc_dang_ky_tb_mau_detail c1 " +
                    " WHERE c1.dang_ky_tb_mau_header_id = a.id " +
                    " and c1.thong_so_id = {1} " +
                    " LIMIT 1) as c ON a.id = c.dang_ky_tb_mau_header_id " +
                    " left join iwkc_dang_ky_tb_header d on b.dang_ky_tb_header_id = d.id " +
                    " left join iwkc_thiet_bi e on d.thiet_bi_id = e.id " +
                    " where a.dot_detail_id = {0} " +
                    " and e.nhom_thiet_bi_id = {2} ", dot_detail_id, thong_so_id, nhom_thiet_bi_id);
                }
            }
            data_sql = common_sql.GetData(sql, server, port, database_name);
            int i = 0;
            while (i < data_sql.Rows.Count)
            {
                DataRow row_cur = data_sql.Rows[i];
                string bang_phan_tich_id = row_cur["bang_phan_tich_id"].ToString();
                string id_hinh = row_cur["id_hinh"].ToString();
                string dang_ky_tb_header_id = row_cur["dang_ky_tb_header_id"].ToString();
                string code_don_vi = row_cur["code_don_vi"].ToString();
                double ket_qua_dvd_chuan;
                Series serial_don_vi = xrchart_main.Series["don_vi"];
                serial_don_vi.Points.Clear();
                if (row_cur["ket_qua_dvd_chuan"] != DBNull.Value)
                {
                    ket_qua_dvd_chuan = Convert.ToDouble(row_cur["ket_qua_dvd_chuan"].ToString());
                    point_all = new SeriesPoint(ket_qua_dvd_chuan, -0.2);
                    serial_don_vi.Points.Add(point_all);
                }
                string full_name_cur = full_name.Replace("para01", string.Format("{0}_{1}", code_don_vi, id_hinh));
                report.CreateDocument();
                report.ExportToImage(full_name_cur, System.Drawing.Imaging.ImageFormat.Bmp);
                sql = string.Format("insert into iwkc_bang_phan_tich_file_char (name, dot_detail_id, thong_so_id, bang_phan_tich_id, full_file) Values" +
                    " ('{0}', {1}, {2}, {3}, '{4}')" +
                    " ", id_hinh, dot_detail_id, thong_so_id, bang_phan_tich_id, full_name_cur);
                common_sql.ExecuteNoneQueryPostgree(sql, server, port, database_name);
                i = i + 1;
            }
            return true;
        }
    }
}
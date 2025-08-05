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
using System.Text;

namespace IWKCService.sync_database
{
    public class sync_database_dltho
    {
        private static readonly log4net.ILog log_check = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public static bool ExecuteInsertIntoCifAllDate(DataTable dt, string server, int port, string database_name)
        {
            string sql_insert = "DROP TABLE dv_cif_all_date;";
            int result_ex = common_sql.ExecuteNoneQueryPostgree(sql_insert, server, port, database_name);
            sql_insert = CreateSQLTableCifAllDate();
            log_check.Error(string.Format("Bat dau tao bang dv_cif_all_date: {0}", sql_insert));
            result_ex = common_sql.ExecuteNoneQueryPostgree(sql_insert, server, port, database_name);
            sql_insert = "INSERT INTO dv_cif_all_date (name, datadate, cfcifn, cfindi, cflgid, cfclas, cfbust " +
            ", cfcitz, branch, cfna1, cfna2, cfsscd, cfssno, cfidi6, cfidi7, cfirmk, cfna7" +
            ", update_type, cfsic2, cfsic3, cfsic7, cfsic8, cfuic1, cfuic2, cfeadd) VALUES";
            string sql_row = "";
            int num_row = 1;
            result_ex = 1;
            int curr_i = 0;
            foreach (DataRow dataRow in dt.Rows)
            {                
                string datadate = dataRow["datadate"].ToString().Trim();
                string cfcifn = dataRow["cfcifn"].ToString().Trim();
                string cfindi = dataRow["cfindi"].ToString().Trim();
                string cflgid = dataRow["cflgid"].ToString().Trim();
                string cfclas = dataRow["cfclas"].ToString().Trim();
                string cfbust = dataRow["cfbust"].ToString().Trim();
                string cfcitz = dataRow["cfcitz"].ToString().Trim();
                string branch = dataRow["branch"].ToString().Trim();
                string cfna1 = dataRow["cfna1"].ToString().Trim().Replace("'", "''");
                string cfna2 = dataRow["cfna2"].ToString().Trim().Replace("'", "''");
                string cfsscd = dataRow["cfsscd"].ToString().Trim();
                string cfssno = dataRow["cfssno"].ToString().Trim();
                string cfidi6 = dataRow["cfidi6"].ToString().Trim();
                string cfidi7 = dataRow["cfidi7"].ToString().Trim();
                string cfirmk = dataRow["cfirmk"].ToString().Trim().Replace("'", "''");
                string cfna7 = dataRow["cfna7"].ToString().Trim().Replace("'", "''");
                string update_type = "0";
                string cfsic2 = dataRow["cfsic2"].ToString().Trim();
                string cfsic3 = dataRow["cfsic3"].ToString().Trim();
                string cfsic7 = dataRow["cfsic7"].ToString().Trim();
                string cfsic8 = dataRow["cfsic8"].ToString().Trim();
                string cfuic1 = dataRow["cfuic1"].ToString().Trim();
                string cfuic2 = dataRow["cfuic2"].ToString().Trim();
                string cfeadd = dataRow["cfeadd"].ToString().Trim().Replace("'", "''");
                string sql_row_cur = string.Format("(N'{0}', N'{1}', {2}, N'{3}', N'{4}', N'{5}', N'{6}', N'{7}', N'{8}', N'{9}', N'{10}', N'{11}'" +
                ", N'{12}', N'{13}', N'{14}', N'{15}', N'{16}', {17}, N'{18}', N'{19}', N'{20}', N'{21}', N'{22}', '{23}', N'{24}'" +
                ")"
                    , cfcifn, datadate, cfcifn, cfindi, cflgid, cfclas, cfbust, cfcitz
                    , branch, cfna1, cfna2, cfsscd, cfssno, cfidi6, cfidi7, cfirmk, cfna7
                    , update_type, cfsic2, cfsic3, cfsic7, cfsic8
                    , cfuic1, cfuic2, cfeadd);
                sql_row = sql_row + sql_row_cur + ",";
                num_row += 1;
                if (num_row >= 1000)
                {
                    sql_row = sql_row.Trim(',');
                    result_ex = common_sql.ExecuteNoneQueryPostgree(sql_insert + sql_row, server, port, database_name);
                    num_row = 1;
                    sql_row = "";
                }
                curr_i += 1;
            }
            if (sql_row != "")
            {
                sql_row = sql_row.Trim(',');
                result_ex = common_sql.ExecuteNoneQueryPostgree(sql_insert + sql_row, server, port, database_name);
            }
            return true;
        }

        private static string CreateSQLTableCifAllDate()
        {
            string sresult = "";
            sresult = "" +
                " CREATE TABLE dv_cif_all_date" +
                " ( " +
                " id serial NOT NULL, " +
                " create_uid integer," +
                " create_date timestamp without time zone," +
                " write_uid integer," +
                " write_date timestamp without time zone," +
                " cfidi7 character varying(10)," +
                " cfbust character varying(10)," +
                " cfna7 character varying(40)," +
                " cfcitz character varying(3)," +
                " cfna1 character varying(40)," +
                " cfna2 character varying(40)," +
                " cfidi6 character varying(10)," +
                " cfssno character varying(40)," +
                " name character varying(250)," +
                " cfcifn integer," +
                " cfirmk character varying(50)," +
                " cfindi character varying(1)," +
                " cfsscd character varying(3)," +
                " cfclas character varying(1)," +
                " cflgid character varying(3)," +
                " note character varying(250)," +
                " update_type integer," +
                " branch character varying(3)," +
                " datadate character varying(50)," +
                " cfsic8 character varying(1)," +
                " cfsic2 character varying(1)," +
                " cfsic3 character varying(1)," +
                " cfsic7 character varying(1)," +
                " cfuic2 character varying(1)," +
                " cfuic1 character varying(1)," +
                " cfeadd character varying(30)," +
                " CONSTRAINT dv_cif_all_date_pkey PRIMARY KEY (id)," +
                " CONSTRAINT dv_cif_all_date_create_uid_fkey FOREIGN KEY (create_uid)" +
                " REFERENCES res_users (id) MATCH SIMPLE" +
                " ON UPDATE NO ACTION ON DELETE SET NULL," +
                " CONSTRAINT dv_cif_all_date_write_uid_fkey FOREIGN KEY (write_uid)" +
                " REFERENCES res_users (id) MATCH SIMPLE" +
                " ON UPDATE NO ACTION ON DELETE SET NULL" +
                " )" +
                " WITH (" +
                " OIDS=FALSE" +
                " );" +
                " ALTER TABLE dv_cif_all_date" +
                " OWNER TO openpg;" +
                " COMMENT ON TABLE dv_cif_all_date" +
                " IS 'dv.cif.all.date';" +
                " COMMENT ON COLUMN dv_cif_all_date.cfidi7 IS 'cfidi7-NCap';" +
                " COMMENT ON COLUMN dv_cif_all_date.cfbust IS 'cfbust';" +
                " COMMENT ON COLUMN dv_cif_all_date.create_date IS 'Created on';" +
                " COMMENT ON COLUMN dv_cif_all_date.write_date IS 'Last Updated on';" +
                " COMMENT ON COLUMN dv_cif_all_date.cfna7 IS 'cfna7-TT';" +
                " COMMENT ON COLUMN dv_cif_all_date.cfcitz IS 'cfcitz-QTich';" +
                " COMMENT ON COLUMN dv_cif_all_date.cfna1 IS 'cfna1-Tên';" +
                " COMMENT ON COLUMN dv_cif_all_date.cfna2 IS 'cfna2-Địa chỉ';" +
                " COMMENT ON COLUMN dv_cif_all_date.cfidi6 IS 'cfidi6-NCâp';" +
                " COMMENT ON COLUMN dv_cif_all_date.cfssno IS 'cfssno-CMND';" +
                " COMMENT ON COLUMN dv_cif_all_date.write_uid IS 'Last Updated by';" +
                " COMMENT ON COLUMN dv_cif_all_date.name IS 'Tên';" +
                " COMMENT ON COLUMN dv_cif_all_date.create_uid IS 'Created by';" +
                " COMMENT ON COLUMN dv_cif_all_date.cfcifn IS 'Số cif';" +
                " COMMENT ON COLUMN dv_cif_all_date.cfirmk IS 'cfirmk-Nơi cấp';" +
                " COMMENT ON COLUMN dv_cif_all_date.cfindi IS 'cfindi';" +
                " COMMENT ON COLUMN dv_cif_all_date.cfsscd IS 'cfsscd';" +
                " COMMENT ON COLUMN dv_cif_all_date.cfclas IS 'cfclas-Loại KH';" +
                " COMMENT ON COLUMN dv_cif_all_date.cflgid IS 'cflgid';" +
                " COMMENT ON COLUMN dv_cif_all_date.note IS 'Ghi chú';" +
                " COMMENT ON COLUMN dv_cif_all_date.update_type IS 'Loại update';" +
                " COMMENT ON COLUMN dv_cif_all_date.branch IS 'Chi nhánh';" +
                " COMMENT ON COLUMN dv_cif_all_date.datadate IS 'Ngày update';" +
                " COMMENT ON COLUMN dv_cif_all_date.cfsic8 IS 'cfsic8-DN QĐ BIDV';" +
                " COMMENT ON COLUMN dv_cif_all_date.cfsic2 IS 'cfsic2-DN Lớn';" +
                " COMMENT ON COLUMN dv_cif_all_date.cfsic3 IS 'cfsic3-DN Vừa Nhỏ';" +
                " COMMENT ON COLUMN dv_cif_all_date.cfsic7 IS 'cfsic7-DN Siêu Nhỏ';" +
                " COMMENT ON COLUMN dv_cif_all_date.cfuic2 IS 'cfuic2-TT tuân thủ FATCA';" +
                " COMMENT ON COLUMN dv_cif_all_date.cfuic1 IS 'cfuic1-Phân loại KH FATCA';" +
                " COMMENT ON COLUMN dv_cif_all_date.cfeadd IS 'cfeadd-email';" +                
                "";
            return sresult;
        }

        public static bool ExecuteInsertIntoCFMast(DataTable dt, string server, int port, string database_name)
        {

            int result_ex = 1;
            string sql_insert = "DROP TABLE dv_cfmast;";
            result_ex = common_sql.ExecuteNoneQueryPostgree(sql_insert, server, port, database_name);
            sql_insert = CreateSQLTableCFmast();
            //log_check.Error(string.Format("Bat dau tao bang dv_cfmast: {0}", sql_insert));
            result_ex = common_sql.ExecuteNoneQueryPostgree(sql_insert, server, port, database_name);
            sql_insert = "INSERT INTO dv_cfmast (name, datadate, cfcifn, cfindi, cflgid, cfclas" +
            ", cfbust " +
            ", cfcitz, branch, cfname, cfaddr, cfsscd, cfssno, cfidi6, cfna7 " +
            ", cforg6, taxcod, lmdate, cfmuid, dienthoai, fax, coname, cfbir6, cfbird " +
            ", cfbirdt, cfsex, cfsic3, cfsic5, mobil, update_type " +
            ", cfsic2, cfsic7, cfsic8, cfuic1, cfuic2, email" + 
            ") VALUES";
            string sql_row = "";
            int num_row = 1;
            StringBuilder sb = new StringBuilder();
            int curr_i = 0;
            foreach (DataRow dataRow in dt.Rows)
            {
                string datadate = dataRow["datadate"].ToString().Trim();
                string cfcifn = dataRow["cfcifn"].ToString().Trim();
                string cfindi = dataRow["cfindi"].ToString().Trim();
                string cflgid = dataRow["cflgid"].ToString().Trim();
                string cfclas = dataRow["cfclas"].ToString().Trim();
                string cfbust = dataRow["cfbust"].ToString().Trim();
                string cfcitz = dataRow["cfcitz"].ToString().Trim();
                string branch = dataRow["branch"].ToString().Trim();
                string cfna1 = dataRow["cfname"].ToString().Trim().Replace("'", "''");
                string cfna2 = dataRow["cfaddr"].ToString().Trim().Replace("'", "''");
                string cfsscd = dataRow["cfsscd"].ToString().Trim().Replace("'", "''");
                string cfssno = dataRow["cfssno"].ToString().Trim().Replace("'", "''");
                string cfidi6 = dataRow["cfidi6"].ToString().Trim().Replace("'", "''");
                string cfna7 = dataRow["cfna7"].ToString().Trim().Replace("'", "''");
                string cforg6 = dataRow["cforg6"].ToString().Trim().Replace("'", "''");
                string taxcod = dataRow["taxcod"].ToString().Trim().Replace("'", "''");
                string lmdate = dataRow["lmdate"].ToString().Trim().Replace("'", "''");
                string cfmuid = dataRow["cfmuid"].ToString().Trim().Replace("'", "''");
                string dienthoai = dataRow["dienthoai"].ToString().Trim().Replace("'", "''");
                string fax = dataRow["fax"].ToString().Trim().Replace("'", "''");
                string coname = dataRow["coname"].ToString().Trim().Replace("'", "''");
                string cfbir6 = dataRow["cfbir6"].ToString().Trim().Replace("'", "''");
                string cfbird = dataRow["cfbird"].ToString().Trim().Replace("'", "''");
                string cfbirdt = dataRow["cfbirdt"].ToString().Trim().Replace("'", "''");
                string cfsex = dataRow["cfsex"].ToString().Trim().Replace("'", "''");
                string cfsic3 = dataRow["cfsic3"].ToString().Trim().Replace("'", "''");
                string cfsic5 = dataRow["cfsic5"].ToString().Trim().Replace("'", "''");
                string mobil = dataRow["mobil"].ToString().Trim().Replace("'", "''");
                string update_type = "0";
                string cfsic2 = dataRow["cfsic2"].ToString().Trim();
                string cfsic7 = dataRow["cfsic7"].ToString().Trim();
                string cfsic8 = dataRow["cfsic8"].ToString().Trim();
                string cfuic1 = dataRow["cfuic1"].ToString().Trim();
                string cfuic2 = dataRow["cfuic2"].ToString().Trim();
                string email = dataRow["email"].ToString().Trim().Replace("'", "''");
                string sql_row_cur = string.Format("(N'{0}', N'{1}', {2}, N'{3}', N'{4}', N'{5}', N'{6}', N'{7}', N'{8}', N'{9}'" +
                    ", N'{10}', N'{11}', N'{12}', N'{13}', N'{14}', N'{15}', N'{16}', N'{17}', N'{18}', N'{19}'" +
                    ", N'{20}', N'{21}', N'{22}', N'{23}', N'{24}', N'{25}', N'{26}', N'{27}', N'{28}', {29}" +
                    ", N'{30}', N'{31}', N'{32}', N'{33}', N'{34}', N'{35}'" +
                    ")"
                    , cfcifn, datadate, cfcifn, cfindi, cflgid, cfclas, cfbust, cfcitz
                    , branch, cfna1, cfna2, cfsscd, cfssno, cfidi6, cfna7
                    , cforg6, taxcod, lmdate, cfmuid, dienthoai, fax, coname, cfbir6, cfbird
                    , cfbirdt, cfsex, cfsic3, cfsic5, mobil, update_type
                    , cfsic2, cfsic7, cfsic8
                    , cfuic1, cfuic2, email
                    );
                sb.Append(sql_row_cur + ",");
                //sql_row = sql_row + sql_row_cur + ",";
                num_row += 1;
                if (num_row >= 500)
                {
                    sql_row = sb.ToString().Trim(',');
                    result_ex = common_sql.ExecuteNoneQueryPostgree(sql_insert + sql_row, server, port, database_name);
                    num_row = 1;
                    sql_row = "";
                    sb = new StringBuilder();
                }
                curr_i += 1;
            }
            if (sql_row != "")
            {
                sql_row = sql_row.Trim(',');
                result_ex = common_sql.ExecuteNoneQueryPostgree(sql_insert + sql_row, server, port, database_name);
            }
            return true;
        }

        private static string CreateSQLTableCFmast()
        {   
            string sresult = "";
            sresult = "" +
                "CREATE TABLE dv_cfmast " +
                " ( " +
                " id serial NOT NULL, " +
                " create_uid integer," +
                " create_date timestamp without time zone," +
                " write_uid integer," +
                " write_date timestamp without time zone," +
                " name character varying(250)," +
                " cfmuid character varying(40)," +
                " cfsex character varying(40)," +
                " cfidi7 character varying(10)," +
                " cfbust character varying(10)," +
                " cfbird character varying(40)," +
                " cfidi6 character varying(10)," +
                " cfaddr character varying(80)," +
                " cfsic3 character varying(1)," +
                " mobil character varying(40)," +
                " cfsic5 character varying(40)," +
                " lmdate character varying(40)," +
                " cfname character varying(80)," +
                " cfclas character varying(1)," +
                " cflgid character varying(3)," +
                " branch character varying(5)," +
                " datadate character varying(50)," +
                " cfbir6 character varying(40)," +
                " cforg6 character varying(40)," +
                " fax character varying(40)," +
                " cfindi character varying(1)," +
                " cfna7 character varying(40)," +
                " cfcitz character varying(3)," +
                " coname character varying(40)," +
                " cfssno character varying(40)," +
                " dienthoai character varying(40)," +
                " cfcifn integer," +
                " cfirmk character varying(50)," +
                " cfsscd character varying(3)," +
                " taxcod character varying(40)," +
                " update_type integer," +
                " cfbirdt character varying(40)," +
                " cfsic8 character varying(1)," +
                " cfsic2 character varying(1)," +
                " cfsic7 character varying(1)," +
                " email character varying(30)," +
                " cfuic1 character varying(1)," +
                " cfuic2 character varying(1)," +
                " CONSTRAINT dv_cfmast_pkey PRIMARY KEY (id)," +
                " CONSTRAINT dv_cfmast_create_uid_fkey FOREIGN KEY (create_uid)" +
                " REFERENCES res_users (id) MATCH SIMPLE" +
                " ON UPDATE NO ACTION ON DELETE SET NULL," +
                " CONSTRAINT dv_cfmast_write_uid_fkey FOREIGN KEY (write_uid)" +
                " REFERENCES res_users (id) MATCH SIMPLE" +
                " ON UPDATE NO ACTION ON DELETE SET NULL" +
                " )" +
                " WITH (" +
                " OIDS=FALSE" +
                " );" +
                " ALTER TABLE dv_cfmast" +
                " OWNER TO openpg;" +
                " COMMENT ON TABLE dv_cfmast" +
                " IS 'dv.cfmast';" +
                " COMMENT ON COLUMN dv_cfmast.cfmuid IS 'cfmuid-TT';" +
                " COMMENT ON COLUMN dv_cfmast.cfsex IS 'cfsex-GT';" +
                " COMMENT ON COLUMN dv_cfmast.cfidi7 IS 'cfidi7-Nơi Cap';" +
                " COMMENT ON COLUMN dv_cfmast.cfbust IS 'cfbust';" +
                " COMMENT ON COLUMN dv_cfmast.create_date IS 'Created on';" +
                " COMMENT ON COLUMN dv_cfmast.write_date IS 'Last Updated on';" +
                " COMMENT ON COLUMN dv_cfmast.write_uid IS 'Last Updated by';" +
                " COMMENT ON COLUMN dv_cfmast.cfbird IS 'cfbird-TT';" +
                " COMMENT ON COLUMN dv_cfmast.cfidi6 IS 'cfidi6-Ngày Câp';" +
                " COMMENT ON COLUMN dv_cfmast.cfaddr IS 'cfna2-Địa chỉ';" +
                " COMMENT ON COLUMN dv_cfmast.cfsic3 IS 'cfsic3-TT';" +
                " COMMENT ON COLUMN dv_cfmast.mobil IS 'mobil-TT';" +
                " COMMENT ON COLUMN dv_cfmast.cfsic5 IS 'cfsic5-TT';" +
                " COMMENT ON COLUMN dv_cfmast.create_uid IS 'Created by';" +
                " COMMENT ON COLUMN dv_cfmast.lmdate IS 'lmdate-TT';" +
                " COMMENT ON COLUMN dv_cfmast.cfname IS 'cfna1-Tên';" +
                " COMMENT ON COLUMN dv_cfmast.cfclas IS 'cfclas-Loại KH';" +
                " COMMENT ON COLUMN dv_cfmast.cflgid IS 'cflgid';" +
                " COMMENT ON COLUMN dv_cfmast.branch IS 'Chi nhánh';" +
                " COMMENT ON COLUMN dv_cfmast.datadate IS 'Ngày update';" +
                " COMMENT ON COLUMN dv_cfmast.cfbir6 IS 'cfbir6-TT';" +
                " COMMENT ON COLUMN dv_cfmast.cforg6 IS 'cforg6 - Ngày tạo Cif';" +
                " COMMENT ON COLUMN dv_cfmast.fax IS 'fax-TT';" +
                " COMMENT ON COLUMN dv_cfmast.cfindi IS 'cfindi';" +
                " COMMENT ON COLUMN dv_cfmast.cfna7 IS 'cfna7-TT';" +
                " COMMENT ON COLUMN dv_cfmast.cfcitz IS 'cfcitz-QTich';" +
                " COMMENT ON COLUMN dv_cfmast.coname IS 'coname-Tên chủ công ty';" +
                " COMMENT ON COLUMN dv_cfmast.cfssno IS 'cfssno-CMND';" +
                " COMMENT ON COLUMN dv_cfmast.dienthoai IS 'dienthoai-TT';" +
                " COMMENT ON COLUMN dv_cfmast.name IS 'Tên';" +
                " COMMENT ON COLUMN dv_cfmast.cfcifn IS 'Số cif';" +
                " COMMENT ON COLUMN dv_cfmast.cfirmk IS 'cfirmk-Nơi cấp';" +
                " COMMENT ON COLUMN dv_cfmast.cfsscd IS 'cfsscd';" +
                " COMMENT ON COLUMN dv_cfmast.taxcod IS 'taxcod-MST';" +
                " COMMENT ON COLUMN dv_cfmast.update_type IS 'Loại update';" +
                " COMMENT ON COLUMN dv_cfmast.cfbirdt IS 'cfbirdt-Ngay Sinh';" +
                " COMMENT ON COLUMN dv_cfmast.cfsic8 IS 'cfsic8-DN QĐ BIDV';" +
                " COMMENT ON COLUMN dv_cfmast.cfsic2 IS 'cfsic2-DN Lớn';" +
                " COMMENT ON COLUMN dv_cfmast.cfsic7 IS 'cfsic7-DN Siêu Nhỏ';" +
                " COMMENT ON COLUMN dv_cfmast.email IS 'email-email';" +
                " COMMENT ON COLUMN dv_cfmast.cfuic1 IS 'cfuic1-Phân loại KH FATCA';" +
                " COMMENT ON COLUMN dv_cfmast.cfuic2 IS 'cfuic2-TT tuân thủ FATCA';" + 
                "";
            return sresult;
        }
            
        public static bool ExecuteInsertInto_dv_ftp_dlt_ln_dd(DataTable dt, string server, int port, string database_name, string table_insert,
            string s_yyyy_mm_dd)
        {

            int result_ex = 1;
            string sql_insert = "";
            sql_insert = string.Format("delete from {0} where datadate = '{1}'", table_insert, s_yyyy_mm_dd);
            result_ex = common_sql.ExecuteNoneQueryPostgree(sql_insert, server, port, database_name);
            sql_insert = string.Format("INSERT INTO {0} (datadate,	srcsys_id,	acctyp_id,	acc_id,	loaits_id,	" + 
                "branch_id,	subbrn_id,	curr_id,	car_no,	dltckt_id,	cus_id,	acname,	cfbust_id,	class_id,	" + 
                "cusgrp_id,	phanhe_id,	prod0_id,	glgroup,	glacct_id,	tmcode_id,	term_days,	xhtd_id,	" + 
                "qmdn_id,	pln_id,	odu_id,	purcod_id,	part_id,	dealstsid,	kyhan_dn,	kyhan_tt,	kyhan_ml,	" + 
                "r_ftp_rth,	r_ftp_mcs,	r_ftp_mkh,	r_ftp_mbs,	r_ftp_mv,	r_ftp_bcs,	r_ftp_bkh,	r_ftp_bbs,	" + 
                " r_ftp_bv,	laisuatth,	tygia,	laisuat,	snthucgui,	sodu,	sotienrth,	cpftpcoso,	cpftp_bs, " + 
                "so_cp_ftp,	tnftpcoso,	tnftp_bs,	dctng_rth,	so_tn_ftp,	ngaymo,	ngayapftp,	ndcls_tt,	" + 
                " ndcls_dn,	n_denhan,	n_daohancu,	ngayxxls,	kyhan,	project_id,	cfsic3_id,	dkcc_id, " + 
                " kydinhgia,	madinhgia,	csachftp,	ploaidkcc" +
            ") VALUES", table_insert);
            string sql_row = "";
            int num_row = 1;
            StringBuilder sb = new StringBuilder();
            int curr_i = 0;
            foreach (DataRow dataRow in dt.Rows)
            {
                string datadate = common_function.convert_date_time_to_yyyy_mm_dd(dataRow["datadate"].ToString().Trim());
                string srcsys_id = dataRow["srcsys_id"].ToString().Trim();
                string acctyp_id = dataRow["acctyp_id"].ToString().Trim();
                string acc_id = dataRow["acc_id"].ToString().Trim().Replace("'", "''");
                string loaits_id = dataRow["loaits_id"].ToString().Trim().Replace("'", "''");
                string branch_id = dataRow["branch_id"].ToString().Trim().Replace("'", "''");
                string subbrn_id = dataRow["subbrn_id"].ToString().Trim().Replace("'", "''");
                string curr_id = dataRow["curr_id"].ToString().Trim().Replace("'", "''");
                string car_no = dataRow["car_no"].ToString().Trim().Replace("'", "''");
                string dltckt_id = dataRow["dltckt_id"].ToString().Trim().Replace("'", "''");
                string cus_id = dataRow["cus_id"].ToString().Trim().Replace("'", "''");
                string acname = dataRow["acname"].ToString().Trim().Replace("'", "''");
                string cfbust_id = dataRow["cfbust_id"].ToString().Trim().Replace("'", "''");
                string class_id = dataRow["class_id"].ToString().Trim().Replace("'", "''");
                string cusgrp_id = dataRow["cusgrp_id"].ToString().Trim().Replace("'", "''");
                string phanhe_id = dataRow["phanhe_id"].ToString().Trim().Replace("'", "''");
                string prod0_id = dataRow["prod0_id"].ToString().Trim().Replace("'", "''");
                string glgroup = dataRow["glgroup"].ToString().Trim().Replace("'", "''");
                string glacct_id = dataRow["glacct_id"].ToString().Trim().Replace("'", "''");
                string tmcode_id = dataRow["tmcode_id"].ToString().Trim().Replace("'", "''");
                string term_days = dataRow["term_days"].ToString().Trim().Replace("'", "''");
                string xhtd_id = dataRow["xhtd_id"].ToString().Trim().Replace("'", "''");
                string qmdn_id = dataRow["qmdn_id"].ToString().Trim().Replace("'", "''");
                string pln_id = dataRow["pln_id"].ToString().Trim().Replace("'", "''");
                string odu_id = dataRow["odu_id"].ToString().Trim().Replace("'", "''");
                string purcod_id = dataRow["purcod_id"].ToString().Trim().Replace("'", "''");
                string part_id = dataRow["part_id"].ToString().Trim().Replace("'", "''");
                string dealstsid = dataRow["dealstsid"].ToString().Trim().Replace("'", "''");
                string kyhan_dn = dataRow["kyhan_dn"].ToString().Trim().Replace("'", "''");
                string kyhan_tt = dataRow["kyhan_tt"].ToString().Trim().Replace("'", "''");
                string kyhan_ml = dataRow["kyhan_ml"].ToString().Trim().Replace("'", "''");
                string r_ftp_rth = dataRow["r_ftp_rth"].ToString().Trim().Replace("'", "''");
                string r_ftp_mcs = dataRow["r_ftp_mcs"].ToString().Trim().Replace("'", "''");
                string r_ftp_mkh = dataRow["r_ftp_mkh"].ToString().Trim().Replace("'", "''");
                string r_ftp_mbs = dataRow["r_ftp_mbs"].ToString().Trim().Replace("'", "''");
                string r_ftp_mv = dataRow["r_ftp_mv"].ToString().Trim().Replace("'", "''");
                string r_ftp_bcs = dataRow["r_ftp_bcs"].ToString().Trim().Replace("'", "''");
                string r_ftp_bkh = dataRow["r_ftp_bkh"].ToString().Trim().Replace("'", "''");
                string r_ftp_bbs = dataRow["r_ftp_bbs"].ToString().Trim().Replace("'", "''");
                string r_ftp_bv = dataRow["r_ftp_bv"].ToString().Trim().Replace("'", "''");
                string laisuatth = dataRow["laisuatth"].ToString().Trim().Replace("'", "''");
                string tygia = dataRow["tygia"].ToString().Trim().Replace("'", "''");
                string laisuat = dataRow["laisuat"].ToString().Trim().Replace("'", "''");
                string snthucgui = dataRow["snthucgui"].ToString().Trim().Replace("'", "''");
                string sodu = dataRow["sodu"].ToString().Trim().Replace("'", "''");
                if (table_insert == "dv_ftp_dlt_dd" && Convert.ToDouble(sodu) >= 0)
                {
                    continue;
                }
                string sotienrth = dataRow["sotienrth"].ToString().Trim().Replace("'", "''");
                string cpftpcoso = dataRow["cpftpcoso"].ToString().Trim().Replace("'", "''");
                string cpftp_bs = dataRow["cpftp_bs"].ToString().Trim().Replace("'", "''");
                string so_cp_ftp = dataRow["so_cp_ftp"].ToString().Trim().Replace("'", "''");
                string tnftpcoso = dataRow["tnftpcoso"].ToString().Trim().Replace("'", "''");
                string tnftp_bs = dataRow["tnftp_bs"].ToString().Trim().Replace("'", "''");
                string dctng_rth = dataRow["dctng_rth"].ToString().Trim().Replace("'", "''");
                string so_tn_ftp = dataRow["so_tn_ftp"].ToString().Trim().Replace("'", "''");
                string ngaymo = common_function.convert_date_time_to_yyyy_mm_dd(dataRow["ngaymo"].ToString().Trim());
                string ngayapftp = common_function.convert_date_time_to_yyyy_mm_dd(dataRow["ngayapftp"].ToString().Trim());
                string ndcls_tt = common_function.convert_date_time_to_yyyy_mm_dd(dataRow["ndcls_tt"].ToString().Trim());
                string ndcls_dn = common_function.convert_date_time_to_yyyy_mm_dd(dataRow["ndcls_dn"].ToString().Trim());
                string n_denhan = common_function.convert_date_time_to_yyyy_mm_dd(dataRow["n_denhan"].ToString().Trim());
                string n_daohancu = common_function.convert_date_time_to_yyyy_mm_dd(dataRow["n_daohancu"].ToString().Trim());
                string ngayxxls = common_function.convert_date_time_to_yyyy_mm_dd(dataRow["ngayxxls"].ToString().Trim());
                string kyhan = dataRow["kyhan"].ToString().Trim().Replace("'", "''");
                string project_id = dataRow["project_id"].ToString().Trim().Replace("'", "''");
                string cfsic3_id = dataRow["cfsic3_id"].ToString().Trim().Replace("'", "''");
                string dkcc_id = dataRow["dkcc_id"].ToString().Trim().Replace("'", "''");
                string kydinhgia = dataRow["kydinhgia"].ToString().Trim().Replace("'", "''");
                string madinhgia = dataRow["madinhgia"].ToString().Trim().Replace("'", "''");
                string csachftp = dataRow["csachftp"].ToString().Trim().Replace("'", "''");
                string ploaidkcc = dataRow["ploaidkcc"].ToString().Trim().Replace("'", "''");
                string v_53_59  = "";
                if (ngaymo == "") { v_53_59 += "null,"; } else { v_53_59 += string.Format("'{0}',", ngaymo); }
                if (ngayapftp == "") { v_53_59 += "null,"; } else { v_53_59 += string.Format("'{0}',", ngayapftp); }
                if (ndcls_tt == "") { v_53_59 += "null,"; } else { v_53_59 += string.Format("'{0}',", ndcls_tt); }
                if (ndcls_dn == "") { v_53_59 += "null,"; } else { v_53_59 += string.Format("'{0}',", ndcls_dn); }
                if (n_denhan == "") { v_53_59 += "null,"; } else { v_53_59 += string.Format("'{0}',", n_denhan); }
                if (n_daohancu == "") { v_53_59 += "null,"; } else { v_53_59 += string.Format("'{0}',", n_daohancu); }
                if (ngayxxls == "") { v_53_59 += "null,"; } else { v_53_59 += string.Format("'{0}',", ngayxxls); }

                string sql_row_cur = string.Format("('{0}', N'{1}', N'{2}', N'{3}', N'{4}', N'{5}', N'{6}', N'{7}', N'{8}', {9}" +
                    ", N'{10}', N'{11}', N'{12}', N'{13}', N'{14}', N'{15}', N'{16}', {17}, '{18}', N'{19}'" +
                    ", {20}, N'{21}', N'{22}', N'{23}', N'{24}', N'{25}', N'{26}', N'{27}', N'{28}', N'{29}'" +
                    ", N'{30}', {31}, {32}, {33}, {34}, {35}, {36}, {37}, {38}, {39}" +
                    ", {40}, {41}, {42}, {43}, {44}, {45}, {46}, {47}, {48}, {49}" +
                    ", {50}, {51}, {52}, {53}" +
                    " {60}, N'{21}', N'{62}', N'{63}', {64}, N'{65}', N'{66}', N'{67}' " +
                    ")"
                    , datadate,srcsys_id,acctyp_id,acc_id,loaits_id,branch_id,subbrn_id,curr_id,car_no,dltckt_id,
                    cus_id,acname,cfbust_id,class_id,cusgrp_id,phanhe_id,prod0_id,glgroup,glacct_id,tmcode_id,
                    term_days,xhtd_id,qmdn_id,pln_id,odu_id,purcod_id,part_id,dealstsid,kyhan_dn,kyhan_tt,
                    kyhan_ml,r_ftp_rth,r_ftp_mcs,r_ftp_mkh,r_ftp_mbs,r_ftp_mv,r_ftp_bcs,r_ftp_bkh,r_ftp_bbs,r_ftp_bv,
                    laisuatth,tygia,laisuat,snthucgui,sodu,sotienrth,cpftpcoso,cpftp_bs,so_cp_ftp,tnftpcoso,
                    tnftp_bs, dctng_rth, so_tn_ftp, v_53_59, ngayapftp, ndcls_tt, ndcls_dn, n_denhan, n_daohancu, ngayxxls,
                    kyhan,project_id,cfsic3_id,dkcc_id,kydinhgia,madinhgia,csachftp,ploaidkcc
                    );
                sb.Append(sql_row_cur + ",");
                //sql_row = sql_row + sql_row_cur + ",";
                num_row += 1;
                if (num_row >= 500)
                {
                    sql_row = sb.ToString().Trim(',');
                    //log_check.Error(string.Format("bat dau chay sql {0}", sql_insert + sql_row));
                    result_ex = common_sql.ExecuteNoneQueryPostgree(sql_insert + sql_row, server, port, database_name);
                    //log_check.Error(string.Format("ket thuc chay sql "));
                    num_row = 1;
                    sql_row = "";
                    sb = new StringBuilder();
                }
                curr_i += 1;
            }
            if (sb.ToString() != "")
            {
                sql_row = sb.ToString().Trim(',');
                result_ex = common_sql.ExecuteNoneQueryPostgree(sql_insert + sql_row, server, port, database_name);
            }
            return true;
        }

        public static string ExecuteInsertInto_DLTHO(DataTable dt, string server, int port, string database_name, string table_postgree,
            string table_fox, string table_fox_not_date, string s_yyyy_mm_dd, string table_postgree_cur, int type_get) 
            //// type_get = 0 neu lay bang du lieu chinh, = 1 thi lay vao bang du lieu hien hanh
        {
            string sresult = "success";
            try
            {
                int result_ex = 1;
                string sql_insert = "";
                string sql = "";
                sql_insert = string.Format("delete from {0} where datadate = '{1}'", table_postgree, s_yyyy_mm_dd);
                result_ex = common_sql.ExecuteNoneQueryPostgree(sql_insert, server, port, database_name);
                sql_insert = string.Format("INSERT INTO {0} ", table_postgree);
                sql = string.Format(" select col_name_posg, col_name_sql, b.name as col_type_sql_fox, c.name as col_type_sql_pos, hieuluc ");
                sql += string.Format(" from dv_sync_from_fox_detail a left join dv_col_type_sql b on a.col_type_sql_fox_id = b.id ");
                sql += string.Format(" left join dv_col_type_sql c on a.col_type_sql_pos_id = c.id ");
                sql += string.Format(" left join dv_sync_to_sql_header d on a.sync_to_sql_header_id = d.id ");
                if (type_get == 0)
                {
                    sql += string.Format(" where a.hieuluc = True and  d.name = '{0}' and d.name_fox = '{1}'", table_postgree, table_fox_not_date);
                }
                else
                {
                    sql += string.Format(" where a.hieuluc = True and  d.table_current = '{0}' and d.name_fox = '{1}'", table_postgree, table_fox_not_date);
                }
                
                DataTable dt_field_name = common_sql.GetData(sql, server, port, database_name);
                string sql_insert_pre = "(";
                string sql_insert_value = string.Format("INSERT INTO {0} ", table_postgree);
                foreach (DataRow dataRow in dt_field_name.Rows)
                {
                    sql_insert_pre += string.Format("{0},", dataRow["col_name_posg"]);
                }
                sql_insert_pre = sql_insert_pre.Trim(',') + string.Format(") VALUES ");

                string sql_row = "";
                int num_row = 1;
                StringBuilder sb = new StringBuilder();
                int curr_i = 0;
                foreach (DataRow dataRow in dt.Rows)
                {
                    sql_insert_value = "(";
                    foreach (DataRow dataRowDetail in dt_field_name.Rows)
                    {
                        string col_type_sql_pos = dataRowDetail["col_type_sql_pos"].ToString().ToLower();
                        if (col_type_sql_pos == "char")
                        {
                            sql_insert_value += string.Format("'{0}',", dataRow[dataRowDetail["col_name_sql"].ToString()].ToString().Trim().Replace("'", "''"));
                        }
                        else if (col_type_sql_pos == "number")
                        {
                            sql_insert_value += string.Format("{0},", dataRow[dataRowDetail["col_name_sql"].ToString()].ToString().Trim());
                        }
                        else if (col_type_sql_pos == "date_t")
                        {
                            string date_value = common_function.convert_date_time_to_yyyy_mm_dd(dataRow[dataRowDetail["col_name_sql"].ToString()].ToString().Trim());
                            if (date_value == "")
                            {
                                sql_insert_value += string.Format("null,");
                            }
                            else
                            {
                                sql_insert_value += string.Format("'{0}',", date_value);
                            }
                        }
                        else if (col_type_sql_pos == "datetime_t")
                        {
                            string date_value = common_function.convert_date_time_to_yyyy_mm_dd(dataRow[dataRowDetail["col_name_sql"].ToString()].ToString().Trim());
                            if (date_value == "")
                            {
                                sql_insert_value += string.Format("null,");
                            }
                            else
                            {
                                sql_insert_value += string.Format("'{0}',", date_value);
                            }

                        }

                    }
                    sb.Append(sql_insert_value.Trim(',') + "),");
                    num_row += 1;
                    if (num_row >= 100)
                    {
                        sql_row = sb.ToString().Trim(',');
                        string sql_execute = string.Format("{0} {1} {2}", sql_insert, sql_insert_pre, sql_row);
                        //log_check.Error(string.Format("bat dau chay sql {0}", sql_execute));
                        result_ex = common_sql.ExecuteNoneQueryPostgree(sql_execute, server, port, database_name);
                        //log_check.Error(string.Format("ket thuc chay sql "));
                        num_row = 1;
                        sql_row = "";
                        sb = new StringBuilder();
                    }
                    curr_i += 1;
                }
                if (sb.ToString() != "")
                {
                    sql_row = sb.ToString().Trim(',');
                    string sql_execute = string.Format("{0} {1} {2}", sql_insert, sql_insert_pre, sql_row);
                    result_ex = common_sql.ExecuteNoneQueryPostgree(sql_execute, server, port, database_name);
                }
            }
            catch (Exception ex)
            {
                log_check.Error(string.Format("exception: {0}", ex.Message));
                sresult = ex.Message;
            }
            // 
            return sresult;

        }

        public static string ExecuteInsertInto_DLTHOCurrent(DataTable dt, string server, int port, string database_name, string table_postgree,
            string table_fox, string table_fox_not_date, string s_yyyy_mm_dd, string table_current, string get_data_cur_any_date, string num_date_cur)
        {
            string sresult = "success";
            try
            {
                int result_ex = 1;
                string sql_insert = "";
                string sql = "";
                sql = string.Format("select id from {0} where datadate > '{1}' limit 1", table_current, s_yyyy_mm_dd);
                DataTable data = common_sql.GetData(sql, server, port, database_name);
                if (data.Rows.Count == 0 || get_data_cur_any_date == "True")
                {
                    sql_insert = string.Format("drop table {0}", table_current);
                    result_ex = common_sql.ExecuteNoneQueryPostgree(sql_insert, server, port, database_name);
                    sql_insert = string.Format("select * into {0} from {1} where 1=0 ;", table_current, table_postgree);
                    result_ex = common_sql.ExecuteNoneQueryPostgree(sql_insert, server, port, database_name);
                    sql_insert = string.Format("create sequence if not exists id_{0}_seq restart with 1;", table_current);
                    sql_insert = sql_insert + string.Format("alter sequence if exists id_{0}_seq restart with 1;", table_current);
                    sql_insert = sql_insert + string.Format("alter table {0}  alter column id set default nextval('id_{0}_seq'::regclass);", table_current);
                    sql_insert = sql_insert + string.Format("alter table {0} add primary key (id);", table_current);

                    result_ex = common_sql.ExecuteNoneQueryPostgree(sql_insert, server, port, database_name);
                    sresult = ExecuteInsertInto_DLTHO(dt, server, port, database_name, table_current, table_fox, table_fox_not_date, s_yyyy_mm_dd, table_current, 1);
                    if (sresult == "success")
                    {
                        ProcessExtendDataCurrent(dt, server, port, database_name, table_current, s_yyyy_mm_dd, Convert.ToInt32(num_date_cur));
                    }
                }

            }
            catch (Exception ex)
            {
                log_check.Error(string.Format("exception: {0}", ex.Message));
                sresult = ex.Message;
            }
            // 
            return sresult;

        }
        public static string ProcessExtendDataCurrent(DataTable dt, string server, int port, string database_name, string table_current, string s_yyyy_mm_dd, int num_date_cur)
        {
            string[] a_date = s_yyyy_mm_dd.Replace("/","-").Split('-');
            int result_ex = 0;
            int year = Convert.ToInt32(a_date[0]);
            int month = Convert.ToInt32(a_date[1]);
            int days = Convert.ToInt32(a_date[2]);
            DateTime date_cur = new DateTime(year, month, days);
            DateTime date_min = date_cur.AddDays(-1 * num_date_cur);
            DateTime date_delete = date_min.AddDays(-1);
            string s_date_delete = date_delete.ToString("yyyy_MM_dd");
            string table_delete = string.Format("{0}_{1}", table_current, s_date_delete);
            string table_create_store = string.Format("{0}_{1}", table_current, date_cur.ToString("yyyy_MM_dd"));
            string sql_execute = string.Format("drop table if exists {0};", table_delete);
            sql_execute = sql_execute + string.Format("drop table if exists {0};", table_create_store);
            sql_execute = sql_execute + string.Format("select * into {0} from {1};", table_create_store, table_current);
            result_ex = common_sql.ExecuteNoneQueryPostgree(sql_execute, server, port, database_name);
            return "TRUE";
        }
    }
}
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;

namespace IWKCService
{
    public class Total_Col
    {
        public int col = -1;
        public float total = 0;

        public List<Total_Col> Total(List<Total_Col> l_total_col, Total_Col total_col)
        {
            for(int i = 0; i < l_total_col.Count(); i++)
            {
                if (l_total_col[i].col == total_col.col)
                    l_total_col[i].total += total_col.total;
            }
            return l_total_col;
        }

        public bool CheckInList(Total_Col total_col, List<Total_Col> l_total_col)
        {
            for (int i = 0; i < l_total_col.Count(); i++)
            {
                if (l_total_col[i].col == total_col.col)
                    return true;
            }
            return false;
        }
    }
    public class Column
    {
        public string code {get;set;}
        public string name {get;set;}
        public string type {get;set;}
        public string type_data { get; set; }

        public List<Column> GetListColumnFromJson(string json_column)
        {
            json_column = json_column.Replace("\\", "\\\\");
            json_column = json_column.Replace("u'", "'");
            List<Column> l_col = new List<Column>();
            JavaScriptSerializer js = new JavaScriptSerializer();
            l_col = js.Deserialize<List<Column>>(json_column);
            return l_col;
        }

        public List<Column> GetNameColByCode(List<Column> l_col, string server, int port, string database_name)
        {
            DataTable dt = new DataTable();
            // Thực thi câu SQL để lấy dữ liệu
            Execute_SQL ObjExecute = new Execute_SQL();
            string sql_execute = "select code, name from tw_column_report";
            dt = ObjExecute.GetData(sql_execute, server, port, database_name);

            for(int i = 0 ; i < l_col.Count;i++)
            {
                l_col[i].name = FindName(dt, l_col[i].code);
            }
            return l_col;
        }

        public string FindName(DataTable dt,string  code)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i]["code"].ToString() == code)
                    return dt.Rows[i]["name"].ToString();
            }
            return "";
        }
    }
}
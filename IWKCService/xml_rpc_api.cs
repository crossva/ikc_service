using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CookComputing.XmlRpc;
using System.Dynamic;

namespace IWKCService
{
    public class xml_rpc_api
    {
        private int userid;
        private IOpenErp Login(string url_openerp, string database_name, string user_name, string password)
        {
            IOpenErpLogin rpcClientLogin = XmlRpcProxyGen.Create<IOpenErpLogin>();
            rpcClientLogin.Url = url_openerp + "/xmlrpc/common";
            this.userid = rpcClientLogin.login(database_name, user_name, password);
            IOpenErp rpcClient = XmlRpcProxyGen.Create<IOpenErp>();
            rpcClient.Url = url_openerp + "/xmlrpc/object";
            return rpcClient;
        }

        
        public string dang_ky_tham_gia_chuong_trinh(dynamic objRequest)
        {
            string result = "";
            string url_openerp = objRequest.url_openerp;
            string host_name_pos = objRequest.host_name_pos;
            string database_name = objRequest.database_name;
            int port_pos = objRequest.port_pos;
            string user_id = objRequest.user_id;
            string user_name = objRequest.user_name;
            string password = objRequest.password;
            string madonvi = objRequest.madonvi;
            string nam_trien_khai = objRequest.nam_trien_khai;
            string s_ma_ctck_co_dang_ky = objRequest.s_ma_ctck_co_dang_ky;
            string s_ma_ctck_ko_dang_ky = objRequest.s_ma_ctck_ko_dang_ky;
            IOpenErp rpcClient = this.Login(url_openerp, database_name, user_name, password);
            string param = s_ma_ctck_co_dang_ky + ";" + s_ma_ctck_ko_dang_ky + ";" + madonvi + ";" + nam_trien_khai;
            object[] resGetValue = rpcClient.post_conection_api(database_name, this.userid, password, "iwkc.api.connect", "post_conection_api", 1, param);
            dynamic Content = new ExpandoObject();
            if (resGetValue.Count() == 0)
            {
                result = "0";
            }
            else
            {
                foreach (object[] _line in resGetValue)
                {
                    if (_line.GetValue(0).ToString().CompareTo("0") == 0)
                    {
                        result = "0";
                        break;
                    }
                    if (_line.GetValue(0).ToString().CompareTo("1") == 0)
                    {
                        result = "1"; 
                        break;
                    }
                }
            }
            return result;
        }

        public string post_phan_phoi_ws_api(dynamic objRequest)
        {
            string result = "";
            string url_openerp = objRequest.url_openerp;
            string host_name_pos = objRequest.host_name_pos;
            string database_name = objRequest.database_name;
            int port_pos = objRequest.port_pos;
            string user_id = objRequest.user_id;
            string user_name = objRequest.user_name;
            string password = objRequest.password;
            string dot_detail_id = objRequest.dot_detail_id;
            string chuong_trinh_chu_ky_id = objRequest.chuong_trinh_chu_ky_id;
            IOpenErp rpcClient = this.Login(url_openerp, database_name, user_name, password);
            rpcClient.Timeout = 60000000;
            string param = dot_detail_id + ";" + chuong_trinh_chu_ky_id;
            object[] resGetValue = rpcClient.post_phan_phoi_api(database_name, this.userid, password, "iwkc.api.connect", "post_phan_phoi_api", 1, param);
            dynamic Content = new ExpandoObject();
            if (resGetValue.Count() == 0)
            {
                result = "0~FAIL~ERROR";
            }
            else
            {
                foreach (object[] _line in resGetValue)
                {
                    if (_line.GetValue(0).ToString().CompareTo("0") == 0)
                    {
                        result = string.Format("0~{0}~{1}", _line.GetValue(1).ToString(), _line.GetValue(2).ToString());
                        break;
                    }
                    if (_line.GetValue(0).ToString().CompareTo("1") == 0)
                    {
                        result = string.Format("1~{0}~{1}", _line.GetValue(1).ToString(), _line.GetValue(2).ToString());
                        break;
                    }
                }
            }
            return  string.Format("{0}~{1}", result, dot_detail_id);
        }

        public string dang_ky_tham_gia_one_chuong_trinh_chu_ky(dynamic objRequest)
        {
            string result = "";
            string url_openerp = objRequest.url_openerp;
            string host_name_pos = objRequest.host_name_pos;
            string database_name = objRequest.database_name;
            int port_pos = objRequest.port_pos;
            string user_id = objRequest.user_id;
            string user_name = objRequest.user_name;
            string password = objRequest.password;
            string madonvi = objRequest.madonvi;
            string machuongtrinhchuky = objRequest.machuongtrinhchuky;
            IOpenErp rpcClient = this.Login(url_openerp, database_name, user_name, password);
            string param = machuongtrinhchuky + ";" + madonvi;
            object[] resGetValue = rpcClient.post_conection_api(database_name, this.userid, password, "iwkc.api.connect", "dang_ky_tham_gia_one_chuong_trinh_chu_ky", 1, param);
            dynamic Content = new ExpandoObject();
            if (resGetValue.Count() == 0)
            {
                result = "0";
            }
            else
            {
                foreach (object[] _line in resGetValue)
                {
                    if (_line.GetValue(0).ToString().CompareTo("0") == 0)
                    {
                        result = "0";
                        break;
                    }
                    if (_line.GetValue(0).ToString().CompareTo("1") == 0)
                    {
                        result = "1"; 
                        break;
                    }
                }
            }
            return result;
        }
        public string dang_ky_delete_tham_gia_one_chuong_trinh_chu_ky(dynamic objRequest)
        {
            string result = "";
            string url_openerp = objRequest.url_openerp;
            string host_name_pos = objRequest.host_name_pos;
            string database_name = objRequest.database_name;
            int port_pos = objRequest.port_pos;
            string user_id = objRequest.user_id;
            string user_name = objRequest.user_name;
            string password = objRequest.password;
            string madonvi = objRequest.madonvi;
            string machuongtrinhchuky = objRequest.machuongtrinhchuky;
            IOpenErp rpcClient = this.Login(url_openerp, database_name, user_name, password);
            string param = machuongtrinhchuky + ";" + madonvi;
            object[] resGetValue = rpcClient.post_conection_api(database_name, this.userid, password, "iwkc.api.connect", "dang_ky_delete_tham_gia_one_chuong_trinh_chu_ky", 1, param);
            dynamic Content = new ExpandoObject();
            if (resGetValue.Count() == 0)
            {
                result = "0";
            }
            else
            {
                foreach (object[] _line in resGetValue)
                {
                    if (_line.GetValue(0).ToString().CompareTo("0") == 0)
                    {
                        result = "0";
                        break;
                    }
                    if (_line.GetValue(0).ToString().CompareTo("1") == 0)
                    {
                        result = "1";
                        break;
                    }
                }
            }
            return result;
        }

    }


    

    [XmlRpcUrl("http://localhost:8069/xmlrpc/common")]
    public interface IOpenErpLogin : IXmlRpcProxy
    {
        [XmlRpcMethod("login")]
        int login(string dbName, string dbUser, string dbPwd);
    }

    [XmlRpcUrl("http://localhost:8069/xmlrpc/object")]
    public interface IOpenErp : IXmlRpcProxy
    {
        [XmlRpcMethod("execute")]
        int create(string dbName, int userId, string pwd, string model, string method, XmlRpcStruct fieldValues);

        [XmlRpcMethod("execute")]
        Object[] search(string dbName, int userId, string pwd, string model, string method, Object[] filters);

        [XmlRpcMethod("execute")]
        bool write(string dbName, int userId, string pwd, string model, string method, int[] ids, XmlRpcStruct fieldValues);

        [XmlRpcMethod("execute")]
        bool unlink(string dbName, int userId, string dbPwd, string model, string method, object[] ids);

        [XmlRpcMethod("execute")]
        Object[] read(string dbName, int userId, string dbPwd, string model, string method, object[] ids, object[] fields);

        [XmlRpcMethod("execute")]
        Object[] get_information_contract(string dbName, int userId, string dbPwd, string model, string method, int fault, string param);

        [XmlRpcMethod("execute")]
        Object[] post_conection_api(string dbName, int userId, string dbPwd, string model, string method, int fault, string param);

        [XmlRpcMethod("execute")]
        Object[] post_phan_phoi_api(string dbName, int userId, string dbPwd, string model, string method, int fault, string param);
    }
}
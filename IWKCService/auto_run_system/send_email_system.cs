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
using System.Net.Mail;
using System.Web;

namespace IWKCService.auto_run_system
{
    public class send_email_system
    {

        public bool SendEmail(string mailTos, string mailCcs, string subject, string html, string user_send_email, string pass_send_email, string attached_file)
        {
            bool result = true;
            try
            {
                System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage();
                //string html = "<html><head><meta charset='utf-8'><style>html,body{padding:0;margin:0;background:#fff;height:100%;min-height:100%;}body{font-size:12px;font-family:Verdana,Geneva,sans-serif;padding-top:1px;margin-top:-1px;word-wrap: break-word;-webkit-nbsp-mode: space;-webkit-line-break: after-white-space;}h1{font-size:2em;margin:.67em 0}h2{font-size:1.5em}h3{font-size:1.16em}h4{font-size:1em}h5{font-size:.83em}h6{font-size:.7em}p{margin:0 0 1em;padding:0 .2em}.k-marker{display:none;}.k-paste-container,.Apple-style-span{position:absolute;left:-10000px;width:1px;height:1px;overflow:hidden}ul,ol{padding-left:2.5em}a{color:#00a}code{font-size:1.23em}.k-table{width:100%;border-spacing:0;margin: 0 0 1em;}.k-table td{min-width:1px;padding:.2em .3em;}.k-table,.k-table td{outline:0;border: 1px dotted #ccc;}.k-table p{margin:0;padding:0;}</style><script>(function(d,c){d[c]('header'),d[c]('article'),d[c]('nav'),d[c]('section'),d[c]('footer');})(document, 'createElement');</script></head><body autocorrect='off' contenteditable='true'><p>Kính gửi: Anh! </p><p>Recurring bị lỗi kìa!!!</p><p> Chân thành cám ơn.</p><p>Trân trọng. </p></body></html>";
                var listmails = mailTos.Split(';').ToList();
                if (listmails.Count() > 0)
                {
                    foreach (var item in listmails)
                    {
                        //if (IsValidEmail(item))
                        //{
                        mail.To.Add(item);
                        //}
                    }
                }
                var listmailsCC = mailCcs.Split(';').ToList();
                if (listmailsCC.Count() > 0)
                {
                    foreach (var item in listmailsCC)
                    {
                        if (item != "")
                        {
                            mail.CC.Add(item);
                        }
                        
                    }
                }
                mail.Subject = "[EMAIL_DT]" + subject;
                //mail.From = new MailAddress("vac2507@gmail.com");
                mail.From = new MailAddress(user_send_email + "@bidv.com.vn");
                mail.Body = HttpUtility.HtmlDecode(html);
                mail.IsBodyHtml = true;
                //add attach file
                var listAttach = attached_file.Replace(",", ";").Split(';').ToList();
                if (listAttach.Count() > 0)
                {
                    foreach (var item in listAttach)
                    {
                        if (item != "")
                        {
                            System.Net.Mail.Attachment attachment;
                            attachment = new System.Net.Mail.Attachment(item);
                            mail.Attachments.Add(attachment);
                        }

                    }
                }
                System.Net.Mail.SmtpClient smtp = new System.Net.Mail.SmtpClient();
                smtp.Port = 25;
                //smtp.Port = 587;
                smtp.Host = "mail.bidv.com.vn";
                //smtp.Host = "smtp.gmail.com";
                smtp.EnableSsl = false;
                smtp.UseDefaultCredentials = false;
                smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
                smtp.Credentials = new System.Net.NetworkCredential(user_send_email, pass_send_email);
                smtp.Send(mail);
                mail.Dispose();
                smtp.Dispose();
            }
            catch (Exception ex)
            {
                result = false;
            }
            return result;

        }
        public string create_header_change_warning_ftp(string content)
        {
            string html = "<html><head><meta charset='utf-8'>";
            html += " <style>";
            html += "html,";
            html += "body{padding:0;margin:0;background:#fff;height:100%;min-height:100%;}";
            html += "body{font-size:12px;font-family:Verdana,Geneva,sans-serif;padding-top:1px;margin-top:-1px;word-wrap: break-word;-webkit-nbsp-mode: space;-webkit-line-break: after-white-space;}";
            html += "h1{font-size:2em;margin:.67em 0}";
            html += "h2{font-size:1.5em}";
            html += "h3{font-size:1.16em}";
            html += "h4{font-size:1em}";
            html += "h5{font-size:.83em}";
            html += "h6{font-size:.7em}";
            html += "p{margin:0 0 1em;padding:0.2em}";
            html += ".k-marker{display:none;}";
            html += ".k-paste-container,.Apple-style-span{position:absolute;left:-10000px;width:1px;height:1px;overflow:hidden}";
            html += "ul,ol{padding-left:2.5em}";
            html += "a{color:#00a}";
            html += "code{font-size:1.23em}";
            html += ".k-table{width:100%;border-spacing:0;margin: 0 0 1em;}";
            html += ".k-table td{min-width:1px;padding:.2em .3em;}";
            html += ".k-table,.k-table td{outline:0;border: 1px dotted #ccc;}";
            html += ".k-table p{margin:0;padding:0;}";
            html += "#box-table-a {font-family: \"Trebuchet MS\", Arial, Helvetica, sans-serif;width: 100%;border-collapse: collapse;}";
            html += "#box-table-a td, #box-table-a th {font-size: 1em;border: 1px solid #b9c9fe;padding: 3px 7px 2px 7px; border-color: gray;}";
            html += "#box-table-a th {font-size: 1.1em;text-align: left;padding-top: 5px;padding-bottom: 4px;background-color: #b9c9fe;color: ##039;}";
            html += "#box-table-a tr.alt td {color: #000000;background-color: #EAF2D3;}";

            html += "</style><script>(function(d,c){d[c]('header'),d[c]('article'),d[c]('nav'),d[c]('section'),d[c]('footer');})(document, 'createElement');</script>";
            html += "</head>";
            html += "<body autocorrect='off' contenteditable='true'>";
            //html += "<p>Dear Chị</p>";
            //html += "<p>Gởi danh sách các adcode có sự thay đổi trong ngày!!!</p>";
            /// create body
            /// 
            //html += "<table id=\"box-table-a\"><tr><th>Kênh</th><th>ad_code</th><th>Chương trình</th><th>Nhân viên thay đổi</th></tr>";
            //html += "<tr>";
            //html += "<td>" + "aaaa" + "</td>";
            //html += "<td>" + "bbbb" + "</td>";
            //html += "<td>" + "cccc" + "</td>";
            //html += "<td>" + "dddd" + "</td>";
            //html += "</tr>";
            //html += "</table>";
            //html += "<p> </p>";
            //html += "<p> Chân thành cám ơn.</p>";
            //html += "<p>Trân trọng. </p>";
            //html += "</body>";
            //html += "</html>";
            //html += " ";
            /// create body
            /// 
            html += "<p> </p>";
            html += content;
            html += "<p> </p>";
            html += "</body>";
            html += "</html>";
            html += " ";

            return html;
        }

        public string create_table_html(DataTable data_value, string header_table, string fieldname_table, int stt)
        {
            /// create body
            ///
            string html = "";
            int col = 1;
            int row = 1;
            if (data_value != null)
            {
                if (data_value.Rows.Count >= 0)
                {
                    string[] lst_header = header_table.Replace(",", "~").Replace(" ", "").Split('~');
                    string[] lst_fieldname = fieldname_table.Replace(",", "~").Replace(" ", "").Split('~');
                    html += string.Format("<table id=\"box-table-a\"><tr>", stt);
                    for (int i = 0; i <= lst_header.Length - 1; i++)
                    {
                        html += "<th>" + lst_header[i] + "</th>";
                    }
                    html += "</tr>";
                    for (int i = 0; i <= data_value.Rows.Count - 1; i++)
                    {
                        col = 1;
                        row += 1;
                        html += "<tr>";
                        try
                        {
                            for (int j = 0; j <= lst_fieldname.Length - 1; j++)
                            {
                                html += "<td>" + data_value.Rows[i][lst_fieldname[j]] + "</td>";
                            }
                        }
                        finally
                        {
                        }
                        html += "</tr>";
                    }
                    html += "</table>";
                }
            }
            //html = " <html><body>check email</body></html>";
            //SendEmail(mailTos, "cauva@twin.vn;diemntm@twin.vn;tiennd@twin.vn;haunh@twin.vn;haunt@twin.vn", "Danh sách các ad_code có sự thay đổi trong ngày", html);
            return html;
        }
    }
}
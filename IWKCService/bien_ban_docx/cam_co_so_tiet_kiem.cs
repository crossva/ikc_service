using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Novacode;
using System.Diagnostics;
using System.IO;
//using Microsoft.Office.Interop.Word;
//using Microsoft.Office.Core;
using System.Reflection;
using Word = Microsoft.Office.Interop.Word;
using System.Data;
using System.Drawing;

namespace IWKCService.bien_ban_docx
{
    public class cam_co_so_tiet_kiem
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        //private void FindAndReplace(Microsoft.Office.Interop.Word.Application wordApp, object findText, object replaceWithText)
        //{
        //    object matchCase = true;
        //    object matchWholeWord = true;
        //    object matchWildCards = false;
        //    object matchSoundLike = false;
        //    object nmatchAllForms = false;
        //    object forward = true;
        //    object format = false;
        //    object matchKashida = false;
        //    object matchDiactitics = false;
        //    object matchAlefHamza = false;
        //    object matchControl = false;
        //    object read_only = false;
        //    object visible = true;
        //    object replace = 2;
        //    object wrap = 1;
        //    if (replaceWithText.ToString() != "")
        //    {
        //        wordApp.Selection.Find.Execute(ref findText,
        //                    ref matchCase, ref matchWholeWord,
        //                    ref matchWildCards, ref matchSoundLike,
        //                    ref nmatchAllForms, ref forward,
        //                    ref wrap, ref format, ref replaceWithText,
        //                    ref replace, ref matchKashida,
        //                    ref matchDiactitics, ref matchAlefHamza,
        //                    ref matchControl);
        //    }
        //    else
        //    {
        //        replaceWithText = " ";
        //        wordApp.Selection.Find.Execute(ref findText,
        //                    ref matchCase, ref matchWholeWord,
        //                    ref matchWildCards, ref matchSoundLike,
        //                    ref nmatchAllForms, ref forward,
        //                    ref wrap, ref format, ref replaceWithText,
        //                    ref replace, ref matchKashida,
        //                    ref matchDiactitics, ref matchAlefHamza,
        //                    ref matchControl);
        //    }
        //}

        private void FindAndReplace(DocX wordApp, object findText, object replaceWithText)
        {

            wordApp.ReplaceText("<" + findText.ToString() + ">", replaceWithText.ToString());
            wordApp.ReplaceText("<" + findText.ToString().ToUpper() + ">", replaceWithText.ToString().ToUpper());
            //wordApp.ReplaceText(findText.ToString(), replaceWithText.ToString());
            //System.Environment.NewLine
            //wordApp.ReplaceText(findText.ToString().ToUpper(), replaceWithText.ToString().ToUpper());

            //object matchCase = true;
            //object matchWholeWord = true;
            //object matchWildCards = false;
            //object matchSoundLike = false;
            //object nmatchAllForms = false;
            //object forward = true;
            //object format = false;
            //object matchKashida = false;
            //object matchDiactitics = false;
            //object matchAlefHamza = false;
            //object matchControl = false;
            //object read_only = false;
            //object visible = true;
            //object replace = 2;
            //object wrap = 1;
            //if (replaceWithText.ToString() != "")
            //{
            //    wordApp.Selection.Find.Execute(ref findText,
            //                ref matchCase, ref matchWholeWord,
            //                ref matchWildCards, ref matchSoundLike,
            //                ref nmatchAllForms, ref forward,
            //                ref wrap, ref format, ref replaceWithText,
            //                ref replace, ref matchKashida,
            //                ref matchDiactitics, ref matchAlefHamza,
            //                ref matchControl);
            //}
            //else
            //{
            //    replaceWithText = " ";
            //    wordApp.Selection.Find.Execute(ref findText,
            //                ref matchCase, ref matchWholeWord,
            //                ref matchWildCards, ref matchSoundLike,
            //                ref nmatchAllForms, ref forward,
            //                ref wrap, ref format, ref replaceWithText,
            //                ref replace, ref matchKashida,
            //                ref matchDiactitics, ref matchAlefHamza,
            //                ref matchControl);
            //}
        }

        private void FindAndReplaceNew(DocX wordApp, object findText, object replaceWithText)
        {
            wordApp.ReplaceText("<" + findText.ToString() + ">", replaceWithText.ToString());
            wordApp.ReplaceText("<" + findText.ToString().ToUpper() + ">", replaceWithText.ToString().ToUpper());
        }

        //private void FindAndReplace(Application doc, object findText, object replaceWithText)
        //{
        //    //options
        //    object matchCase = false;
        //    object matchWholeWord = true;
        //    object matchWildCards = false;
        //    object matchSoundsLike = false;
        //    object matchAllWordForms = false;
        //    object forward = true;
        //    object format = false;
        //    object matchKashida = false;
        //    object matchDiacritics = false;
        //    object matchAlefHamza = false;
        //    object matchControl = false;
        //    object read_only = false;
        //    object visible = true;
        //    object replace = 2;
        //    object wrap = 1;
        //    //clear previous formatting
        //    //doc.Selection.Find.ClearFormatting();
        //    //execute find and replace
        //    doc.Selection.Find.Execute(ref findText, ref matchCase, ref matchWholeWord,
        //        ref matchWildCards, ref matchSoundsLike, ref matchAllWordForms, ref forward, ref wrap, ref format, ref replaceWithText, ref replace,
        //        ref matchKashida, ref matchDiacritics, ref matchAlefHamza, ref matchControl);
        //}
        private void CreateWordDocumentTemplateCCSTK(object filename, object savaAs, System.Data.DataTable dt_ccstk, System.Data.DataTable dt_detail_tscc)
        {
            object missing = Missing.Value;
            string tempPath = null;
            log.Info("buoc 2.7");
            DocX wordApp;
            log.Info("buoc 2.8");

            Word.Document aDoc = null;
            if (File.Exists((string)filename))
            {
                DateTime today = DateTime.Now;

                object readOnly = false; //default
                object isVisible = false;

                //wordApp.Visible = false;
                //log.Info("buoc 2.10" + filename + " wordApp: " + wordApp.ToString());
                wordApp = DocX.Load(filename.ToString());
                //aDoc = wordApp.Documents.Open(ref filename, ref missing, ref readOnly,
                //                            ref missing, ref missing, ref missing,
                //                            ref missing, ref missing, ref missing,
                //                            ref missing, ref missing, ref missing,
                //                            ref missing, ref missing, ref missing, ref missing);

                //aDoc.Activate();
                log.Info("buoc 3");

                if (dt_ccstk.Rows.Count > 0)
                {
                    DataRow row = dt_ccstk.Rows[0];
                    this.FindAndReplace(wordApp, "hoten", row["hoten"]);
                    this.FindAndReplace(wordApp, "identify_number", row["identify_number"]);
                    this.FindAndReplace(wordApp, "ngay_cap", Convert.ToDateTime(row["ngay_cap"]).ToString("dd/MM/yyyy"));
                    if (row["ngay_sinh"] is DBNull)
                    {
                        this.FindAndReplace(wordApp, "ngay_sinh", "");
                    }
                    else
                    {
                        this.FindAndReplace(wordApp, "ngay_sinh", Convert.ToDateTime(row["ngay_sinh"]).ToString("dd/MM/yyyy"));
                    }
                    this.FindAndReplace(wordApp, "noi_cap", row["noi_cap"]);
                    this.FindAndReplace(wordApp, "dia_chi_cu_tru", row["dia_chi_cu_tru"]);
                    this.FindAndReplace(wordApp, "dien_thoai", row["dien_thoai"]);
                    this.FindAndReplace(wordApp, "account_tt_vnd", row["account_tt_vnd"]);
                    this.FindAndReplace(wordApp, "ngan_hang", row["ngan_hang"]);
                    this.FindAndReplace(wordApp, "so_tien_vay", common_function.format_num_to_string(row["so_tien_vay"].ToString(), ".", false));
                    if (row["hinh_thuc_vay"].ToString() == "vtm")
                    {
                        this.FindAndReplace(wordApp, "so_tien_vay_mon", common_function.format_num_to_string(row["so_tien_vay"].ToString(), ".", false));
                        this.FindAndReplace(wordApp, "so_tien_thau_chi", "");
                    }
                    else
                    {
                        this.FindAndReplace(wordApp, "so_tien_vay_mon", "");
                        this.FindAndReplace(wordApp, "so_tien_thau_chi", common_function.format_num_to_string(row["so_tien_vay"].ToString(), ".", false));
                    }
                    this.FindAndReplace(wordApp, "ten_vay_chu", row["ten_vay_chu"]);
                    this.FindAndReplace(wordApp, "ngan_hang", row["ngan_hang"]);
                    this.FindAndReplace(wordApp, "thoi_han_vay", row["thoi_han_vay"]);
                    this.FindAndReplace(wordApp, "tu_ngay", Convert.ToDateTime(row["tu_ngay"]).ToString("dd/MM/yyyy"));
                    this.FindAndReplace(wordApp, "den_ngay", Convert.ToDateTime(row["den_ngay"]).ToString("dd/MM/yyyy"));
                    this.FindAndReplace(wordApp, "tai_lieu_lien_quan", row["tai_lieu_lien_quan"]);
                    /// Điền sổ tiết kiềm cầm cố làm cho 1 sổ
                    if (dt_detail_tscc.Rows.Count > 0)
                    {
                        DataRow row_detail = dt_detail_tscc.Rows[0];
                        this.FindAndReplace(wordApp, "loai", row_detail["loai"]);
                        this.FindAndReplace(wordApp, "so_tk", row_detail["so_tk"]);
                        this.FindAndReplace(wordApp, "so_seri", row_detail["so_seri"]);
                        this.FindAndReplace(wordApp, "menh_gia", common_function.format_num_to_string(row_detail["menh_gia"].ToString(), ".", false));
                        this.FindAndReplace(wordApp, "ky_han", row_detail["ky_han"]);
                        this.FindAndReplace(wordApp, "ngay_den_han", Convert.ToDateTime(row_detail["ngay_den_han"]).ToString("dd/MM/yyyy"));
                        this.FindAndReplace(wordApp, "don_vi_phat_hanh", row_detail["don_vi_phat_hanh"]);
                        this.FindAndReplace(wordApp, "tien_te", row_detail["tien_te"]);
                    }
                    this.FindAndReplace(wordApp, "ls_cho_vay", common_function.format_num_to_string(row["ls_cho_vay"].ToString(), ".", true));
                    this.FindAndReplace(wordApp, "hoten_sh", row["hoten_sh"]);
                    this.FindAndReplace(wordApp, "identify_number_sh", row["identify_number_sh"]);
                    if (row["ngay_cap_sh"] != DBNull.Value)
                    {
                        this.FindAndReplace(wordApp, "ngay_cap_sh", Convert.ToDateTime(row["ngay_cap_sh"]).ToString("dd/MM/yyyy"));
                    }
                    else
                    {
                        this.FindAndReplace(wordApp, "ngay_cap_sh", "");
                    }
                    this.FindAndReplace(wordApp, "noi_cap_sh", row["noi_cap_sh"]);
                    this.FindAndReplace(wordApp, "dia_chi_cu_tru_sh", row["dia_chi_cu_tru_sh"]);
                    this.FindAndReplace(wordApp, "dien_thoai_sh", row["dien_thoai_sh"]);
                    this.FindAndReplace(wordApp, "phong", row["phong"]);
                    this.FindAndReplace(wordApp, "cifno", row["cifno"]);
                    this.FindAndReplace(wordApp, "cifno_sh", row["cifno_sh"]);
                    this.FindAndReplace(wordApp, "hoten_cbqhkh", row["hoten_cbqhkh"]);
                    this.FindAndReplace(wordApp, "so_tien_lai", common_function.format_num_to_string(row["so_tien_lai"].ToString(), ".", false));
                    this.FindAndReplace(wordApp, "datadate", Convert.ToDateTime(row["datadate"]).ToString("dd/MM/yyyy"));

                    string val = Convert.ToDateTime(row["datadate"]).ToString("dd/MM/yyyy");
                    string[] arr_val = val.Split('/');
                    this.FindAndReplace(wordApp, "ngay_ngayht", arr_val[0]);
                    this.FindAndReplace(wordApp, "thang_ngayht", arr_val[1]);
                    string nam = arr_val[2].Split(' ')[0];
                    this.FindAndReplace(wordApp, "nam_ngayht", nam);
                    log.Info("buoc 4");

                }
                //Find and replace:
                //this.FindAndReplace(wordApp, "KETQUA", " THUONG TAT 2 <w:br/> CHAN THUONG 1");

                //Object oMissed = aDoc.Paragraphs[1].Range; //the position you want to insert
                //Object oLinkToFile = false;  //default
                //Object oSaveWithDocument = true;//default
                //aDoc.InlineShapes.AddPicture(tempPath, ref  oLinkToFile, ref  oSaveWithDocument, ref oMissed);
                /// điền thông tin vào table:

                #region Print Document :
                /*object copies = "1";
                object pages = "1";
                object range = Word.WdPrintOutRange.wdPrintCurrentPage;
                object items = Word.WdPrintOutItem.wdPrintDocumentContent;
                object pageType = Word.WdPrintOutPages.wdPrintAllPages;
                object oTrue = true;
                object oFalse = false;

                Word.Document document = aDoc;
                object nullobj = Missing.Value;
                int dialogResult = wordApp.Dialogs[Microsoft.Office.Interop.Word.WdWordDialog.wdDialogFilePrint].Show(ref nullobj);
                wordApp.Visible = false;
                if (dialogResult == 1)
                {
                    document.PrintOut(
                    ref oTrue, ref oFalse, ref range, ref missing, ref missing, ref missing,
                    ref items, ref copies, ref pages, ref pageType, ref oFalse, ref oTrue,
                    ref missing, ref oFalse, ref missing, ref missing, ref missing, ref missing);
                }
                */
                #endregion
                wordApp.SaveAs(savaAs.ToString());
                wordApp.Dispose();

            }
            //Save as: filename
            //log.Info("buoc 4.10: adoc: " + aDoc.ToString() + "save: " + savaAs.ToString());
            //aDoc.SaveAs2(ref savaAs, ref missing, ref missing, ref missing,
            //        ref missing, ref missing, ref missing,
            //        ref missing, ref missing, ref missing,
            //        ref missing, ref missing, ref missing,
            //        ref missing, ref missing, ref missing);

            object fileFormat = 1;
            //aDoc.SaveAs(ref savaAs, ref missing, ref missing,
            //    ref missing, ref missing, ref missing, ref missing,
            //    ref missing, ref missing, ref missing, ref missing,
            //    ref missing, ref missing, ref missing, ref missing,
            //    ref missing);

            log.Info("buoc 5");
            //Close Document:
            //aDoc.Close(ref missing, ref missing, ref missing);
            //wordApp.Quit(ref missing, ref missing, ref missing);
            //File.Delete(tempPath);
            log.Info("buoc 6");

        }

        public void CreateWordDocumentTemplateAll(object filename, object savaAs, DataRow row, System.Data.DataTable dt_field)
        {
            object missing = Missing.Value;
            string tempPath = null;
            log.Info("buoc 2.7");
            DocX wordApp;
            log.Info("buoc 2.8");

            //Word.Document aDoc = null;

            if (File.Exists((string)filename))
            {
                DateTime today = DateTime.Now;

                object readOnly = false; //default
                object isVisible = false;

                //wordApp.Visible = false;
                log.Info("buoc 2.10" + filename);
                wordApp = DocX.Load(filename.ToString());
                //aDoc = wordApp.Documents.Open(ref filename, ref missing, ref readOnly,
                //                            ref missing, ref missing, ref missing,
                //                            ref missing, ref missing, ref missing,
                //                            ref missing, ref missing, ref missing,
                //                            ref missing, ref missing, ref missing, ref missing);

                //aDoc.Activate();
                log.Info("buoc 3");

                //if (dt_ccstk.Rows.Count > 0)
                //{
                //    DataRow row = dt_ccstk.Rows[0];
                for (int row_field_index = 0; row_field_index < dt_field.Rows.Count; row_field_index++)
                {
                    DataRow row_field = dt_field.Rows[row_field_index];
                    string field_replace = row_field["replace"].ToString();
                    string field_value = row[row_field["value"].ToString()].ToString();
                    string field_type = row_field["type"].ToString().ToLower();
                    string convert_dd_so = row_field["convert_dd_so"].ToString().ToLower();
                    if (field_type == "date_t")
                    {
                        this.FindAndReplace(wordApp, field_replace, Convert.ToDateTime(field_value).ToString("dd/MM/yyyy"));
                    }
                    else if (field_type == "number")
                    {
                        this.FindAndReplace(wordApp, field_replace, common_function.format_num_to_string(Convert.ToDouble(field_value).ToString(), ".", false));
                    }
                    else
                    {
                        if (convert_dd_so == "" || convert_dd_so == "false")
                            this.FindAndReplace(wordApp, field_replace, field_value.Trim());
                        else
                        {
                            if (field_value == ".00") field_value = "0";
                            field_value = field_value.Replace('.', ';');
                            field_value = field_value.Replace(',', '.');
                            field_value = field_value.Replace(';', ',');
                            this.FindAndReplace(wordApp, field_replace, field_value.Trim());
                        }
                    }
                }
                log.Info("buoc 4");

                //}
                //Find and replace:
                //this.FindAndReplace(wordApp, "KETQUA", " THUONG TAT 2 <w:br/> CHAN THUONG 1");

                //Object oMissed = aDoc.Paragraphs[1].Range; //the position you want to insert
                //Object oLinkToFile = false;  //default
                //Object oSaveWithDocument = true;//default
                //aDoc.InlineShapes.AddPicture(tempPath, ref  oLinkToFile, ref  oSaveWithDocument, ref oMissed);
                /// điền thông tin vào table:

                #region Print Document :
                /*object copies = "1";
                object pages = "1";
                object range = Word.WdPrintOutRange.wdPrintCurrentPage;
                object items = Word.WdPrintOutItem.wdPrintDocumentContent;
                object pageType = Word.WdPrintOutPages.wdPrintAllPages;
                object oTrue = true;
                object oFalse = false;

                Word.Document document = aDoc;
                object nullobj = Missing.Value;
                int dialogResult = wordApp.Dialogs[Microsoft.Office.Interop.Word.WdWordDialog.wdDialogFilePrint].Show(ref nullobj);
                wordApp.Visible = false;
                if (dialogResult == 1)
                {
                    document.PrintOut(
                    ref oTrue, ref oFalse, ref range, ref missing, ref missing, ref missing,
                    ref items, ref copies, ref pages, ref pageType, ref oFalse, ref oTrue,
                    ref missing, ref oFalse, ref missing, ref missing, ref missing, ref missing);
                }
                */
                #endregion
                /// Đoạn code thay thế hình ảnh
                /*for (int f = 0; f < wordApp.Images.Count; f++) //Loop through the images of the document
                {
                    Novacode.Image imo = wordApp.Images[f]; //Get image of the docuemnt
                    if (imo.Id == "rId8") //Check the id
                    {
                        using (System.Drawing.Image newImg = System.Drawing.Image.FromFile(@"D:\Temp\abc123.JPG")) //Load the new image for replacement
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
                            bMa.Save(imo.GetStream(FileMode.Create, FileAccess.Write), System.Drawing.Imaging.ImageFormat.Jpeg);
                        }
               
                    }
                }*/
                log.Info("buoc 4.01" + savaAs.ToString());
                if (savaAs == filename)
                {
                    wordApp.Save();
                }
                else
                {
                    wordApp.SaveAs(savaAs.ToString());
                }
                wordApp.Dispose();

            }
            //Save as: filename
            //log.Info("buoc 4.10: adoc: " + aDoc.ToString() + "save: " + savaAs.ToString());
            //aDoc.SaveAs2(ref savaAs, ref missing, ref missing, ref missing,
            //        ref missing, ref missing, ref missing,
            //        ref missing, ref missing, ref missing,
            //        ref missing, ref missing, ref missing,
            //        ref missing, ref missing, ref missing);

            object fileFormat = 1;

            //aDoc.SaveAs(ref savaAs, ref missing, ref missing,
            //    ref missing, ref missing, ref missing, ref missing,
            //    ref missing, ref missing, ref missing, ref missing,
            //    ref missing, ref missing, ref missing, ref missing,
            //    ref missing);

            log.Info("buoc 5");

            //Close Document:
            //aDoc.Close(ref missing, ref missing, ref missing);
            //wordApp.Quit(ref missing, ref missing, ref missing);
            //File.Delete(tempPath);
            log.Info("buoc 6");

        }

        public void CreateWordDocumentTemplateAllReplaceImage(object filename,
            string server, int port, string database_name, string id_bpt, string dot_detail_id,
            string thong_so_id, string export_doc_config_header_id, string export_doc_config_all_report_id)
        {
            DocX dDocument;
            if (File.Exists((string)filename))
            {
                dDocument = DocX.Load(filename.ToString());
                /// Đoạn code thay thế hình ảnh
                string sql = "";
                sql = string.Format("select a.name, a.dot_detail_id, a.thong_so_id, a.full_file ");
                sql += " from iwkc_bang_phan_tich_file_char a ";
                sql += string.Format(" where a.bang_phan_tich_id = {0}", id_bpt) ;
                sql += string.Format(" and (a.export_doc_config_all_report_id = {0} or a.export_doc_config_all_report_id is null)", export_doc_config_all_report_id);
                sql += string.Format(" and a.export_doc_config_header_id = {0}", export_doc_config_header_id);
                if (dot_detail_id != "" && dot_detail_id != "0")
                {
                    sql += string.Format(" and (a.dot_detail_id = {0} or a.dot_detail_id is null )", dot_detail_id);
                }
                if (thong_so_id != "0" && thong_so_id != "")
                {
                    sql += string.Format(" and a.thong_so_id = {0} ", thong_so_id);
                }
                DataTable data = common_sql.GetData(sql, server, port, database_name);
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
                dDocument.Save();
            }
        }

        public string get_value_from_field(System.Data.DataRow row, System.Data.DataTable dt_field, string field_replace)
        {
            string value = "";
            for (int row_field_index = 0; row_field_index < dt_field.Rows.Count; row_field_index++)
            {
                DataRow row_field = dt_field.Rows[row_field_index];
                if (field_replace == row_field["replace"].ToString())
                {
                    value = row[row_field["value"].ToString()].ToString().Trim();
                    break;
                }
            }
            return value;
        }
        public string get_ket_qua_string(System.Data.DataTable dt_ket_qua)
        {
            string result = "";
            for (int i = 0; i <= dt_ket_qua.Rows.Count - 1; i++)
            {
                result += "\r - " + dt_ket_qua.Rows[i]["eval"].ToString().Replace("\n", "\r");
            }
            if (result.Length > 0)
            {
                result = " " + result.Substring(2);
            }
            return result;
        }

        public string get_danh_xung_string(string value)
        {
            string result = "Ông/Bà";
            if (value == "o")
            {
                result = "Ông";
            }
            else if (value == "b")
            {
                result = "Bà";
            }
            else if (value == "bs")
            {
                result = "BS.";
            }
            else if (value == "ts")
            {
                result = "ThS.";
            }
            else if (value == "tis")
            {
                result = "TS.";
            }
            else if (value == "cn")
            {
                result = "CN.";
            }
            else if (value == "gs")
            {
                result = "Ông";
            }
            else if (value == "b")
            {
                result = "GS.";
            }
            else if (value == "pgs")
            {
                result = "PGS.";
            }
            else if (value == "ktv")
            {
                result = "KTV";
            }
            else if (value == "tsbs")
            {
                result = "TSBS.";
            }
            else if (value == "thsbs")
            {
                result = "Ths.BS.";
            }
            else if (value == "bscki")
            {
                result = "BS.CKI.";
            }
            else if (value == "bsckii")
            {
                result = "BS.CKII.";
            }
            return result;
        }

        public string CreateBienBanCCSTK(System.Data.DataTable dt, System.Data.DataTable dt_detail_tscc, string mau_bien_ban)
        {
            // Modify to suit your machine:
            log.Info("buoc 1");
            DirectoryInfo inputDir = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TemplateFile"));
            DirectoryInfo inputDirTemp = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TemplateTemp"));
            DirectoryInfo outputDir = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ExportFile"));
            string fileName_tempalte = string.Format(@"\{0}", mau_bien_ban);
            string[] array_mau_bien_ban = mau_bien_ban.Split('.');
            string fileName_template_temp = string.Format(@"{0}_{1}", string.Format("{0:yyyy-MM-dd_hh-mm-ss-tt}", DateTime.Now), mau_bien_ban); ;
            string fileName_output = string.Format(@"{0}_{1}_{2}", string.Format("{0:yyyy-MM-dd_hh-mm-ss-tt}", DateTime.Now), "ccstk", array_mau_bien_ban[0]); ;
            string full_file_template = inputDir + fileName_tempalte;
            string full_file_template_temp = inputDirTemp + "\\" + fileName_template_temp;
            string full_file_output = outputDir + "\\" + fileName_output;
            System.IO.File.Copy(full_file_template, full_file_template_temp, true);
            log.Info("buoc 2 out file " + full_file_output);
            CreateWordDocumentTemplateCCSTK(full_file_template_temp, full_file_output + ".docx", dt, dt_detail_tscc);

            // Create a document in memory:
            //var doc = DocX.Create(full_file);

            //// Insert a paragrpah:
            //doc.InsertParagraph("This is my first paragraph");

            //// Save to the output directory:
            //doc.Save();
            return full_file_output + ".docx";
            // Open in Word:
            //Process.Start("WINWORD.EXE", fileName);
        }

        public string CreateFileNameReport(string prefix)
        {
            // Modify to suit your machine:
            //DirectoryInfo inputDir = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TemplateFile"));
            //DirectoryInfo inputDirTemp = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TemplateTemp"));
            DirectoryInfo outputDir = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ExportFile"));
            string fileName_output = string.Format(@"{0}_{1}_{2}", string.Format("{0:yyyy-MM-_dd-HH_mm_ss_fff}", DateTime.Now), "report", prefix); ;
            string full_file_output = outputDir + "\\" + fileName_output + ".pdf";
            return full_file_output;
        }

        public string CreateBienBanTempalte(System.Data.DataRow row, string mau_bien_ban, System.Data.DataTable dt_field, string file_generate)
        {
            // Modify to suit your machine:
            log.Info("buoc 1");
            DirectoryInfo inputDir = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TemplateFile"));
            DirectoryInfo inputDirTemp = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TemplateTemp"));
            DirectoryInfo outputDir = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ExportFile"));
            string fileName_tempalte = string.Format(@"\{0}", mau_bien_ban);
            string[] array_mau_bien_ban = mau_bien_ban.Split('.');
            string fileName_template_temp = string.Format(@"{0}_{1}", string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now), mau_bien_ban);
            string fileName_output = "";
            if (file_generate == "")
            {
                fileName_output = string.Format(@"{0}_{1}_{2}", string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now), "ccstk", array_mau_bien_ban[0]);
            }
            else
            {
                fileName_output = string.Format(@"{0}_{1}", file_generate, string.Format("{0:yyyyMMdd_HHmmss}", DateTime.Now));
            }

            string full_file_template = inputDir + fileName_tempalte;
            string full_file_template_temp = inputDirTemp + "\\" + fileName_template_temp;
            string full_file_output = outputDir + "\\" + fileName_output;
            System.IO.File.Copy(full_file_template, full_file_template_temp, true);
            log.Info("buoc 2 out file " + full_file_output);
            CreateWordDocumentTemplateAll(full_file_template_temp, full_file_output + ".docx", row, dt_field);

            // Create a document in memory:
            //var doc = DocX.Create(full_file);

            //// Insert a paragrpah:
            //doc.InsertParagraph("This is my first paragraph");

            //// Save to the output directory:
            //doc.Save();
            return full_file_output + ".docx";
            // Open in Word:
            //Process.Start("WINWORD.EXE", fileName);
        }


        public string replace_table_tai_san_cam_co(System.Data.DataTable dt, System.Data.DataTable dt_detail_tscc, string mau_bien_ban, string only_file_name,
            int stt_table)
        {
            // Modify to suit your machine:
            log.Info("buoc 1000");
            DocX template = DocX.Load(mau_bien_ban);
            Novacode.Table t = template.Tables[stt_table];
            int total_row_table = 0;
            if (dt_detail_tscc.Rows.Count == 1)
            {
                total_row_table = dt_detail_tscc.Rows.Count + 1;
            }
            else
            {
                total_row_table = dt_detail_tscc.Rows.Count + 2;
            }
            Novacode.Table tai_san_table = t.InsertTableAfterSelf(total_row_table, 9);
            tai_san_table.Design = TableDesign.TableGrid;
            #region Table title
            Formatting table_title = new Formatting();
            table_title.Bold = true;
            table_title.FontFamily = new System.Drawing.FontFamily("Times New Roman");
            table_title.Size = 10;
            int stt = 0;
            int[] array_with = new int[9];
            array_with[0] = 25;
            array_with[1] = 50;
            array_with[2] = 94;
            array_with[3] = 96;
            array_with[4] = 53;
            array_with[5] = 85;
            array_with[6] = 60;
            array_with[7] = 108;
            array_with[8] = 102;
            string tien_te = dt_detail_tscc.Rows[0]["tien_te"].ToString();
            tai_san_table.Rows[0].Cells[stt].InsertParagraph("STT", false, table_title);
            tai_san_table.Rows[0].Cells[stt].Width = array_with[stt];
            tai_san_table.Rows[0].Cells[stt].VerticalAlignment = VerticalAlignment.Center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.First().Alignment = Alignment.center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.Last().Alignment = Alignment.center;
            stt += 1;
            tai_san_table.Rows[0].Cells[stt].InsertParagraph("Loại", false, table_title);
            tai_san_table.Rows[0].Cells[stt].Width = array_with[stt];
            tai_san_table.Rows[0].Cells[stt].VerticalAlignment = VerticalAlignment.Center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.First().Alignment = Alignment.center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.Last().Alignment = Alignment.center;
            stt += 1;
            tai_san_table.Rows[0].Cells[stt].InsertParagraph("Số seri", false, table_title);
            tai_san_table.Rows[0].Cells[stt].Width = array_with[stt];
            tai_san_table.Rows[0].Cells[stt].VerticalAlignment = VerticalAlignment.Center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.First().Alignment = Alignment.center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.Last().Alignment = Alignment.center;
            stt += 1;
            tai_san_table.Rows[0].Cells[stt].InsertParagraph("Mệnh giá " + tien_te, false, table_title);
            tai_san_table.Rows[0].Cells[stt].Width = array_with[stt];
            tai_san_table.Rows[0].Cells[stt].VerticalAlignment = VerticalAlignment.Center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.First().Alignment = Alignment.center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.Last().Alignment = Alignment.center;
            stt += 1;
            tai_san_table.Rows[0].Cells[stt].InsertParagraph("Kỳ hạn", false, table_title);
            tai_san_table.Rows[0].Cells[stt].Width = array_with[stt];
            tai_san_table.Rows[0].Cells[stt].VerticalAlignment = VerticalAlignment.Center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.First().Alignment = Alignment.center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.Last().Alignment = Alignment.center;
            stt += 1;
            tai_san_table.Rows[0].Cells[stt].InsertParagraph("Ngày đến hạn", false, table_title);
            tai_san_table.Rows[0].Cells[stt].Width = array_with[stt];
            tai_san_table.Rows[0].Cells[stt].VerticalAlignment = VerticalAlignment.Center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.First().Alignment = Alignment.center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.Last().Alignment = Alignment.center;
            stt += 1;
            tai_san_table.Rows[0].Cells[stt].InsertParagraph("Lãi suất", false, table_title);
            tai_san_table.Rows[0].Cells[stt].Width = array_with[stt];
            tai_san_table.Rows[0].Cells[stt].VerticalAlignment = VerticalAlignment.Center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.First().Alignment = Alignment.center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.Last().Alignment = Alignment.center;
            stt += 1;
            tai_san_table.Rows[0].Cells[stt].InsertParagraph("Tiền đến hạn " + tien_te, false, table_title);
            tai_san_table.Rows[0].Cells[stt].Width = array_with[stt];
            tai_san_table.Rows[0].Cells[stt].VerticalAlignment = VerticalAlignment.Center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.First().Alignment = Alignment.center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.Last().Alignment = Alignment.center;
            stt += 1;
            tai_san_table.Rows[0].Cells[stt].InsertParagraph("Đơn vị phát hành", false, table_title);
            tai_san_table.Rows[0].Cells[stt].Width = array_with[stt];
            tai_san_table.Rows[0].Cells[stt].VerticalAlignment = VerticalAlignment.Center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.First().Alignment = Alignment.center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.Last().Alignment = Alignment.center;
            #endregion

            // Loop through the rows in the Table and insert data from the data source.
            Formatting content_title = new Formatting();
            content_title.FontFamily = new System.Drawing.FontFamily("Times New Roman");
            content_title.Size = 10;
            double total_value = 0;
            for (int row = 1; row < dt_detail_tscc.Rows.Count + 1; row++)
            {
                int index_col = 0;
                Paragraph cell_stt = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                cell_stt.InsertText(row.ToString(), false, content_title);
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];
                index_col += 1;
                Paragraph cell_loai = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                cell_loai.InsertText(dt_detail_tscc.Rows[row - 1]["loai"].ToString(), false, content_title);
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];

                index_col += 1;
                Paragraph cell_so_tk = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                cell_so_tk.InsertText(dt_detail_tscc.Rows[row - 1]["so_seri"].ToString(), false, content_title);
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];

                index_col += 1;
                Paragraph cell_menh_gia = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                cell_menh_gia.InsertText(common_function.format_num_to_string(dt_detail_tscc.Rows[row - 1]["menh_gia"].ToString(), ".", false));
                cell_menh_gia.Alignment = Alignment.right;
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];

                index_col += 1;
                Paragraph cell_ky_han = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                cell_ky_han.InsertText(dt_detail_tscc.Rows[row - 1]["ky_han"].ToString(), false, content_title);
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];

                index_col += 1;
                Paragraph cell_ngay_den_han = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                cell_ngay_den_han.InsertText(Convert.ToDateTime(dt_detail_tscc.Rows[row - 1]["ngay_den_han"]).ToString("dd/MM/yyyy"), false, content_title);
                cell_ngay_den_han.Alignment = Alignment.right;
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];

                index_col += 1;
                Paragraph lai_suat = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                lai_suat.InsertText(common_function.format_num_to_string(dt_detail_tscc.Rows[row - 1]["lai_suat"].ToString(), ".", true) + "%", false, content_title);
                lai_suat.Alignment = Alignment.right;
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];

                index_col += 1;
                Paragraph so_tien_den_han = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                total_value += Convert.ToDouble(dt_detail_tscc.Rows[row - 1]["so_tien_den_han"].ToString());
                so_tien_den_han.InsertText(common_function.format_num_to_string(dt_detail_tscc.Rows[row - 1]["so_tien_den_han"].ToString(), ".", false), false, content_title);
                so_tien_den_han.Alignment = Alignment.right;
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];

                index_col += 1;
                Paragraph cell_don_vi_phat_hanh = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                cell_don_vi_phat_hanh.InsertText(dt_detail_tscc.Rows[row - 1]["don_vi_phat_hanh"].ToString(), false, content_title);
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];

            }
            if (total_row_table >= 3)
            {
                int index_col = 0;
                int row = total_row_table - 1;
                Paragraph cell_stt = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                cell_stt.InsertText("", false, content_title);
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];

                index_col += 1;
                Paragraph cell_loai = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                cell_loai.InsertText("", false, content_title);
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];

                index_col += 1;
                Paragraph cell_so_tk = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                cell_so_tk.InsertText("Tổng", false, content_title);
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];

                index_col += 1;
                Paragraph cell_menh_gia = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                cell_menh_gia.InsertText("", false, content_title);
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];
                tai_san_table.Rows[row].Cells[stt].Paragraphs.Last().Alignment = Alignment.right;

                index_col += 1;
                Paragraph cell_ky_han = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                cell_ky_han.InsertText("", false, content_title);
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];

                index_col += 1;
                Paragraph cell_ngay_den_han = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                cell_ngay_den_han.InsertText("", false, content_title);
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];
                tai_san_table.Rows[row].Cells[stt].Paragraphs.Last().Alignment = Alignment.right;

                index_col += 1;
                Paragraph lai_suat = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                lai_suat.InsertText("", false, content_title);
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];
                tai_san_table.Rows[row].Cells[stt].Paragraphs.Last().Alignment = Alignment.right;

                index_col += 1;
                Paragraph so_tien_den_han = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                so_tien_den_han.InsertText(common_function.format_num_to_string(total_value.ToString(), ".", false), false, content_title);
                so_tien_den_han.Alignment = Alignment.right;
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];

                index_col += 1;
                Paragraph cell_don_vi_phat_hanh = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                cell_don_vi_phat_hanh.InsertText("", false, content_title);
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];
            }
            t.Remove();
            template.Save();
            template.Dispose();
            return mau_bien_ban;
        }
        public string replace_table_nhap_kho_tai_san_cam_co(System.Data.DataTable dt, System.Data.DataTable dt_detail_tscc, string mau_bien_ban, string only_file_name,
            int stt_table)
        {
            // Modify to suit your machine:
            log.Info("buoc 1000");
            DocX template = DocX.Load(mau_bien_ban);
            Novacode.Table t = template.Tables[stt_table];
            int total_row_table = dt_detail_tscc.Rows.Count + 1;
            Novacode.Table tai_san_table = t.InsertTableAfterSelf(total_row_table, 8);
            tai_san_table.Design = TableDesign.TableGrid;
            #region Table title
            Formatting table_title = new Formatting();
            table_title.Bold = true;
            table_title.FontFamily = new System.Drawing.FontFamily("Times New Roman");
            table_title.Size = 10;
            int stt = 0;
            int[] array_with = new int[8];
            array_with[0] = 43;
            array_with[1] = 133;
            array_with[2] = 96;
            array_with[3] = 98;
            array_with[4] = 54;
            array_with[5] = 54;
            array_with[6] = 84;
            array_with[7] = 103;
            string tien_te = dt_detail_tscc.Rows[0]["tien_te"].ToString();
            tai_san_table.Rows[0].Cells[stt].InsertParagraph("STT", false, table_title);
            tai_san_table.Rows[0].Cells[stt].Width = array_with[stt];
            tai_san_table.Rows[0].Cells[stt].VerticalAlignment = VerticalAlignment.Center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.First().Alignment = Alignment.center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.Last().Alignment = Alignment.center;
            stt += 1;
            tai_san_table.Rows[0].Cells[stt].InsertParagraph("Số FDR", false, table_title);
            tai_san_table.Rows[0].Cells[stt].Width = array_with[stt];
            tai_san_table.Rows[0].Cells[stt].VerticalAlignment = VerticalAlignment.Center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.First().Alignment = Alignment.center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.Last().Alignment = Alignment.center;
            stt += 1;
            tai_san_table.Rows[0].Cells[stt].InsertParagraph("Số Seri", false, table_title);
            tai_san_table.Rows[0].Cells[stt].Width = array_with[stt];
            tai_san_table.Rows[0].Cells[stt].VerticalAlignment = VerticalAlignment.Center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.First().Alignment = Alignment.center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.Last().Alignment = Alignment.center;
            stt += 1;
            tai_san_table.Rows[0].Cells[stt].InsertParagraph("Mệnh giá " + tien_te, false, table_title);
            tai_san_table.Rows[0].Cells[stt].Width = array_with[stt];
            tai_san_table.Rows[0].Cells[stt].VerticalAlignment = VerticalAlignment.Center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.First().Alignment = Alignment.center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.Last().Alignment = Alignment.center;
            stt += 1;
            tai_san_table.Rows[0].Cells[stt].InsertParagraph("Tiền tệ", false, table_title);
            tai_san_table.Rows[0].Cells[stt].Width = array_with[stt];
            tai_san_table.Rows[0].Cells[stt].VerticalAlignment = VerticalAlignment.Center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.First().Alignment = Alignment.center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.Last().Alignment = Alignment.center;
            stt += 1;
            tai_san_table.Rows[0].Cells[stt].InsertParagraph("Kỳ hạn", false, table_title);
            tai_san_table.Rows[0].Cells[stt].Width = array_with[stt];
            tai_san_table.Rows[0].Cells[stt].VerticalAlignment = VerticalAlignment.Center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.First().Alignment = Alignment.center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.Last().Alignment = Alignment.center;
            stt += 1;
            tai_san_table.Rows[0].Cells[stt].InsertParagraph("Ngày đến hạn", false, table_title);
            tai_san_table.Rows[0].Cells[stt].Width = array_with[stt];
            tai_san_table.Rows[0].Cells[stt].VerticalAlignment = VerticalAlignment.Center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.First().Alignment = Alignment.center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.Last().Alignment = Alignment.center;
            stt += 1;
            tai_san_table.Rows[0].Cells[stt].InsertParagraph("Đơn vị phát hành", false, table_title);
            tai_san_table.Rows[0].Cells[stt].Width = array_with[stt];
            tai_san_table.Rows[0].Cells[stt].VerticalAlignment = VerticalAlignment.Center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.First().Alignment = Alignment.center;
            tai_san_table.Rows[0].Cells[stt].Paragraphs.Last().Alignment = Alignment.center;
            #endregion

            // Loop through the rows in the Table and insert data from the data source.
            Formatting content_title = new Formatting();
            content_title.FontFamily = new System.Drawing.FontFamily("Times New Roman");
            content_title.Size = 10;
            double total_value = 0;
            for (int row = 1; row < dt_detail_tscc.Rows.Count + 1; row++)
            {
                int index_col = 0;
                Paragraph cell_stt = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                cell_stt.InsertText(row.ToString(), false, content_title);
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];
                index_col += 1;
                Paragraph cell_loai = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                cell_loai.InsertText(dt_detail_tscc.Rows[row - 1]["so_tk"].ToString(), false, content_title);
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];

                index_col += 1;
                Paragraph cell_so_tk = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                cell_so_tk.InsertText(dt_detail_tscc.Rows[row - 1]["so_seri"].ToString(), false, content_title);
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];

                index_col += 1;
                Paragraph cell_menh_gia = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                cell_menh_gia.InsertText(common_function.format_num_to_string(dt_detail_tscc.Rows[row - 1]["menh_gia"].ToString(), ".", false), false, content_title);
                cell_menh_gia.Alignment = Alignment.right;
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];

                index_col += 1;
                Paragraph cell_tien_te = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                cell_tien_te.InsertText(dt_detail_tscc.Rows[row - 1]["tien_te"].ToString(), false, content_title);
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];

                index_col += 1;
                Paragraph cell_ky_han = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                cell_ky_han.InsertText(dt_detail_tscc.Rows[row - 1]["ky_han"].ToString(), false, content_title);
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];

                index_col += 1;
                Paragraph cell_ngay_den_han = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                cell_ngay_den_han.InsertText(Convert.ToDateTime(dt_detail_tscc.Rows[row - 1]["ngay_den_han"]).ToString("dd/MM/yyyy"), false, content_title);
                cell_ngay_den_han.Alignment = Alignment.right;
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];

                index_col += 1;
                Paragraph cell_don_vi_phat_hanh = tai_san_table.Rows[row].Cells[index_col].Paragraphs[0];
                cell_don_vi_phat_hanh.InsertText(dt_detail_tscc.Rows[row - 1]["don_vi_phat_hanh"].ToString(), false, content_title);
                tai_san_table.Rows[row].Cells[index_col].Width = array_with[index_col];

            }
            t.Remove();
            template.Save();
            template.Dispose();
            return mau_bien_ban;
        }

        public string replace_table_all_case_base_define(System.Data.DataRow row_header, System.Data.DataTable dt_field, System.Data.DataTable dt_detail,
            System.Data.DataTable dt_column, System.Data.DataTable dt_total, string mau_bien_ban, string only_file_name,
            int stt_table, int num_col, int dong_bd_co_dlieu,
            string para01, string para02, string para03, string para04, string para05,
            string server, int port, string database_name)
        {
            // Modify to suit your machine:
            DocX template = DocX.Load(mau_bien_ban);
            Novacode.Table t = template.Tables[stt_table];
            int total_row_table = dt_detail.Rows.Count + 1;
            if (dt_total.Rows.Count > 0)
            {
                total_row_table++;
            }
            Novacode.Table insert_table = t.InsertTableAfterSelf(total_row_table, num_col);
            insert_table.Design = TableDesign.TableGrid;
            #region Table title
            Formatting format_table_header = new Formatting();
            format_table_header.Bold = true;
            format_table_header.FontFamily = new System.Drawing.FontFamily("Times New Roman");
            format_table_header.Size = 10;
            int stt = 0;
            int[] array_with = new int[num_col];
            int index_col = 1;
            for (index_col = 0; index_col < num_col; index_col++)
            {
                array_with[index_col] = Convert.ToInt32(dt_column.Rows[index_col]["col_width"].ToString());
            }
            for (index_col = 0; index_col < num_col; index_col++)
            {
                string header_text = dt_column.Rows[index_col]["header_text"].ToString();
                insert_table.Rows[0].Cells[index_col].InsertParagraph(header_text, false, format_table_header);
                insert_table.Rows[0].Cells[index_col].Width = array_with[index_col];
                insert_table.Rows[0].Cells[index_col].VerticalAlignment = VerticalAlignment.Center;
                insert_table.Rows[0].Cells[index_col].Paragraphs.First().Alignment = Alignment.center;
                insert_table.Rows[0].Cells[index_col].Paragraphs.Last().Alignment = Alignment.center;
            }

            #endregion

            // Loop through the rows in the Table and insert data from the data source.
            Formatting content_title = new Formatting();
            content_title.FontFamily = new System.Drawing.FontFamily("Times New Roman");
            content_title.Size = 10;
            for (int row_detail = 1; row_detail < dt_detail.Rows.Count + 1; row_detail++)
            {
                for (index_col = 0; index_col < num_col; index_col++)
                {
                    Paragraph cell_cur = insert_table.Rows[row_detail].Cells[index_col].Paragraphs[0];
                    string type = dt_column.Rows[index_col]["col_type"].ToString();
                    string field_text = dt_column.Rows[index_col]["field_text"].ToString();
                    string convert_dd_so = dt_column.Rows[index_col]["convert_dd_so"].ToString();
                    string value_cur = dt_detail.Rows[row_detail - 1][field_text].ToString();
                    if (type.ToLower() == "number")
                    {
                        value_cur = common_function.format_num_to_string(Convert.ToInt64(value_cur).ToString(), ".", false);
                        cell_cur.Alignment = Alignment.right;
                    }
                    if (convert_dd_so == "" || convert_dd_so == "false")
                        cell_cur.InsertText(value_cur, false, content_title);
                    else
                    {
                        if (value_cur == ".00") value_cur = "0";
                        value_cur = value_cur.Replace('.', ';');
                        value_cur = value_cur.Replace(',', '.');
                        value_cur = value_cur.Replace(';', ',');
                        cell_cur.InsertText(value_cur, false, content_title);
                    }
                }
            }
            if (dt_total.Rows.Count > 0)
            {
                int row_index_total = total_row_table - 1;
                Formatting format_table_total = new Formatting();
                format_table_total.Bold = true;
                format_table_total.FontFamily = new System.Drawing.FontFamily("Times New Roman");
                format_table_total.Size = 10;
                for (int col_index_total = 0; col_index_total < dt_total.Rows.Count; col_index_total++)
                {
                    index_col = Convert.ToInt32(dt_total.Rows[col_index_total]["from_cell"].ToString());
                    int index_col_to = Convert.ToInt32(dt_total.Rows[col_index_total]["to_cell"].ToString());
                    string value_type = dt_total.Rows[col_index_total]["value_type"].ToString();
                    if (index_col < index_col_to)
                    {
                        insert_table.Rows[row_index_total].MergeCells(index_col, index_col_to);
                        for (int i = index_col; i <= index_col_to; i++)
                        {
                            insert_table.Rows[row_index_total].Cells[index_col].RemoveParagraphAt(i);
                        }
                    }
                    Paragraph cell_cur = insert_table.Rows[row_index_total].Cells[index_col].Paragraphs[0];
                    string field_value = "";
                    if (value_type == "value")
                    {
                        field_value = get_value_from_field(row_header, dt_field, dt_total.Rows[col_index_total]["field_replace"].ToString());
                        insert_table.Rows[row_index_total].Cells[index_col].VerticalAlignment = VerticalAlignment.Center;
                        insert_table.Rows[row_index_total].Cells[index_col].Paragraphs.First().Alignment = Alignment.right;
                        insert_table.Rows[row_index_total].Cells[index_col].Paragraphs.Last().Alignment = Alignment.right;
                        field_value = common_function.format_num_to_string(field_value, ".", false);
                        //cell_cur.InsertText(field_value, false, content_title);
                        CustomProperty value_text_total = new CustomProperty("bidv" + col_index_total.ToString(), field_value);
                        cell_cur.InsertDocProperty(value_text_total, false, format_table_total);
                    }
                    else if (value_type == "sql_base")
                    {
                        string sql_base = dt_total.Rows[col_index_total]["sql_base"].ToString();
                        sql_base = sql_base.Replace("para01", para01);
                        sql_base = sql_base.Replace("para02", para02);
                        sql_base = sql_base.Replace("para03", para03);
                        sql_base = sql_base.Replace("para04", para04);
                        sql_base = sql_base.Replace("para05", para05);
                        DataTable dt_value = new DataTable();
                        Execute_SQL ObjExecute = new Execute_SQL();
                        dt_value = ObjExecute.GetData(sql_base, server, port, database_name);
                        field_value = "0";
                        if (dt_value.Rows.Count > 0)
                        {
                            field_value = dt_value.Rows[0][0].ToString();
                        }
                        insert_table.Rows[row_index_total].Cells[index_col].VerticalAlignment = VerticalAlignment.Center;
                        insert_table.Rows[row_index_total].Cells[index_col].Paragraphs.First().Alignment = Alignment.right;
                        insert_table.Rows[row_index_total].Cells[index_col].Paragraphs.Last().Alignment = Alignment.right;
                        field_value = common_function.format_num_to_string(field_value, ".", false);
                        //cell_cur.InsertText(field_value, false, content_title);
                        CustomProperty value_text_total = new CustomProperty("bidv" + col_index_total.ToString(), field_value);
                        cell_cur.InsertDocProperty(value_text_total, false, format_table_total);
                    }
                    else
                    {
                        /// value tong:
                        insert_table.Rows[row_index_total].Cells[index_col].VerticalAlignment = VerticalAlignment.Center;
                        insert_table.Rows[row_index_total].Cells[index_col].Paragraphs.First().Alignment = Alignment.center;
                        insert_table.Rows[row_index_total].Cells[index_col].Paragraphs.Last().Alignment = Alignment.center;
                        field_value = dt_total.Rows[col_index_total]["field_replace"].ToString().Trim();
                        CustomProperty value_text_total = new CustomProperty("bidv" + col_index_total.ToString(), field_value);
                        cell_cur.InsertDocProperty(value_text_total, false, format_table_total);
                    }
                }
            }

            t.Remove();
            template.Save();
            template.Dispose();
            return mau_bien_ban;
        }

        public void CreateWordDocumentTemplateAllTable_NotDynamicTable(ref DocX wordApp, System.Data.DataRow row_header, System.Data.DataTable dt_ccstk,
            System.Data.DataTable dt_field_header, System.Data.DataTable dt_field,
            System.Data.DataTable dt_total, string table_index, int num_col, string num_row, int font_size, ref int table_deleted_count, int dong_bd_co_dlieu,
            int so_dong_cho_1_nhom,
            string para01, string para02, string para03, string para04, string para05,
            string server, int port, string database_name)
        {
            if (dt_ccstk.Rows.Count > 0)
            {
                int i = 0;
                Novacode.Table t = wordApp.Tables[Convert.ToInt32(table_index) - table_deleted_count];
                //t.Alignment = Alignment.center;
                if (dt_field.Rows.Count == 0)
                    num_col = 0;
                int so_dong_tru_1 = Convert.ToInt32(num_row) - 1;
                int vt_row_template = 1;
                if (t.Rows.Count <= 1) vt_row_template = 0;
                for (i = 0; i < dt_ccstk.Rows.Count; i++)
                {
                    DataRow row = dt_ccstk.Rows[i];
                    Novacode.Row aRowAdd = t.Rows[vt_row_template];
                    if (i > so_dong_tru_1)
                    {
                        aRowAdd = t.InsertRow();
                        for (int row_field_index = 0; row_field_index < num_col; row_field_index++)
                        {
                            DataRow row_field = dt_field.Rows[row_field_index];
                            double col_width = Convert.ToDouble(row_field["col_width"].ToString());
                            aRowAdd.Cells[row_field_index].Width = col_width;
                        }
                    }
                    for (int row_field_index = 0; row_field_index < dt_field.Rows.Count; row_field_index++)
                    {
                        //log.Info(string.Format("buoc 3. dong {0}", row_field_index));11
                        if (i <= so_dong_tru_1)
                        {
                            DataRow row_field = dt_field.Rows[row_field_index];
                            string field_replace = row_field["field_text"].ToString();
                            string field_value = row[field_replace].ToString().Trim();
                            string field_type = row_field["col_type"].ToString().ToLower();
                            string convert_dd_so = row_field["convert_dd_so"].ToString().ToLower();
                            field_replace = string.Format("{0}_{1:000}", field_replace, i + 1);
                            if (field_type == "date_t")
                            {
                                string svalue = "";
                                if (field_value != "")
                                {
                                    svalue = Convert.ToDateTime(field_value).ToString("dd/MM/yyyy");
                                }
                                this.FindAndReplaceNew(wordApp, field_replace, svalue);
                            }
                            else if (field_type == "number")
                            {
                                if (field_value != "")
                                {
                                    this.FindAndReplaceNew(wordApp, field_replace, string.Format("{0:#,##0}", Convert.ToDouble(field_value)));
                                }
                                else
                                {
                                    this.FindAndReplaceNew(wordApp, field_replace, string.Format("{0:#,##0}", 0));
                                }

                            }
                            else
                            {
                                if (convert_dd_so == "" || convert_dd_so == "false")
                                    this.FindAndReplaceNew(wordApp, field_replace, field_value);
                                else
                                {
                                    if (field_value == ".00") field_value = "0";
                                    field_value = field_value.Replace('.', ';');
                                    field_value = field_value.Replace(',', '.');
                                    field_value = field_value.Replace(';', ',');
                                    this.FindAndReplaceNew(wordApp, field_replace, field_value);
                                }
                            }
                        }
                        else
                        {
                            /// phần số dòng dynamic được tạo ra theo tiêu chí của bảng định nghĩa 
                            if (row_field_index >= num_col)
                                break;
                            DataRow row_field = dt_field.Rows[row_field_index];
                            string field_replace = row_field["field_text"].ToString();
                            string field_value = row[field_replace].ToString().Trim();
                            string field_type = row_field["col_type"].ToString().ToLower();
                            string canh_le = row_field["canh_le"].ToString().ToLower();
                            string convert_dd_so = row_field["convert_dd_so"].ToString().ToLower();
                            string is_border = row_field["is_border"].ToString().ToLower();
                            Formatting table_general = new Formatting();
                            table_general.Bold = true;
                            table_general.FontFamily = new System.Drawing.FontFamily("Times New Roman");
                            if (convert_dd_so == "true")
                            {
                                if (field_value == ".00") field_value = "0";
                                field_value = field_value.Replace('.', ';');
                                field_value = field_value.Replace(',', '.');
                                field_value = field_value.Replace(';', ',');
                            }
                            aRowAdd.Cells[row_field_index].VerticalAlignment = VerticalAlignment.Center;
                            //aRowAdd.Cells[row_field_index].Remove;
                            aRowAdd.Cells[row_field_index].Paragraphs.First().Append(field_value);
                            if (is_border == "false")
                            {
                                Border c = new Border(Novacode.BorderStyle.Tcbs_none, BorderSize.one, 0, Color.White);
                                aRowAdd.Cells[row_field_index].SetBorder(TableCellBorderType.Bottom, c);
                                aRowAdd.Cells[row_field_index].SetBorder(TableCellBorderType.Top, c);
                                aRowAdd.Cells[row_field_index].SetBorder(TableCellBorderType.Left, c);
                                aRowAdd.Cells[row_field_index].SetBorder(TableCellBorderType.Right, c);
                            }
                            if (canh_le == "l")
                            {
                                aRowAdd.Cells[row_field_index].Paragraphs.First().Alignment = Alignment.left;
                            }
                            else if (canh_le == "r")
                            {
                                aRowAdd.Cells[row_field_index].Paragraphs.First().Alignment = Alignment.right;
                            }
                            else if (canh_le == "c")
                            {
                                aRowAdd.Cells[row_field_index].Paragraphs.First().Alignment = Alignment.center;
                            }
                            else
                            {
                                aRowAdd.Cells[row_field_index].Paragraphs.First().Alignment = Alignment.left;
                            }
                            aRowAdd.Cells[row_field_index].Paragraphs.First().Font(table_general.FontFamily);
                            aRowAdd.Cells[row_field_index].Paragraphs.First().FontSize(font_size);
                        }

                    }
                    if (i > so_dong_tru_1)
                    {
                        t.Rows.Add(aRowAdd);
                    }
                }
                int start_i = i * so_dong_cho_1_nhom + dong_bd_co_dlieu;
                int end_i = Convert.ToInt32(num_row) * so_dong_cho_1_nhom + dong_bd_co_dlieu;
                if (start_i < end_i)
                {
                    for (i = start_i; i < end_i; i++)
                    {
                        t.Rows[start_i].Remove();
                    }
                }
                /// Thực hiện điền giá trị total
                if (dt_total.Rows.Count > 0)
                {
                    Formatting content_title = new Formatting();
                    content_title.FontFamily = new System.Drawing.FontFamily("Times New Roman");
                    content_title.Size = font_size;
                    content_title.Bold = true;
                    Novacode.Row aRowAdd = t.Rows[vt_row_template];
                    aRowAdd = t.InsertRow();
                    for (int row_field_index = 0; row_field_index < num_col; row_field_index++)
                    {
                        DataRow row_field = dt_field.Rows[row_field_index];
                        double col_width = Convert.ToDouble(row_field["col_width"].ToString());
                        aRowAdd.Cells[row_field_index].Width = col_width;
                    }
                    t.Rows.Add(aRowAdd);
                    Formatting format_table_total = new Formatting();
                    format_table_total.Bold = true;
                    format_table_total.FontFamily = new System.Drawing.FontFamily("Times New Roman");
                    format_table_total.Size = font_size;

                    int row_index_total = dt_ccstk.Rows.Count + dong_bd_co_dlieu;
                    for (int col_index_total = 0; col_index_total < dt_total.Rows.Count; col_index_total++)
                    {
                        int index_col = Convert.ToInt32(dt_total.Rows[col_index_total]["from_cell"].ToString());
                        int index_col_to = Convert.ToInt32(dt_total.Rows[col_index_total]["to_cell"].ToString());
                        string value_type = dt_total.Rows[col_index_total]["value_type"].ToString();
                        string convert_dd_so = dt_total.Rows[col_index_total]["convert_dd_so"].ToString().ToLower();
                        if (index_col < index_col_to)
                        {
                            t.Rows[row_index_total].MergeCells(index_col, index_col_to);
                            for (i = index_col; i <= index_col_to; i++)
                            {
                                t.Rows[row_index_total].Cells[index_col].RemoveParagraphAt(i);
                            }
                            while (t.Rows[row_index_total].Cells[index_col].Paragraphs.Count > 1)
                            {
                                t.Rows[row_index_total].Cells[index_col].RemoveParagraphAt(1);
                            }
                            t.Rows[row_index_total].Cells[index_col].VerticalAlignment = VerticalAlignment.Center;
                        }
                        Paragraph cell_cur = t.Rows[row_index_total].Cells[index_col].Paragraphs[0];
                        string field_value = "";
                        if (value_type == "value")
                        {
                            field_value = row_header[dt_total.Rows[col_index_total]["field_replace"].ToString()].ToString().Trim();
                            if (convert_dd_so == "true")
                            {
                                if (field_value == ".00") field_value = "0";
                                field_value = field_value.Replace('.', ';');
                                field_value = field_value.Replace(',', '.');
                                field_value = field_value.Replace(';', ',');
                            }
                            aRowAdd.Cells[col_index_total].Paragraphs.First().Append(field_value);
                            //aRowAdd.Height = ;
                            aRowAdd.Cells[col_index_total].VerticalAlignment = VerticalAlignment.Center;
                            aRowAdd.Cells[col_index_total].Paragraphs.First().Alignment = Alignment.right;
                            aRowAdd.Cells[col_index_total].Paragraphs.First().Font(format_table_total.FontFamily);
                            aRowAdd.Cells[col_index_total].Paragraphs.First().Bold();
                            aRowAdd.Cells[col_index_total].Paragraphs.First().FontSize(font_size);
                        }
                        else if (value_type == "value_detail")
                        {
                            field_value = "";
                            if (dt_ccstk.Rows.Count > 0) {
                                field_value = dt_ccstk.Rows[0][dt_total.Rows[col_index_total]["field_replace"].ToString()].ToString().Trim();
                            }
                            if (convert_dd_so == "true")
                            {
                                if (field_value == ".00") field_value = "0";
                                field_value = field_value.Replace('.', ';');
                                field_value = field_value.Replace(',', '.');
                                field_value = field_value.Replace(';', ',');
                            }
                            aRowAdd.Cells[col_index_total].Paragraphs.First().Append(field_value);
                            aRowAdd.Cells[col_index_total].Paragraphs.First().Alignment = Alignment.center;
                            aRowAdd.Cells[col_index_total].Paragraphs.First().Font(format_table_total.FontFamily);
                            aRowAdd.Cells[col_index_total].Paragraphs.First().Bold();
                            aRowAdd.Cells[col_index_total].Paragraphs.First().FontSize(font_size);
                        }
                        else if (value_type == "sql_base")
                        {
                            string sql_base = dt_total.Rows[col_index_total]["sql_base"].ToString();
                            sql_base = sql_base.Replace("para01", para01);
                            sql_base = sql_base.Replace("para02", para02);
                            sql_base = sql_base.Replace("para03", para03);
                            sql_base = sql_base.Replace("para04", para04);
                            sql_base = sql_base.Replace("para05", para05);
                            DataTable dt_value = new DataTable();
                            Execute_SQL ObjExecute = new Execute_SQL();
                            dt_value = ObjExecute.GetData(sql_base, server, port, database_name);
                            field_value = "0";
                            if (dt_value.Rows.Count > 0)
                            {
                                field_value = dt_value.Rows[0][0].ToString();
                            }
                            if (convert_dd_so == "true")
                            {
                                if (field_value == ".00") field_value = "0";
                                field_value = field_value.Replace('.', ';');
                                field_value = field_value.Replace(',', '.');
                                field_value = field_value.Replace(';', ',');
                            }
                            t.Rows[row_index_total].Cells[index_col].VerticalAlignment = VerticalAlignment.Center;
                            t.Rows[row_index_total].Cells[index_col].Paragraphs.First().Alignment = Alignment.right;
                            t.Rows[row_index_total].Cells[index_col].Paragraphs.Last().Alignment = Alignment.right;
                            //field_value = common_function.format_num_to_string(field_value, ".", false);
                            CustomProperty value_text_total = new CustomProperty("bidv" + col_index_total.ToString(), field_value);
                            cell_cur.InsertDocProperty(value_text_total, false, format_table_total);
                            //cell_cur.InsertText(field_value, false, content_title);
                        }
                        else
                        {
                            /// value tong:
                            field_value = dt_total.Rows[col_index_total]["field_replace"].ToString().Trim();
                            aRowAdd.Cells[col_index_total].Paragraphs.First().Append(field_value);
                            aRowAdd.Cells[col_index_total].Paragraphs.First().Alignment = Alignment.center;
                            aRowAdd.Cells[col_index_total].Paragraphs.First().Font(format_table_total.FontFamily);
                            aRowAdd.Cells[col_index_total].Paragraphs.First().Bold();
                            aRowAdd.Cells[col_index_total].Paragraphs.First().FontSize(font_size);
                        }
                    }
                }
            }
            else
            {
                Novacode.Table t = wordApp.Tables[Convert.ToInt32(table_index) - table_deleted_count];
                table_deleted_count += 1;
                t.Remove();
            }
        }

        public string CreateBienBanTempalte_2020(System.Data.DataRow row, string mau_bien_ban, System.Data.DataTable dt_field)
        {
            // Modify to suit your machine:
            log.Info("buoc 1");
            DirectoryInfo inputDir = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TemplateFile"));
            DirectoryInfo inputDirTemp = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/TemplateTemp"));
            DirectoryInfo outputDir = new DirectoryInfo(System.Web.Hosting.HostingEnvironment.MapPath("~/ExportFile"));
            string fileName_tempalte = string.Format(@"\{0}", mau_bien_ban);
            string[] array_mau_bien_ban = mau_bien_ban.Split('.');
            string fileName_template_temp = string.Format(@"{0}_{1}", string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now), mau_bien_ban); ;
            string fileName_output = string.Format(@"{0}_{1}_{2}", string.Format("{0:yyyy-MM-dd_HH_mm_ss_fff}", DateTime.Now), "ccstk", array_mau_bien_ban[0]); ;
            string full_file_template = inputDir + fileName_tempalte;
            string full_file_template_temp = inputDirTemp + "\\" + fileName_template_temp;
            string full_file_output = outputDir + "\\" + fileName_output;
            System.IO.File.Copy(full_file_template, full_file_template_temp, true);
            log.Info("buoc 2 out file " + full_file_output);
            CreateWordDocumentTemplateAll_2020(full_file_template_temp, full_file_output + ".docx", row, dt_field);

            // Create a document in memory:
            //var doc = DocX.Create(full_file);

            //// Insert a paragrpah:
            //doc.InsertParagraph("This is my first paragraph");

            //// Save to the output directory:
            //doc.Save();
            return full_file_output + ".docx";
            // Open in Word:
            //Process.Start("WINWORD.EXE", fileName);
        }

        private void CreateWordDocumentTemplateAll_2020(object filename, object savaAs, DataRow row, System.Data.DataTable dt_field)
        {
            object missing = Missing.Value;
            string tempPath = null;
            log.Info("buoc 2.7");
            DocX wordApp;
            log.Info("buoc 2.8");

            Word.Document aDoc = null;

            if (File.Exists((string)filename))
            {
                DateTime today = DateTime.Now;

                object readOnly = false; //default
                object isVisible = false;

                //wordApp.Visible = false;
                log.Info("buoc 2.10" + filename);
                wordApp = DocX.Load(filename.ToString());

                log.Info("buoc 3");

                for (int row_field_index = 0; row_field_index < dt_field.Rows.Count; row_field_index++)
                {
                    DataRow row_field = dt_field.Rows[row_field_index];
                    string field_replace = row_field["replace"].ToString();
                    string field_value = row[row_field["value"].ToString()].ToString();
                    string field_type = row_field["type"].ToString().ToLower();
                    if (field_type == "date_t")
                    {
                        this.FindAndReplace_2020(wordApp, field_replace, Convert.ToDateTime(field_value).ToString("dd/MM/yyyy"));
                    }
                    else if (field_type == "number")
                    {
                        this.FindAndReplace_2020(wordApp, field_replace, common_function.format_num_to_string(Convert.ToDouble(field_value).ToString(), ".", false));
                    }
                    else
                    {
                        this.FindAndReplace_2020(wordApp, field_replace, field_value.Trim());
                    }
                }
                log.Info("buoc 4");

                wordApp.SaveAs(savaAs.ToString());
                wordApp.Dispose();

            }
        }

        private void FindAndReplace_2020(DocX wordApp, object findText, object replaceWithText)
        {
            wordApp.ReplaceText("<" + findText.ToString() + ">", replaceWithText.ToString());
            wordApp.ReplaceText("<" + findText.ToString().ToUpper() + ">", replaceWithText.ToString().ToUpper());
        }

        public string replace_table_all_case_base_define_2020(System.Data.DataRow row_header, System.Data.DataTable dt_field, System.Data.DataTable dt_detail,
    System.Data.DataTable dt_column, System.Data.DataTable dt_total, string mau_bien_ban, string only_file_name,
    int stt_table, int num_col)
        {
            // Modify to suit your machine:
            DocX template = DocX.Load(mau_bien_ban);
            Novacode.Table t = template.Tables[stt_table];
            int total_row_table = dt_detail.Rows.Count + 1;
            if (dt_total.Rows.Count > 0)
            {
                total_row_table++;
            }
            Novacode.Table insert_table = t.InsertTableAfterSelf(total_row_table, num_col);
            insert_table.Design = TableDesign.TableGrid;
            #region Table title
            Formatting format_table_header = new Formatting();
            format_table_header.Bold = true;
            format_table_header.FontFamily = new System.Drawing.FontFamily("Times New Roman");
            format_table_header.Size = 10;
            int stt = 0;
            int[] array_with = new int[num_col];
            int index_col = 1;
            for (index_col = 0; index_col < num_col; index_col++)
            {
                array_with[index_col] = Convert.ToInt32(dt_column.Rows[index_col]["col_width"].ToString());
            }
            for (index_col = 0; index_col < num_col; index_col++)
            {
                string header_text = dt_column.Rows[index_col]["header_text"].ToString();
                insert_table.Rows[0].Cells[index_col].InsertParagraph(header_text, false, format_table_header);
                insert_table.Rows[0].Cells[index_col].Width = array_with[index_col];
                insert_table.Rows[0].Cells[index_col].VerticalAlignment = VerticalAlignment.Center;
                insert_table.Rows[0].Cells[index_col].Paragraphs.First().Alignment = Alignment.center;
                insert_table.Rows[0].Cells[index_col].Paragraphs.Last().Alignment = Alignment.center;
            }

            #endregion

            // Loop through the rows in the Table and insert data from the data source.
            Formatting content_title = new Formatting();
            content_title.FontFamily = new System.Drawing.FontFamily("Times New Roman");
            content_title.Size = 10;
            for (int row_detail = 1; row_detail < dt_detail.Rows.Count + 1; row_detail++)
            {
                for (index_col = 0; index_col < num_col; index_col++)
                {
                    Paragraph cell_cur = insert_table.Rows[row_detail].Cells[index_col].Paragraphs[0];
                    string type = dt_column.Rows[index_col]["col_type"].ToString();
                    string field_text = dt_column.Rows[index_col]["field_text"].ToString();
                    string value_cur = dt_detail.Rows[row_detail - 1][field_text].ToString();
                    if (type.ToLower() == "number")
                    {
                        value_cur = common_function.format_num_to_string(Convert.ToInt64(value_cur).ToString(), ".", false);
                        cell_cur.Alignment = Alignment.right;
                    }
                    cell_cur.InsertText(value_cur, false, content_title);
                }
            }
            if (dt_total.Rows.Count > 0)
            {
                int row_index_total = total_row_table - 1;
                for (int col_index_total = 0; col_index_total < dt_total.Rows.Count; col_index_total++)
                {
                    index_col = Convert.ToInt32(dt_total.Rows[col_index_total]["from_cell"].ToString());
                    int index_col_to = Convert.ToInt32(dt_total.Rows[col_index_total]["to_cell"].ToString());
                    string value_type = dt_total.Rows[col_index_total]["value_type"].ToString();
                    if (index_col < index_col_to)
                    {
                        insert_table.Rows[row_index_total].MergeCells(index_col, index_col_to);
                        for (int i = index_col; i <= index_col_to; i++)
                        {
                            insert_table.Rows[row_index_total].Cells[index_col].RemoveParagraphAt(i);
                        }
                    }
                    Paragraph cell_cur = insert_table.Rows[row_index_total].Cells[index_col].Paragraphs[0];
                    string field_value = "";
                    if (value_type == "value")
                    {
                        field_value = get_value_from_field(row_header, dt_field, dt_total.Rows[col_index_total]["field_replace"].ToString());
                        insert_table.Rows[row_index_total].Cells[index_col].VerticalAlignment = VerticalAlignment.Center;
                        insert_table.Rows[row_index_total].Cells[index_col].Paragraphs.First().Alignment = Alignment.right;
                        insert_table.Rows[row_index_total].Cells[index_col].Paragraphs.Last().Alignment = Alignment.right;
                        field_value = common_function.format_num_to_string(field_value, ".", false);
                        cell_cur.InsertText(field_value, false, content_title);
                    }
                    else
                    {
                        /// value tong:
                        Formatting format_table_total = new Formatting();
                        format_table_total.Bold = true;
                        format_table_total.FontFamily = new System.Drawing.FontFamily("Times New Roman");
                        format_table_total.Size = 10;
                        insert_table.Rows[row_index_total].Cells[index_col].VerticalAlignment = VerticalAlignment.Center;
                        insert_table.Rows[row_index_total].Cells[index_col].Paragraphs.First().Alignment = Alignment.center;
                        insert_table.Rows[row_index_total].Cells[index_col].Paragraphs.Last().Alignment = Alignment.center;
                        field_value = dt_total.Rows[col_index_total]["field_replace"].ToString().Trim();
                        CustomProperty value_text_total = new CustomProperty("bidv" + col_index_total.ToString(), field_value);
                        cell_cur.InsertDocProperty(value_text_total, false, format_table_total);
                    }
                }
            }

            t.Remove();
            template.Save();
            template.Dispose();
            return mau_bien_ban;
        }

        public void CreateWordDocumentTemplateAllTable_NotDynamicTable_2020(ref DocX wordApp, System.Data.DataRow row_header, System.Data.DataTable dt_ccstk,
            System.Data.DataTable dt_field_header, System.Data.DataTable dt_field,
            System.Data.DataTable dt_total, string table_index, int num_col, string num_row, int font_size, ref int table_deleted_count)
        {
            if (dt_ccstk.Rows.Count > 0)
            {
                int i = 0;
                Novacode.Table t = wordApp.Tables[Convert.ToInt32(table_index) - table_deleted_count];

                int so_dong_tru_1 = Convert.ToInt32(num_row) - 1;
                int vt_row_template = 1;
                if (t.Rows.Count <= 1) vt_row_template = 0;
                for (i = 0; i < dt_ccstk.Rows.Count; i++)
                {
                    DataRow row = dt_ccstk.Rows[i];
                    Novacode.Row aRowAdd = t.Rows[vt_row_template];
                    if (i > so_dong_tru_1)
                    {
                        aRowAdd = t.InsertRow();
                        for (int row_field_index = 0; row_field_index < num_col; row_field_index++)
                        {
                            DataRow row_field = dt_field.Rows[row_field_index];
                            double col_width = Convert.ToDouble(row_field["col_width"].ToString());
                            aRowAdd.Cells[row_field_index].Width = col_width;
                        }
                    }
                    for (int row_field_index = 0; row_field_index < dt_field.Rows.Count; row_field_index++)
                    {
                        //log.Info(string.Format("buoc 3. dong {0}", row_field_index));
                        if (i <= so_dong_tru_1)
                        {
                            DataRow row_field = dt_field.Rows[row_field_index];
                            string field_replace = row_field["field_text"].ToString();
                            string field_value = row[field_replace].ToString().Trim();
                            string field_type = row_field["col_type"].ToString().ToLower();
                            field_replace = string.Format("{0}_{1:000}", field_replace, i + 1);
                            if (field_type == "date_t")
                            {
                                string svalue = "";
                                if (field_value != "")
                                {
                                    svalue = Convert.ToDateTime(field_value).ToString("dd/MM/yyyy");
                                }
                                this.FindAndReplace_2020(wordApp, field_replace, svalue);
                            }
                            else if (field_type == "number")
                            {
                                if (field_value != "")
                                {
                                    this.FindAndReplace_2020(wordApp, field_replace, string.Format("{0:#,##0}", Convert.ToDouble(field_value)));
                                }
                                else
                                {
                                    this.FindAndReplace_2020(wordApp, field_replace, string.Format("{0:#,##0}", 0));
                                }

                            }
                            else
                            {
                                this.FindAndReplace_2020(wordApp, field_replace, field_value);
                            }
                        }
                        else
                        {
                            /// phần số dòng dynamic được tạo ra theo tiêu chí của bảng định nghĩa
                            if (row_field_index >= num_col)
                                break;
                            DataRow row_field = dt_field.Rows[row_field_index];
                            string field_replace = row_field["field_text"].ToString();
                            string field_value = row[field_replace].ToString().Trim();
                            string field_type = row_field["col_type"].ToString().ToLower();
                            string canh_le = row_field["canh_le"].ToString().ToLower();
                            Formatting table_general = new Formatting();
                            table_general.Bold = true;
                            table_general.FontFamily = new System.Drawing.FontFamily("Times New Roman");
                            aRowAdd.Cells[row_field_index].Paragraphs.First().Append(field_value);
                            if (canh_le == "l")
                            {
                                aRowAdd.Cells[row_field_index].Paragraphs.First().Alignment = Alignment.left;
                            }
                            else if (canh_le == "r")
                            {
                                aRowAdd.Cells[row_field_index].Paragraphs.First().Alignment = Alignment.right;
                            }
                            else if (canh_le == "c")
                            {
                                aRowAdd.Cells[row_field_index].Paragraphs.First().Alignment = Alignment.center;
                            }
                            else
                            {
                                aRowAdd.Cells[row_field_index].Paragraphs.First().Alignment = Alignment.left;
                            }
                            aRowAdd.Cells[row_field_index].Paragraphs.First().Font(table_general.FontFamily);
                            aRowAdd.Cells[row_field_index].Paragraphs.First().FontSize(font_size);
                        }

                    }
                    if (i > so_dong_tru_1)
                    {
                        t.Rows.Add(aRowAdd);
                    }
                }
                int start_i = i + 1;
                int end_i = Convert.ToInt32(num_row);
                if (start_i < end_i)
                {
                    for (i = start_i; i <= end_i; i++)
                    {
                        t.Rows[start_i].Remove();
                    }
                }
                /// Thực hiện điền giá trị total
                if (dt_total.Rows.Count > 0)
                {
                    Formatting content_title = new Formatting();
                    content_title.FontFamily = new System.Drawing.FontFamily("Times New Roman");
                    content_title.Size = font_size;
                    content_title.Bold = true;
                    Novacode.Row aRowAdd = t.Rows[vt_row_template];
                    aRowAdd = t.InsertRow();
                    for (int row_field_index = 0; row_field_index < num_col; row_field_index++)
                    {
                        DataRow row_field = dt_field.Rows[row_field_index];
                        double col_width = Convert.ToDouble(row_field["col_width"].ToString());
                        aRowAdd.Cells[row_field_index].Width = col_width;
                    }
                    t.Rows.Add(aRowAdd);
                    int row_index_total = dt_ccstk.Rows.Count + 1;
                    for (int col_index_total = 0; col_index_total < dt_total.Rows.Count; col_index_total++)
                    {
                        int index_col = Convert.ToInt32(dt_total.Rows[col_index_total]["from_cell"].ToString());
                        int index_col_to = Convert.ToInt32(dt_total.Rows[col_index_total]["to_cell"].ToString());
                        string value_type = dt_total.Rows[col_index_total]["value_type"].ToString();
                        if (index_col < index_col_to)
                        {
                            t.Rows[row_index_total].MergeCells(index_col, index_col_to);
                            for (i = index_col; i <= index_col_to; i++)
                            {
                                t.Rows[row_index_total].Cells[index_col].RemoveParagraphAt(i);
                            }
                        }
                        Paragraph cell_cur = t.Rows[row_index_total].Cells[index_col].Paragraphs[0];
                        string field_value = "";
                        if (value_type == "value")
                        {
                            field_value = row_header[dt_total.Rows[col_index_total]["field_replace"].ToString()].ToString().Trim();
                            t.Rows[row_index_total].Cells[index_col].VerticalAlignment = VerticalAlignment.Center;
                            t.Rows[row_index_total].Cells[index_col].Paragraphs.First().Alignment = Alignment.right;
                            t.Rows[row_index_total].Cells[index_col].Paragraphs.Last().Alignment = Alignment.right;
                            //field_value = common_function.format_num_to_string(field_value, ".", false);
                            cell_cur.InsertText(field_value, false, content_title);
                        }
                        else if (value_type == "value_detail")
                        {
                            field_value = "";
                            if (dt_ccstk.Rows.Count > 0)
                            {
                                field_value = dt_ccstk.Rows[0][dt_total.Rows[col_index_total]["field_replace"].ToString()].ToString().Trim();
                            }
                            t.Rows[row_index_total].Cells[index_col].VerticalAlignment = VerticalAlignment.Center;
                            t.Rows[row_index_total].Cells[index_col].Paragraphs.First().Alignment = Alignment.right;
                            t.Rows[row_index_total].Cells[index_col].Paragraphs.Last().Alignment = Alignment.right;
                            cell_cur.InsertText(field_value, false, content_title);
                        }
                        else
                        {
                            /// value tong:
                            Formatting format_table_total = new Formatting();
                            format_table_total.Bold = true;
                            format_table_total.FontFamily = new System.Drawing.FontFamily("Times New Roman");
                            format_table_total.Size = font_size;
                            t.Rows[row_index_total].Cells[index_col].VerticalAlignment = VerticalAlignment.Center;
                            t.Rows[row_index_total].Cells[index_col].Paragraphs.First().Alignment = Alignment.center;
                            t.Rows[row_index_total].Cells[index_col].Paragraphs.Last().Alignment = Alignment.center;
                            field_value = dt_total.Rows[col_index_total]["field_replace"].ToString().Trim();
                            CustomProperty value_text_total = new CustomProperty("bidv" + col_index_total.ToString(), field_value);
                            cell_cur.InsertDocProperty(value_text_total, false, format_table_total);
                        }
                    }
                }
            }
            else
            {
                Novacode.Table t = wordApp.Tables[Convert.ToInt32(table_index) - table_deleted_count];
                table_deleted_count += 1;
                t.Remove();
            }
        }

        public string replace_table_all_case_base_define_not_dynamic_2020(System.Data.DataRow row_header, System.Data.DataTable dt_field, System.Data.DataTable dt_detail,
            System.Data.DataTable dt_column, System.Data.DataTable dt_total, string mau_bien_ban, string only_file_name,
            int stt_table, int num_col, int num_row, int font_size, ref int table_deleted_count)
        {
            // Modify to suit your machine:
            DocX template = DocX.Load(mau_bien_ban);
            Novacode.Table t = template.Tables[stt_table - table_deleted_count];
            CreateWordDocumentTemplateAllTable_NotDynamicTable_2020(ref template, row_header, dt_detail, dt_field, dt_column, dt_total, stt_table.ToString(), num_col, num_row.ToString(), font_size, ref table_deleted_count);
            template.Save();
            template.Dispose();
            return mau_bien_ban;
        }

        public string replace_table_all_case_base_define_not_dynamic(System.Data.DataRow row_header, System.Data.DataTable dt_field, System.Data.DataTable dt_detail,
            System.Data.DataTable dt_column, System.Data.DataTable dt_total, string mau_bien_ban, string only_file_name,
            int stt_table, int num_col, int num_row, int font_size, ref int table_deleted_count, int dong_bd_co_dlieu, int so_dong_cho_1_nhom,
            string para01, string para02, string para03, string para04, string para05,
            string server, int port, string database_name)
        {
            // Modify to suit your machine:
            DocX template = DocX.Load(mau_bien_ban);
            Novacode.Table t = template.Tables[stt_table - table_deleted_count];
            CreateWordDocumentTemplateAllTable_NotDynamicTable(ref template, row_header, dt_detail, dt_field, dt_column, dt_total, stt_table.ToString(), num_col, num_row.ToString(), font_size, ref table_deleted_count, dong_bd_co_dlieu, so_dong_cho_1_nhom,
                para01, para02, para03, para04, para05, server, port, database_name);
            template.Save();
            template.Dispose();
            return mau_bien_ban;
        }

    }
}
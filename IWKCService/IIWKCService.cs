using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.IO;

namespace IWKCService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IIWKCService" in both code and config file together.
    [ServiceContract]
    public interface IIWKCService
    {
        [OperationContract]
        void DoWork();

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "CreateExcelFile")]
        string CreateExcelFile(Stream dataStream);

        //Begin CauVo
        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "SyncDBFromFoxPostgreeWithPara")]
        string SyncDBFromFoxPostgreeWithPara(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "SyncDBFromFoxPostgreeForFTP")]
        string SyncDBFromFoxPostgreeForFTP(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "SearchPriceFTPSales")]
        string SearchPriceFTPSales(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "ImportBaoCao02")]
        string ImportBaoCao02(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "SyncDBFromFoxPostgreeForDLTHO")]
        string SyncDBFromFoxPostgreeForDLTHO(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "ImportXuLyLuong")]
        string ImportXuLyLuong(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "ImportFileSystemByExcel")]
        string ImportFileSystemByExcel(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "ExportFileExcelBaoCao")]
        string ExportFileExcelBaoCao(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "create_file_docx_ccstk")]
        string create_file_docx_ccstk(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "create_file_docx_all_template")]
        string create_file_docx_all_template(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "create_file_docx_all_template_2020")]
        string create_file_docx_all_template_2020(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "ImportExportFileGenerateCode")]
        string ImportExportFileGenerateCode(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "MergeExcelFile")]
        string MergeExcelFile(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "ConvertExcelToXLSX")]
        string ConvertExcelToXLSX(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "SentEmailTemplate")]
        string SentEmailTemplate(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "AccessFolderShare")]
        string AccessFolderShare(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "SyncDBFromFoxPostgreeForDLTHO_CN310")]
        string SyncDBFromFoxPostgreeForDLTHO_CN310(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "MergeSheetExcelFile")]
        string MergeSheetExcelFile(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "CallTimeOut")]
        string CallTimeOut(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "create_file_chart_nhom_mau")]
        string create_file_chart_nhom_mau(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "create_file_chart_pcr")]
        string create_file_chart_pcr(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "create_file_chart_vi_sinh")]
        string create_file_chart_vi_sinh(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "create_file_chart_dnm_attm")]
        string create_file_chart_dnm_attm(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "create_file_chart_viem_gan_b_c")]
        string create_file_chart_viem_gan_b_c(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "create_file_word_nhom_mau")]
        string create_file_word_nhom_mau(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "create_file_chart_nuoc_tieu")]
        string create_file_chart_nuoc_tieu(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "create_file_word_pcr")]
        string create_file_word_pcr(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "create_file_word_base_kich_ban")]
        string create_file_word_base_kich_ban(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "noi_file_word_nhom_mau")]
        string noi_file_word_nhom_mau(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "tao_file_tra_ket_qua_nhom_mau")]
        string tao_file_tra_ket_qua_nhom_mau(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "dang_ky_tham_gia_chuong_trinh")]
        string dang_ky_tham_gia_chuong_trinh(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "dang_ky_tham_gia_one_chuong_trinh_chu_ky")]
        string dang_ky_tham_gia_one_chuong_trinh_chu_ky(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "dang_ky_delete_tham_gia_one_chuong_trinh_chu_ky")]
        string dang_ky_delete_tham_gia_one_chuong_trinh_chu_ky(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "ExportFileExcelBaseTemplate")]
        string ExportFileExcelBaseTemplate(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "post_phan_phoi_ws_api")]
        string post_phan_phoi_ws_api(Stream dataStream);

        [OperationContract]
        [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "post_phan_phoi_all_mau_ws_api")]
        string post_phan_phoi_all_mau_ws_api(Stream dataStream);
    
    }
}

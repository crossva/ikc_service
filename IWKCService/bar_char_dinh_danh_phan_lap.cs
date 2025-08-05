using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

/// <summary>
/// Summary description for bar_char_dinh_danh_phan_lap
/// </summary>
public class bar_char_dinh_danh_phan_lap : DevExpress.XtraReports.UI.XtraReport
{
    private DevExpress.XtraReports.UI.DetailBand Detail;
    private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
    private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
    private XRChart xrchart_01;
    private XRChart xrchart_04;
    private XRChart xrchart_03;
    private XRChart xrchart_02;
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    public bar_char_dinh_danh_phan_lap()
    {
        InitializeComponent();
        //
        // TODO: Add constructor logic here
        //
    }

    /// <summary> 
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
            DevExpress.XtraCharts.XYDiagram xyDiagram1 = new DevExpress.XtraCharts.XYDiagram();
            DevExpress.XtraCharts.Legend legend1 = new DevExpress.XtraCharts.Legend();
            DevExpress.XtraCharts.CustomLegendItem customLegendItem1 = new DevExpress.XtraCharts.CustomLegendItem();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(bar_char_dinh_danh_phan_lap));
            DevExpress.XtraCharts.CustomLegendItem customLegendItem2 = new DevExpress.XtraCharts.CustomLegendItem();
            DevExpress.XtraCharts.CustomLegendItem customLegendItem3 = new DevExpress.XtraCharts.CustomLegendItem();
            DevExpress.XtraCharts.Series series1 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.StackedBarSeriesLabel stackedBarSeriesLabel1 = new DevExpress.XtraCharts.StackedBarSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint1 = new DevExpress.XtraCharts.SeriesPoint(1D, new object[] {
            ((object)(60D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint2 = new DevExpress.XtraCharts.SeriesPoint(2D, new object[] {
            ((object)(5D))});
            DevExpress.XtraCharts.SideBySideStackedBarSeriesView sideBySideStackedBarSeriesView1 = new DevExpress.XtraCharts.SideBySideStackedBarSeriesView();
            DevExpress.XtraCharts.Series series2 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.StackedBarSeriesLabel stackedBarSeriesLabel2 = new DevExpress.XtraCharts.StackedBarSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint3 = new DevExpress.XtraCharts.SeriesPoint(1D, new object[] {
            ((object)(5D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint4 = new DevExpress.XtraCharts.SeriesPoint(2D, new object[] {
            ((object)(0D))});
            DevExpress.XtraCharts.SideBySideStackedBarSeriesView sideBySideStackedBarSeriesView2 = new DevExpress.XtraCharts.SideBySideStackedBarSeriesView();
            DevExpress.XtraCharts.Series series3 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.PointSeriesLabel pointSeriesLabel1 = new DevExpress.XtraCharts.PointSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint5 = new DevExpress.XtraCharts.SeriesPoint(1.3D, new object[] {
            ((object)(30D))});
            DevExpress.XtraCharts.PointSeriesView pointSeriesView1 = new DevExpress.XtraCharts.PointSeriesView();
            DevExpress.XtraCharts.Series series4 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.PointSeriesLabel pointSeriesLabel2 = new DevExpress.XtraCharts.PointSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint6 = new DevExpress.XtraCharts.SeriesPoint(1D, new object[] {
            ((object)(-2.5D))});
            DevExpress.XtraCharts.PointSeriesView pointSeriesView2 = new DevExpress.XtraCharts.PointSeriesView();
            DevExpress.XtraCharts.Series series5 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.PointSeriesLabel pointSeriesLabel3 = new DevExpress.XtraCharts.PointSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint7 = new DevExpress.XtraCharts.SeriesPoint(2D, new object[] {
            ((object)(-2.5D))});
            DevExpress.XtraCharts.PointSeriesView pointSeriesView3 = new DevExpress.XtraCharts.PointSeriesView();
            DevExpress.XtraCharts.SideBySideStackedBarSeriesView sideBySideStackedBarSeriesView3 = new DevExpress.XtraCharts.SideBySideStackedBarSeriesView();
            DevExpress.XtraCharts.ChartTitle chartTitle1 = new DevExpress.XtraCharts.ChartTitle();
            DevExpress.XtraCharts.XYDiagram xyDiagram2 = new DevExpress.XtraCharts.XYDiagram();
            DevExpress.XtraCharts.Series series6 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.StackedBarSeriesLabel stackedBarSeriesLabel3 = new DevExpress.XtraCharts.StackedBarSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint8 = new DevExpress.XtraCharts.SeriesPoint(1D, new object[] {
            ((object)(60D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint9 = new DevExpress.XtraCharts.SeriesPoint(2D, new object[] {
            ((object)(5D))});
            DevExpress.XtraCharts.SideBySideStackedBarSeriesView sideBySideStackedBarSeriesView4 = new DevExpress.XtraCharts.SideBySideStackedBarSeriesView();
            DevExpress.XtraCharts.Series series7 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.StackedBarSeriesLabel stackedBarSeriesLabel4 = new DevExpress.XtraCharts.StackedBarSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint10 = new DevExpress.XtraCharts.SeriesPoint(1D, new object[] {
            ((object)(5D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint11 = new DevExpress.XtraCharts.SeriesPoint(2D, new object[] {
            ((object)(2D))});
            DevExpress.XtraCharts.SideBySideStackedBarSeriesView sideBySideStackedBarSeriesView5 = new DevExpress.XtraCharts.SideBySideStackedBarSeriesView();
            DevExpress.XtraCharts.Series series8 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.PointSeriesLabel pointSeriesLabel4 = new DevExpress.XtraCharts.PointSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint12 = new DevExpress.XtraCharts.SeriesPoint(1.3D, new object[] {
            ((object)(40D))});
            DevExpress.XtraCharts.PointSeriesView pointSeriesView4 = new DevExpress.XtraCharts.PointSeriesView();
            DevExpress.XtraCharts.Series series9 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.PointSeriesLabel pointSeriesLabel5 = new DevExpress.XtraCharts.PointSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint13 = new DevExpress.XtraCharts.SeriesPoint(1D, new object[] {
            ((object)(-2.5D))});
            DevExpress.XtraCharts.PointSeriesView pointSeriesView5 = new DevExpress.XtraCharts.PointSeriesView();
            DevExpress.XtraCharts.Series series10 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.PointSeriesLabel pointSeriesLabel6 = new DevExpress.XtraCharts.PointSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint14 = new DevExpress.XtraCharts.SeriesPoint(2D, new object[] {
            ((object)(-2.5D))});
            DevExpress.XtraCharts.PointSeriesView pointSeriesView6 = new DevExpress.XtraCharts.PointSeriesView();
            DevExpress.XtraCharts.SideBySideStackedBarSeriesView sideBySideStackedBarSeriesView6 = new DevExpress.XtraCharts.SideBySideStackedBarSeriesView();
            DevExpress.XtraCharts.ChartTitle chartTitle2 = new DevExpress.XtraCharts.ChartTitle();
            DevExpress.XtraCharts.XYDiagram xyDiagram3 = new DevExpress.XtraCharts.XYDiagram();
            DevExpress.XtraCharts.Series series11 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.StackedBarSeriesLabel stackedBarSeriesLabel5 = new DevExpress.XtraCharts.StackedBarSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint15 = new DevExpress.XtraCharts.SeriesPoint(1D, new object[] {
            ((object)(60D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint16 = new DevExpress.XtraCharts.SeriesPoint(2D, new object[] {
            ((object)(5D))});
            DevExpress.XtraCharts.SideBySideStackedBarSeriesView sideBySideStackedBarSeriesView7 = new DevExpress.XtraCharts.SideBySideStackedBarSeriesView();
            DevExpress.XtraCharts.Series series12 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.StackedBarSeriesLabel stackedBarSeriesLabel6 = new DevExpress.XtraCharts.StackedBarSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint17 = new DevExpress.XtraCharts.SeriesPoint(1D, new object[] {
            ((object)(5D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint18 = new DevExpress.XtraCharts.SeriesPoint(2D, new object[] {
            ((object)(2D))});
            DevExpress.XtraCharts.SideBySideStackedBarSeriesView sideBySideStackedBarSeriesView8 = new DevExpress.XtraCharts.SideBySideStackedBarSeriesView();
            DevExpress.XtraCharts.Series series13 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.PointSeriesLabel pointSeriesLabel7 = new DevExpress.XtraCharts.PointSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint19 = new DevExpress.XtraCharts.SeriesPoint(1.3D, new object[] {
            ((object)(50D))});
            DevExpress.XtraCharts.PointSeriesView pointSeriesView7 = new DevExpress.XtraCharts.PointSeriesView();
            DevExpress.XtraCharts.Series series14 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.PointSeriesLabel pointSeriesLabel8 = new DevExpress.XtraCharts.PointSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint20 = new DevExpress.XtraCharts.SeriesPoint(1D, new object[] {
            ((object)(-2.5D))});
            DevExpress.XtraCharts.PointSeriesView pointSeriesView8 = new DevExpress.XtraCharts.PointSeriesView();
            DevExpress.XtraCharts.Series series15 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.PointSeriesLabel pointSeriesLabel9 = new DevExpress.XtraCharts.PointSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint21 = new DevExpress.XtraCharts.SeriesPoint(2D, new object[] {
            ((object)(-2.5D))});
            DevExpress.XtraCharts.PointSeriesView pointSeriesView9 = new DevExpress.XtraCharts.PointSeriesView();
            DevExpress.XtraCharts.SideBySideStackedBarSeriesView sideBySideStackedBarSeriesView9 = new DevExpress.XtraCharts.SideBySideStackedBarSeriesView();
            DevExpress.XtraCharts.ChartTitle chartTitle3 = new DevExpress.XtraCharts.ChartTitle();
            DevExpress.XtraCharts.XYDiagram xyDiagram4 = new DevExpress.XtraCharts.XYDiagram();
            DevExpress.XtraCharts.Series series16 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.StackedBarSeriesLabel stackedBarSeriesLabel7 = new DevExpress.XtraCharts.StackedBarSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint22 = new DevExpress.XtraCharts.SeriesPoint(1D, new object[] {
            ((object)(60D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint23 = new DevExpress.XtraCharts.SeriesPoint(2D, new object[] {
            ((object)(5D))});
            DevExpress.XtraCharts.SideBySideStackedBarSeriesView sideBySideStackedBarSeriesView10 = new DevExpress.XtraCharts.SideBySideStackedBarSeriesView();
            DevExpress.XtraCharts.Series series17 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.StackedBarSeriesLabel stackedBarSeriesLabel8 = new DevExpress.XtraCharts.StackedBarSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint24 = new DevExpress.XtraCharts.SeriesPoint(1D, new object[] {
            ((object)(5D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint25 = new DevExpress.XtraCharts.SeriesPoint(2D, new object[] {
            ((object)(1D))});
            DevExpress.XtraCharts.SideBySideStackedBarSeriesView sideBySideStackedBarSeriesView11 = new DevExpress.XtraCharts.SideBySideStackedBarSeriesView();
            DevExpress.XtraCharts.Series series18 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.PointSeriesLabel pointSeriesLabel10 = new DevExpress.XtraCharts.PointSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint26 = new DevExpress.XtraCharts.SeriesPoint(1.3D, new object[] {
            ((object)(50D))});
            DevExpress.XtraCharts.PointSeriesView pointSeriesView10 = new DevExpress.XtraCharts.PointSeriesView();
            DevExpress.XtraCharts.Series series19 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.PointSeriesLabel pointSeriesLabel11 = new DevExpress.XtraCharts.PointSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint27 = new DevExpress.XtraCharts.SeriesPoint(1D, new object[] {
            ((object)(-2.5D))});
            DevExpress.XtraCharts.PointSeriesView pointSeriesView11 = new DevExpress.XtraCharts.PointSeriesView();
            DevExpress.XtraCharts.Series series20 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.PointSeriesLabel pointSeriesLabel12 = new DevExpress.XtraCharts.PointSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint28 = new DevExpress.XtraCharts.SeriesPoint(2D, new object[] {
            ((object)(-2.5D))});
            DevExpress.XtraCharts.PointSeriesView pointSeriesView12 = new DevExpress.XtraCharts.PointSeriesView();
            DevExpress.XtraCharts.SideBySideStackedBarSeriesView sideBySideStackedBarSeriesView12 = new DevExpress.XtraCharts.SideBySideStackedBarSeriesView();
            DevExpress.XtraCharts.ChartTitle chartTitle4 = new DevExpress.XtraCharts.ChartTitle();
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.xrchart_04 = new DevExpress.XtraReports.UI.XRChart();
            this.xrchart_03 = new DevExpress.XtraReports.UI.XRChart();
            this.xrchart_02 = new DevExpress.XtraReports.UI.XRChart();
            this.xrchart_01 = new DevExpress.XtraReports.UI.XRChart();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            ((System.ComponentModel.ISupportInitialize)(this.xrchart_04)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(xyDiagram1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrchart_03)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(xyDiagram2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrchart_02)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(xyDiagram3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series12)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series13)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series14)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series15)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrchart_01)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(xyDiagram4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series16)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series17)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series18)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series19)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series20)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel12)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView12)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView12)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrchart_04,
            this.xrchart_03,
            this.xrchart_02,
            this.xrchart_01});
            this.Detail.HeightF = 307.2917F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrchart_04
            // 
            this.xrchart_04.BorderColor = System.Drawing.Color.Black;
            this.xrchart_04.Borders = DevExpress.XtraPrinting.BorderSide.None;
            xyDiagram1.AxisX.GridLines.Visible = true;
            xyDiagram1.AxisX.Label.EnableAntialiasing = DevExpress.Utils.DefaultBoolean.True;
            xyDiagram1.AxisX.Label.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            xyDiagram1.AxisX.Visibility = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram1.AxisX.VisibleInPanesSerializable = "-1";
            xyDiagram1.AxisY.Interlaced = true;
            xyDiagram1.AxisY.Visibility = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram1.AxisY.VisibleInPanesSerializable = "-1";
            xyDiagram1.AxisY.VisualRange.Auto = false;
            xyDiagram1.AxisY.VisualRange.MaxValueSerializable = "60";
            xyDiagram1.AxisY.VisualRange.MinValueSerializable = "0";
            xyDiagram1.AxisY.WholeRange.Auto = false;
            xyDiagram1.AxisY.WholeRange.MaxValueSerializable = "65";
            xyDiagram1.AxisY.WholeRange.MinValueSerializable = "0";
            xyDiagram1.DefaultPane.EnableAxisXScrolling = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram1.DefaultPane.EnableAxisXZooming = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram1.DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram1.DefaultPane.EnableAxisYZooming = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram1.LabelsResolveOverlappingMinIndent = 5;
            this.xrchart_04.Diagram = xyDiagram1;
            this.xrchart_04.Legend.AlignmentHorizontal = DevExpress.XtraCharts.LegendAlignmentHorizontal.Right;
            this.xrchart_04.Legend.Direction = DevExpress.XtraCharts.LegendDirection.BottomToTop;
            this.xrchart_04.Legend.Name = "Default Legend";
            this.xrchart_04.Legend.Title.Text = "Moi truong sinh hoa dinh danh";
            this.xrchart_04.Legend.Title.WordWrap = true;
            this.xrchart_04.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            legend1.AlignmentVertical = DevExpress.XtraCharts.LegendAlignmentVertical.Center;
            customLegendItem1.MarkerImage.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image")));
            customLegendItem1.Name = "Đạt";
            customLegendItem2.MarkerColor = System.Drawing.Color.DimGray;
            customLegendItem2.MarkerImage.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image1")));
            customLegendItem2.Name = "Không đạt";
            customLegendItem3.MarkerImage.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image2")));
            customLegendItem3.Name = "KQ đơn vị";
            legend1.CustomItems.AddRange(new DevExpress.XtraCharts.CustomLegendItem[] {
            customLegendItem1,
            customLegendItem2,
            customLegendItem3});
            legend1.FillStyle.Tag = "khâ";
            legend1.Name = "Legend1";
            legend1.Tag = "Khunga1";
            legend1.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(73)))), ((int)(((byte)(125)))));
            legend1.Title.Tag = "Khùng";
            legend1.Title.Text = "Đạt";
            legend1.Title.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            legend1.Visibility = DevExpress.Utils.DefaultBoolean.True;
            this.xrchart_04.Legends.AddRange(new DevExpress.XtraCharts.Legend[] {
            legend1});
            this.xrchart_04.LocationFloat = new DevExpress.Utils.PointFloat(509.3751F, 2.083365F);
            this.xrchart_04.Name = "xrchart_04";
            series1.CrosshairContentShowMode = DevExpress.XtraCharts.CrosshairContentShowMode.Legend;
            stackedBarSeriesLabel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            stackedBarSeriesLabel1.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            stackedBarSeriesLabel1.Indent = 50;
            stackedBarSeriesLabel1.LineVisibility = DevExpress.Utils.DefaultBoolean.True;
            stackedBarSeriesLabel1.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.Default;
            stackedBarSeriesLabel1.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            series1.Label = stackedBarSeriesLabel1;
            series1.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            series1.LegendName = "Default Legend";
            series1.LegendTextPattern = "AB";
            series1.Name = "value_dt";
            series1.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint1,
            seriesPoint2});
            series1.SeriesPointsSorting = DevExpress.XtraCharts.SortingMode.Ascending;
            sideBySideStackedBarSeriesView1.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
            sideBySideStackedBarSeriesView1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(36)))), ((int)(((byte)(62)))));
            sideBySideStackedBarSeriesView1.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Solid;
            sideBySideStackedBarSeriesView1.Transparency = ((byte)(20));
            series1.View = sideBySideStackedBarSeriesView1;
            stackedBarSeriesLabel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            stackedBarSeriesLabel2.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            stackedBarSeriesLabel2.Indent = 20;
            stackedBarSeriesLabel2.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.Default;
            stackedBarSeriesLabel2.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            series2.Label = stackedBarSeriesLabel2;
            series2.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            series2.LegendName = "Default Legend";
            series2.LegendTextPattern = "C1";
            series2.Name = "value_khong_dt";
            series2.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint3,
            seriesPoint4});
            sideBySideStackedBarSeriesView2.Border.Color = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            sideBySideStackedBarSeriesView2.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
            sideBySideStackedBarSeriesView2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            sideBySideStackedBarSeriesView2.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Solid;
            series2.View = sideBySideStackedBarSeriesView2;
            pointSeriesLabel1.Angle = 0;
            pointSeriesLabel1.Border.Color = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(73)))), ((int)(((byte)(125)))));
            pointSeriesLabel1.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            pointSeriesLabel1.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            pointSeriesLabel1.LineLength = 20;
            pointSeriesLabel1.LineVisibility = DevExpress.Utils.DefaultBoolean.True;
            pointSeriesLabel1.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.JustifyAroundPoint;
            pointSeriesLabel1.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            pointSeriesLabel1.TextPattern = "KQ đơn vị";
            series3.Label = pointSeriesLabel1;
            series3.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            series3.Name = "point_dv";
            series3.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint5});
            pointSeriesView1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(232)))), ((int)(((byte)(50)))));
            pointSeriesView1.PointMarkerOptions.Kind = DevExpress.XtraCharts.MarkerKind.Diamond;
            pointSeriesView1.PointMarkerOptions.Size = 14;
            series3.View = pointSeriesView1;
            pointSeriesLabel2.Angle = 90;
            pointSeriesLabel2.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            pointSeriesLabel2.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            pointSeriesLabel2.LineLength = 0;
            pointSeriesLabel2.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.JustifyAllAroundPoint;
            pointSeriesLabel2.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            pointSeriesLabel2.TextPattern = "AB";
            series4.Label = pointSeriesLabel2;
            series4.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            series4.Name = "Series 1";
            series4.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint6});
            series4.View = pointSeriesView2;
            pointSeriesLabel3.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            pointSeriesLabel3.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            pointSeriesLabel3.LineLength = 0;
            pointSeriesLabel3.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.JustifyAllAroundPoint;
            pointSeriesLabel3.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            pointSeriesLabel3.TextPattern = "C1";
            series5.Label = pointSeriesLabel3;
            series5.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            series5.Name = "Series 2";
            series5.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint7});
            pointSeriesView3.PointMarkerOptions.Size = 1;
            series5.View = pointSeriesView3;
            this.xrchart_04.SeriesSerializable = new DevExpress.XtraCharts.Series[] {
        series1,
        series2,
        series3,
        series4,
        series5};
            this.xrchart_04.SeriesTemplate.View = sideBySideStackedBarSeriesView3;
            this.xrchart_04.SizeF = new System.Drawing.SizeF(288.5416F, 305.2083F);
            chartTitle1.Dock = DevExpress.XtraCharts.ChartTitleDockStyle.Bottom;
            chartTitle1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartTitle1.Text = "MT SH Định Danh + KIT IDV NK IDS 14 GNR";
            chartTitle1.Visibility = DevExpress.Utils.DefaultBoolean.True;
            chartTitle1.WordWrap = true;
            this.xrchart_04.Titles.AddRange(new DevExpress.XtraCharts.ChartTitle[] {
            chartTitle1});
            // 
            // xrchart_03
            // 
            this.xrchart_03.BorderColor = System.Drawing.Color.Black;
            this.xrchart_03.Borders = DevExpress.XtraPrinting.BorderSide.None;
            xyDiagram2.AxisX.GridLines.Visible = true;
            xyDiagram2.AxisX.Label.EnableAntialiasing = DevExpress.Utils.DefaultBoolean.True;
            xyDiagram2.AxisX.Label.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            xyDiagram2.AxisX.Visibility = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram2.AxisX.VisibleInPanesSerializable = "-1";
            xyDiagram2.AxisY.Interlaced = true;
            xyDiagram2.AxisY.Visibility = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram2.AxisY.VisibleInPanesSerializable = "-1";
            xyDiagram2.AxisY.VisualRange.Auto = false;
            xyDiagram2.AxisY.VisualRange.MaxValueSerializable = "60";
            xyDiagram2.AxisY.VisualRange.MinValueSerializable = "0";
            xyDiagram2.AxisY.WholeRange.Auto = false;
            xyDiagram2.AxisY.WholeRange.MaxValueSerializable = "65";
            xyDiagram2.AxisY.WholeRange.MinValueSerializable = "0";
            xyDiagram2.DefaultPane.EnableAxisXScrolling = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram2.DefaultPane.EnableAxisXZooming = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram2.DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram2.DefaultPane.EnableAxisYZooming = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram2.LabelsResolveOverlappingMinIndent = 5;
            this.xrchart_03.Diagram = xyDiagram2;
            this.xrchart_03.Legend.AlignmentHorizontal = DevExpress.XtraCharts.LegendAlignmentHorizontal.Center;
            this.xrchart_03.Legend.AlignmentVertical = DevExpress.XtraCharts.LegendAlignmentVertical.Center;
            this.xrchart_03.Legend.Direction = DevExpress.XtraCharts.LegendDirection.BottomToTop;
            this.xrchart_03.Legend.Name = "Default Legend";
            this.xrchart_03.Legend.Title.Text = "Moi truong sinh hoa dinh danh";
            this.xrchart_03.Legend.Title.Visible = true;
            this.xrchart_03.Legend.Title.WordWrap = true;
            this.xrchart_03.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            this.xrchart_03.LocationFloat = new DevExpress.Utils.PointFloat(339.5834F, 2.083365F);
            this.xrchart_03.Name = "xrchart_03";
            series6.CrosshairContentShowMode = DevExpress.XtraCharts.CrosshairContentShowMode.Legend;
            stackedBarSeriesLabel3.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            stackedBarSeriesLabel3.Indent = 50;
            stackedBarSeriesLabel3.LineVisibility = DevExpress.Utils.DefaultBoolean.True;
            stackedBarSeriesLabel3.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.Default;
            stackedBarSeriesLabel3.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            series6.Label = stackedBarSeriesLabel3;
            series6.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            series6.LegendName = "Default Legend";
            series6.LegendTextPattern = "AB";
            series6.Name = "value_dt";
            series6.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint8,
            seriesPoint9});
            series6.SeriesPointsSorting = DevExpress.XtraCharts.SortingMode.Ascending;
            sideBySideStackedBarSeriesView4.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
            sideBySideStackedBarSeriesView4.Color = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(36)))), ((int)(((byte)(62)))));
            sideBySideStackedBarSeriesView4.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Solid;
            sideBySideStackedBarSeriesView4.Transparency = ((byte)(20));
            series6.View = sideBySideStackedBarSeriesView4;
            stackedBarSeriesLabel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            stackedBarSeriesLabel4.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            stackedBarSeriesLabel4.Indent = 20;
            stackedBarSeriesLabel4.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.Default;
            stackedBarSeriesLabel4.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            series7.Label = stackedBarSeriesLabel4;
            series7.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            series7.LegendName = "Default Legend";
            series7.LegendTextPattern = "C1";
            series7.Name = "value_khong_dt";
            series7.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint10,
            seriesPoint11});
            sideBySideStackedBarSeriesView5.Border.Color = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            sideBySideStackedBarSeriesView5.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
            sideBySideStackedBarSeriesView5.Color = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            sideBySideStackedBarSeriesView5.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Solid;
            series7.View = sideBySideStackedBarSeriesView5;
            pointSeriesLabel4.Angle = 0;
            pointSeriesLabel4.Border.Color = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(73)))), ((int)(((byte)(125)))));
            pointSeriesLabel4.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            pointSeriesLabel4.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            pointSeriesLabel4.LineLength = 20;
            pointSeriesLabel4.LineVisibility = DevExpress.Utils.DefaultBoolean.True;
            pointSeriesLabel4.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.JustifyAroundPoint;
            pointSeriesLabel4.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            pointSeriesLabel4.TextPattern = "KQ đơn vị";
            series8.Label = pointSeriesLabel4;
            series8.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            series8.Name = "point_dv";
            series8.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint12});
            pointSeriesView4.Color = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(232)))), ((int)(((byte)(50)))));
            pointSeriesView4.PointMarkerOptions.Kind = DevExpress.XtraCharts.MarkerKind.Diamond;
            pointSeriesView4.PointMarkerOptions.Size = 14;
            series8.View = pointSeriesView4;
            pointSeriesLabel5.Angle = 90;
            pointSeriesLabel5.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            pointSeriesLabel5.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            pointSeriesLabel5.LineLength = 0;
            pointSeriesLabel5.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.JustifyAllAroundPoint;
            pointSeriesLabel5.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            pointSeriesLabel5.TextPattern = "AB";
            series9.Label = pointSeriesLabel5;
            series9.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            series9.Name = "Series 1";
            series9.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint13});
            series9.View = pointSeriesView5;
            pointSeriesLabel6.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            pointSeriesLabel6.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            pointSeriesLabel6.LineLength = 0;
            pointSeriesLabel6.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.JustifyAllAroundPoint;
            pointSeriesLabel6.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            pointSeriesLabel6.TextPattern = "C1";
            series10.Label = pointSeriesLabel6;
            series10.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            series10.Name = "Series 2";
            series10.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint14});
            pointSeriesView6.PointMarkerOptions.Kind = DevExpress.XtraCharts.MarkerKind.InvertedTriangle;
            pointSeriesView6.PointMarkerOptions.Size = 10;
            series10.View = pointSeriesView6;
            this.xrchart_03.SeriesSerializable = new DevExpress.XtraCharts.Series[] {
        series6,
        series7,
        series8,
        series9,
        series10};
            this.xrchart_03.SeriesTemplate.View = sideBySideStackedBarSeriesView6;
            this.xrchart_03.SizeF = new System.Drawing.SizeF(169.7917F, 305.2083F);
            chartTitle2.Dock = DevExpress.XtraCharts.ChartTitleDockStyle.Bottom;
            chartTitle2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartTitle2.Text = "Hệ thống định danh tự động, PCR";
            chartTitle2.Visibility = DevExpress.Utils.DefaultBoolean.True;
            chartTitle2.WordWrap = true;
            this.xrchart_03.Titles.AddRange(new DevExpress.XtraCharts.ChartTitle[] {
            chartTitle2});
            // 
            // xrchart_02
            // 
            this.xrchart_02.BorderColor = System.Drawing.Color.Black;
            this.xrchart_02.Borders = DevExpress.XtraPrinting.BorderSide.None;
            xyDiagram3.AxisX.GridLines.Visible = true;
            xyDiagram3.AxisX.Label.EnableAntialiasing = DevExpress.Utils.DefaultBoolean.True;
            xyDiagram3.AxisX.Label.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            xyDiagram3.AxisX.Visibility = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram3.AxisX.VisibleInPanesSerializable = "-1";
            xyDiagram3.AxisY.Interlaced = true;
            xyDiagram3.AxisY.Visibility = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram3.AxisY.VisibleInPanesSerializable = "-1";
            xyDiagram3.AxisY.VisualRange.Auto = false;
            xyDiagram3.AxisY.VisualRange.MaxValueSerializable = "60";
            xyDiagram3.AxisY.VisualRange.MinValueSerializable = "0";
            xyDiagram3.AxisY.WholeRange.Auto = false;
            xyDiagram3.AxisY.WholeRange.MaxValueSerializable = "65";
            xyDiagram3.AxisY.WholeRange.MinValueSerializable = "0";
            xyDiagram3.DefaultPane.EnableAxisXScrolling = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram3.DefaultPane.EnableAxisXZooming = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram3.DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram3.DefaultPane.EnableAxisYZooming = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram3.LabelsResolveOverlappingMinIndent = 0;
            this.xrchart_02.Diagram = xyDiagram3;
            this.xrchart_02.Legend.AlignmentHorizontal = DevExpress.XtraCharts.LegendAlignmentHorizontal.Center;
            this.xrchart_02.Legend.AlignmentVertical = DevExpress.XtraCharts.LegendAlignmentVertical.Center;
            this.xrchart_02.Legend.Direction = DevExpress.XtraCharts.LegendDirection.BottomToTop;
            this.xrchart_02.Legend.Name = "Default Legend";
            this.xrchart_02.Legend.Title.Text = "Moi truong sinh hoa dinh danh";
            this.xrchart_02.Legend.Title.Visible = true;
            this.xrchart_02.Legend.Title.WordWrap = true;
            this.xrchart_02.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            this.xrchart_02.LocationFloat = new DevExpress.Utils.PointFloat(169.7917F, 2.083365F);
            this.xrchart_02.Name = "xrchart_02";
            series11.CrosshairContentShowMode = DevExpress.XtraCharts.CrosshairContentShowMode.Legend;
            stackedBarSeriesLabel5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            stackedBarSeriesLabel5.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            stackedBarSeriesLabel5.Indent = 1;
            stackedBarSeriesLabel5.LineVisibility = DevExpress.Utils.DefaultBoolean.True;
            stackedBarSeriesLabel5.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.Default;
            stackedBarSeriesLabel5.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            series11.Label = stackedBarSeriesLabel5;
            series11.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            series11.LegendName = "Default Legend";
            series11.LegendTextPattern = "AB";
            series11.Name = "value_dt";
            series11.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint15,
            seriesPoint16});
            series11.SeriesPointsSorting = DevExpress.XtraCharts.SortingMode.Ascending;
            sideBySideStackedBarSeriesView7.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
            sideBySideStackedBarSeriesView7.Color = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(36)))), ((int)(((byte)(62)))));
            sideBySideStackedBarSeriesView7.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Solid;
            sideBySideStackedBarSeriesView7.Transparency = ((byte)(20));
            series11.View = sideBySideStackedBarSeriesView7;
            stackedBarSeriesLabel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            stackedBarSeriesLabel6.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            stackedBarSeriesLabel6.Indent = 20;
            stackedBarSeriesLabel6.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.Default;
            stackedBarSeriesLabel6.Shadow.Color = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            stackedBarSeriesLabel6.Shadow.Size = 1;
            stackedBarSeriesLabel6.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            series12.Label = stackedBarSeriesLabel6;
            series12.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            series12.LegendName = "Default Legend";
            series12.LegendTextPattern = "C1";
            series12.Name = "value_khong_dt";
            series12.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint17,
            seriesPoint18});
            sideBySideStackedBarSeriesView8.Border.Color = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            sideBySideStackedBarSeriesView8.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
            sideBySideStackedBarSeriesView8.Color = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            sideBySideStackedBarSeriesView8.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Solid;
            series12.View = sideBySideStackedBarSeriesView8;
            pointSeriesLabel7.Angle = 0;
            pointSeriesLabel7.Border.Color = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(73)))), ((int)(((byte)(125)))));
            pointSeriesLabel7.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            pointSeriesLabel7.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            pointSeriesLabel7.LineLength = 20;
            pointSeriesLabel7.LineVisibility = DevExpress.Utils.DefaultBoolean.False;
            pointSeriesLabel7.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.JustifyAroundPoint;
            pointSeriesLabel7.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            series13.Label = pointSeriesLabel7;
            series13.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            series13.Name = "point_dv";
            series13.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint19});
            pointSeriesView7.Color = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(232)))), ((int)(((byte)(63)))));
            pointSeriesView7.PointMarkerOptions.Kind = DevExpress.XtraCharts.MarkerKind.Diamond;
            pointSeriesView7.PointMarkerOptions.Size = 14;
            series13.View = pointSeriesView7;
            pointSeriesLabel8.Angle = 90;
            pointSeriesLabel8.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            pointSeriesLabel8.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            pointSeriesLabel8.LineLength = 0;
            pointSeriesLabel8.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.JustifyAllAroundPoint;
            pointSeriesLabel8.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            pointSeriesLabel8.TextPattern = "AB";
            series14.Label = pointSeriesLabel8;
            series14.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            series14.Name = "Series 1";
            series14.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint20});
            series14.View = pointSeriesView8;
            pointSeriesLabel9.Angle = 90;
            pointSeriesLabel9.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            pointSeriesLabel9.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            pointSeriesLabel9.LineLength = 0;
            pointSeriesLabel9.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.JustifyAllAroundPoint;
            pointSeriesLabel9.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            pointSeriesLabel9.TextPattern = "C1";
            series15.Label = pointSeriesLabel9;
            series15.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            series15.Name = "Series 2";
            series15.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint21});
            pointSeriesView9.PointMarkerOptions.Kind = DevExpress.XtraCharts.MarkerKind.InvertedTriangle;
            pointSeriesView9.PointMarkerOptions.Size = 1;
            series15.View = pointSeriesView9;
            this.xrchart_02.SeriesSerializable = new DevExpress.XtraCharts.Series[] {
        series11,
        series12,
        series13,
        series14,
        series15};
            this.xrchart_02.SeriesTemplate.View = sideBySideStackedBarSeriesView9;
            this.xrchart_02.SizeF = new System.Drawing.SizeF(169.7917F, 305.2083F);
            chartTitle3.Dock = DevExpress.XtraCharts.ChartTitleDockStyle.Bottom;
            chartTitle3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartTitle3.Text = "MT SHóa định danh + KIT API";
            chartTitle3.Visibility = DevExpress.Utils.DefaultBoolean.True;
            chartTitle3.WordWrap = true;
            this.xrchart_02.Titles.AddRange(new DevExpress.XtraCharts.ChartTitle[] {
            chartTitle3});
            // 
            // xrchart_01
            // 
            this.xrchart_01.BorderColor = System.Drawing.Color.Black;
            this.xrchart_01.Borders = DevExpress.XtraPrinting.BorderSide.None;
            xyDiagram4.AxisX.GridLines.Visible = true;
            xyDiagram4.AxisX.Label.EnableAntialiasing = DevExpress.Utils.DefaultBoolean.True;
            xyDiagram4.AxisX.Label.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            xyDiagram4.AxisX.Visibility = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram4.AxisX.VisibleInPanesSerializable = "-1";
            xyDiagram4.AxisY.Interlaced = true;
            xyDiagram4.AxisY.Visibility = DevExpress.Utils.DefaultBoolean.True;
            xyDiagram4.AxisY.VisibleInPanesSerializable = "-1";
            xyDiagram4.AxisY.VisualRange.Auto = false;
            xyDiagram4.AxisY.VisualRange.MaxValueSerializable = "60";
            xyDiagram4.AxisY.VisualRange.MinValueSerializable = "0";
            xyDiagram4.AxisY.WholeRange.Auto = false;
            xyDiagram4.AxisY.WholeRange.MaxValueSerializable = "65";
            xyDiagram4.AxisY.WholeRange.MinValueSerializable = "0";
            xyDiagram4.DefaultPane.EnableAxisXScrolling = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram4.DefaultPane.EnableAxisXZooming = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram4.DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram4.DefaultPane.EnableAxisYZooming = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram4.LabelsResolveOverlappingMinIndent = 0;
            this.xrchart_01.Diagram = xyDiagram4;
            this.xrchart_01.Legend.AlignmentHorizontal = DevExpress.XtraCharts.LegendAlignmentHorizontal.Center;
            this.xrchart_01.Legend.AlignmentVertical = DevExpress.XtraCharts.LegendAlignmentVertical.Center;
            this.xrchart_01.Legend.Direction = DevExpress.XtraCharts.LegendDirection.BottomToTop;
            this.xrchart_01.Legend.Name = "Default Legend";
            this.xrchart_01.Legend.Title.Text = "Moi truong sinh hoa dinh danh";
            this.xrchart_01.Legend.Title.Visible = true;
            this.xrchart_01.Legend.Title.WordWrap = true;
            this.xrchart_01.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            this.xrchart_01.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrchart_01.Name = "xrchart_01";
            series16.CrosshairContentShowMode = DevExpress.XtraCharts.CrosshairContentShowMode.Legend;
            stackedBarSeriesLabel7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            stackedBarSeriesLabel7.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            stackedBarSeriesLabel7.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            stackedBarSeriesLabel7.Indent = 50;
            stackedBarSeriesLabel7.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.Default;
            stackedBarSeriesLabel7.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            series16.Label = stackedBarSeriesLabel7;
            series16.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            series16.LegendName = "Default Legend";
            series16.LegendTextPattern = "AB";
            series16.Name = "value_dt";
            series16.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint22,
            seriesPoint23});
            series16.SeriesPointsSorting = DevExpress.XtraCharts.SortingMode.Ascending;
            sideBySideStackedBarSeriesView10.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
            sideBySideStackedBarSeriesView10.Color = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(36)))), ((int)(((byte)(62)))));
            sideBySideStackedBarSeriesView10.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Solid;
            sideBySideStackedBarSeriesView10.Transparency = ((byte)(20));
            series16.View = sideBySideStackedBarSeriesView10;
            stackedBarSeriesLabel8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            stackedBarSeriesLabel8.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            stackedBarSeriesLabel8.Indent = 20;
            stackedBarSeriesLabel8.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.Default;
            stackedBarSeriesLabel8.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            series17.Label = stackedBarSeriesLabel8;
            series17.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            series17.LegendName = "Default Legend";
            series17.LegendTextPattern = "C1";
            series17.Name = "value_khong_dt";
            series17.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint24,
            seriesPoint25});
            sideBySideStackedBarSeriesView11.Border.Color = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            sideBySideStackedBarSeriesView11.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
            sideBySideStackedBarSeriesView11.Color = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            sideBySideStackedBarSeriesView11.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Solid;
            series17.View = sideBySideStackedBarSeriesView11;
            pointSeriesLabel10.Angle = 0;
            pointSeriesLabel10.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            pointSeriesLabel10.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Empty;
            pointSeriesLabel10.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            pointSeriesLabel10.LineLength = 20;
            pointSeriesLabel10.LineVisibility = DevExpress.Utils.DefaultBoolean.True;
            pointSeriesLabel10.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.JustifyAroundPoint;
            pointSeriesLabel10.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            pointSeriesLabel10.TextPattern = "KQ đơn vị";
            series18.Label = pointSeriesLabel10;
            series18.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            series18.Name = "point_dv";
            series18.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint26});
            pointSeriesView10.Color = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(232)))), ((int)(((byte)(63)))));
            pointSeriesView10.PointMarkerOptions.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(208)))), ((int)(((byte)(80)))));
            pointSeriesView10.PointMarkerOptions.Kind = DevExpress.XtraCharts.MarkerKind.Diamond;
            pointSeriesView10.PointMarkerOptions.Size = 14;
            series18.View = pointSeriesView10;
            pointSeriesLabel11.Angle = 90;
            pointSeriesLabel11.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            pointSeriesLabel11.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            pointSeriesLabel11.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            pointSeriesLabel11.LineLength = 0;
            pointSeriesLabel11.LineVisibility = DevExpress.Utils.DefaultBoolean.False;
            pointSeriesLabel11.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.JustifyAllAroundPoint;
            pointSeriesLabel11.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            pointSeriesLabel11.TextPattern = "AB";
            series19.Label = pointSeriesLabel11;
            series19.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            series19.Name = "lable_ab";
            series19.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint27});
            pointSeriesView11.PointMarkerOptions.Kind = DevExpress.XtraCharts.MarkerKind.InvertedTriangle;
            pointSeriesView11.PointMarkerOptions.Size = 1;
            series19.View = pointSeriesView11;
            pointSeriesLabel12.Angle = 90;
            pointSeriesLabel12.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            pointSeriesLabel12.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            pointSeriesLabel12.LineLength = 0;
            pointSeriesLabel12.LineVisibility = DevExpress.Utils.DefaultBoolean.False;
            pointSeriesLabel12.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.JustifyAllAroundPoint;
            pointSeriesLabel12.TextPattern = "C1";
            series20.Label = pointSeriesLabel12;
            series20.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            series20.Name = "lable_c";
            series20.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint28});
            pointSeriesView12.Color = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            pointSeriesView12.PointMarkerOptions.Kind = DevExpress.XtraCharts.MarkerKind.InvertedTriangle;
            pointSeriesView12.PointMarkerOptions.Size = 1;
            series20.View = pointSeriesView12;
            this.xrchart_01.SeriesSerializable = new DevExpress.XtraCharts.Series[] {
        series16,
        series17,
        series18,
        series19,
        series20};
            this.xrchart_01.SeriesTemplate.View = sideBySideStackedBarSeriesView12;
            this.xrchart_01.SizeF = new System.Drawing.SizeF(169.7917F, 305.2083F);
            chartTitle4.Dock = DevExpress.XtraCharts.ChartTitleDockStyle.Bottom;
            chartTitle4.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartTitle4.Text = "Môi trường sinh hóa định danh";
            chartTitle4.Visibility = DevExpress.Utils.DefaultBoolean.True;
            chartTitle4.WordWrap = true;
            this.xrchart_01.Titles.AddRange(new DevExpress.XtraCharts.ChartTitle[] {
            chartTitle4});
            // 
            // TopMargin
            // 
            this.TopMargin.HeightF = 0F;
            this.TopMargin.Name = "TopMargin";
            this.TopMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // BottomMargin
            // 
            this.BottomMargin.HeightF = 1F;
            this.BottomMargin.Name = "BottomMargin";
            this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // bar_char_dinh_danh_phan_lap
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin});
            this.Margins = new System.Drawing.Printing.Margins(0, 39, 0, 1);
            this.Version = "18.1";
            ((System.ComponentModel.ISupportInitialize)(xyDiagram1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrchart_04)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(xyDiagram2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrchart_03)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(xyDiagram3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series12)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series13)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series14)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series15)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrchart_02)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(xyDiagram4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series16)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series17)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series18)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series19)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesLabel12)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView12)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series20)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView12)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrchart_01)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

    }

    #endregion
}

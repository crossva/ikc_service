using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

/// <summary>
/// Summary description for bar_char_vi_sinh_tong_ket
/// </summary>
public class bar_char_vi_sinh_tong_ket : DevExpress.XtraReports.UI.XtraReport
{
    private DevExpress.XtraReports.UI.DetailBand Detail;
    private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
    private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
    private XRChart xrchart_01;
    private XRChart xrChart_04;
    private XRChart xrChart_03;
    private XRChart xrChart_02;
    private XRChart xrChart_05;
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    public bar_char_vi_sinh_tong_ket()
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
            DevExpress.XtraCharts.Series series1 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.StackedBarSeriesLabel stackedBarSeriesLabel1 = new DevExpress.XtraCharts.StackedBarSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint1 = new DevExpress.XtraCharts.SeriesPoint("Đợt 1", new object[] {
            ((object)(4D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint2 = new DevExpress.XtraCharts.SeriesPoint("Đợt 2", new object[] {
            ((object)(3D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint3 = new DevExpress.XtraCharts.SeriesPoint("Đợt 3", new object[] {
            ((object)(2D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint4 = new DevExpress.XtraCharts.SeriesPoint("Đợt 4", new object[] {
            ((object)(3D))});
            DevExpress.XtraCharts.SideBySideStackedBarSeriesView sideBySideStackedBarSeriesView1 = new DevExpress.XtraCharts.SideBySideStackedBarSeriesView();
            DevExpress.XtraCharts.SideBySideStackedBarSeriesView sideBySideStackedBarSeriesView2 = new DevExpress.XtraCharts.SideBySideStackedBarSeriesView();
            DevExpress.XtraCharts.ChartTitle chartTitle1 = new DevExpress.XtraCharts.ChartTitle();
            DevExpress.XtraCharts.XYDiagram xyDiagram2 = new DevExpress.XtraCharts.XYDiagram();
            DevExpress.XtraCharts.Series series2 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.StackedBarSeriesLabel stackedBarSeriesLabel2 = new DevExpress.XtraCharts.StackedBarSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint5 = new DevExpress.XtraCharts.SeriesPoint("Đợt 1", new object[] {
            ((object)(4D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint6 = new DevExpress.XtraCharts.SeriesPoint("Đợt 2", new object[] {
            ((object)(3D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint7 = new DevExpress.XtraCharts.SeriesPoint("Đợt 3", new object[] {
            ((object)(2D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint8 = new DevExpress.XtraCharts.SeriesPoint("Đợt 4", new object[] {
            ((object)(3D))});
            DevExpress.XtraCharts.SideBySideStackedBarSeriesView sideBySideStackedBarSeriesView3 = new DevExpress.XtraCharts.SideBySideStackedBarSeriesView();
            DevExpress.XtraCharts.SideBySideStackedBarSeriesView sideBySideStackedBarSeriesView4 = new DevExpress.XtraCharts.SideBySideStackedBarSeriesView();
            DevExpress.XtraCharts.ChartTitle chartTitle2 = new DevExpress.XtraCharts.ChartTitle();
            DevExpress.XtraCharts.XYDiagram xyDiagram3 = new DevExpress.XtraCharts.XYDiagram();
            DevExpress.XtraCharts.Series series3 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.StackedBarSeriesLabel stackedBarSeriesLabel3 = new DevExpress.XtraCharts.StackedBarSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint9 = new DevExpress.XtraCharts.SeriesPoint("Đợt 1", new object[] {
            ((object)(4D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint10 = new DevExpress.XtraCharts.SeriesPoint("Đợt 2", new object[] {
            ((object)(3D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint11 = new DevExpress.XtraCharts.SeriesPoint("Đợt 3", new object[] {
            ((object)(2D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint12 = new DevExpress.XtraCharts.SeriesPoint("Đợt 4", new object[] {
            ((object)(3D))});
            DevExpress.XtraCharts.SideBySideStackedBarSeriesView sideBySideStackedBarSeriesView5 = new DevExpress.XtraCharts.SideBySideStackedBarSeriesView();
            DevExpress.XtraCharts.SideBySideStackedBarSeriesView sideBySideStackedBarSeriesView6 = new DevExpress.XtraCharts.SideBySideStackedBarSeriesView();
            DevExpress.XtraCharts.ChartTitle chartTitle3 = new DevExpress.XtraCharts.ChartTitle();
            DevExpress.XtraCharts.XYDiagram xyDiagram4 = new DevExpress.XtraCharts.XYDiagram();
            DevExpress.XtraCharts.Series series4 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.StackedBarSeriesLabel stackedBarSeriesLabel4 = new DevExpress.XtraCharts.StackedBarSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint13 = new DevExpress.XtraCharts.SeriesPoint("Đợt 1", new object[] {
            ((object)(4D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint14 = new DevExpress.XtraCharts.SeriesPoint("Đợt 2", new object[] {
            ((object)(3D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint15 = new DevExpress.XtraCharts.SeriesPoint("Đợt 3", new object[] {
            ((object)(2D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint16 = new DevExpress.XtraCharts.SeriesPoint("Đợt 4", new object[] {
            ((object)(3D))});
            DevExpress.XtraCharts.SideBySideStackedBarSeriesView sideBySideStackedBarSeriesView7 = new DevExpress.XtraCharts.SideBySideStackedBarSeriesView();
            DevExpress.XtraCharts.SideBySideStackedBarSeriesView sideBySideStackedBarSeriesView8 = new DevExpress.XtraCharts.SideBySideStackedBarSeriesView();
            DevExpress.XtraCharts.ChartTitle chartTitle4 = new DevExpress.XtraCharts.ChartTitle();
            DevExpress.XtraCharts.XYDiagram xyDiagram5 = new DevExpress.XtraCharts.XYDiagram();
            DevExpress.XtraCharts.Series series5 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.StackedBarSeriesLabel stackedBarSeriesLabel5 = new DevExpress.XtraCharts.StackedBarSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint17 = new DevExpress.XtraCharts.SeriesPoint("Đợt 1", new object[] {
            ((object)(4D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint18 = new DevExpress.XtraCharts.SeriesPoint("Đợt 2", new object[] {
            ((object)(3D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint19 = new DevExpress.XtraCharts.SeriesPoint("Đợt 3", new object[] {
            ((object)(2D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint20 = new DevExpress.XtraCharts.SeriesPoint("Đợt 4", new object[] {
            ((object)(3D))});
            DevExpress.XtraCharts.SideBySideStackedBarSeriesView sideBySideStackedBarSeriesView9 = new DevExpress.XtraCharts.SideBySideStackedBarSeriesView();
            DevExpress.XtraCharts.SideBySideStackedBarSeriesView sideBySideStackedBarSeriesView10 = new DevExpress.XtraCharts.SideBySideStackedBarSeriesView();
            DevExpress.XtraCharts.ChartTitle chartTitle5 = new DevExpress.XtraCharts.ChartTitle();
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.xrChart_05 = new DevExpress.XtraReports.UI.XRChart();
            this.xrChart_04 = new DevExpress.XtraReports.UI.XRChart();
            this.xrChart_03 = new DevExpress.XtraReports.UI.XRChart();
            this.xrChart_02 = new DevExpress.XtraReports.UI.XRChart();
            this.xrchart_01 = new DevExpress.XtraReports.UI.XRChart();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            ((System.ComponentModel.ISupportInitialize)(this.xrChart_05)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(xyDiagram1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrChart_04)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(xyDiagram2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrChart_03)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(xyDiagram3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrChart_02)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(xyDiagram4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrchart_01)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(xyDiagram5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrChart_05,
            this.xrChart_04,
            this.xrChart_03,
            this.xrChart_02,
            this.xrchart_01});
            this.Detail.HeightF = 307.2917F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrChart_05
            // 
            this.xrChart_05.BorderColor = System.Drawing.Color.Black;
            this.xrChart_05.Borders = DevExpress.XtraPrinting.BorderSide.None;
            xyDiagram1.AxisX.Label.Angle = 45;
            xyDiagram1.AxisX.Label.EnableAntialiasing = DevExpress.Utils.DefaultBoolean.True;
            xyDiagram1.AxisX.Label.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            xyDiagram1.AxisX.QualitativeScaleOptions.AutoGrid = false;
            xyDiagram1.AxisX.Tickmarks.MinorVisible = false;
            xyDiagram1.AxisX.Visibility = DevExpress.Utils.DefaultBoolean.True;
            xyDiagram1.AxisX.VisibleInPanesSerializable = "-1";
            xyDiagram1.AxisY.Interlaced = true;
            xyDiagram1.AxisY.Tickmarks.MinorVisible = false;
            xyDiagram1.AxisY.Visibility = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram1.AxisY.VisibleInPanesSerializable = "-1";
            xyDiagram1.AxisY.VisualRange.Auto = false;
            xyDiagram1.AxisY.VisualRange.MaxValueSerializable = "4";
            xyDiagram1.AxisY.VisualRange.MinValueSerializable = "0";
            xyDiagram1.AxisY.WholeRange.Auto = false;
            xyDiagram1.AxisY.WholeRange.MaxValueSerializable = "4.3";
            xyDiagram1.AxisY.WholeRange.MinValueSerializable = "0";
            xyDiagram1.DefaultPane.EnableAxisXScrolling = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram1.DefaultPane.EnableAxisXZooming = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram1.DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram1.DefaultPane.EnableAxisYZooming = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram1.LabelsResolveOverlappingMinIndent = 0;
            this.xrChart_05.Diagram = xyDiagram1;
            this.xrChart_05.Legend.AlignmentHorizontal = DevExpress.XtraCharts.LegendAlignmentHorizontal.Center;
            this.xrChart_05.Legend.AlignmentVertical = DevExpress.XtraCharts.LegendAlignmentVertical.Center;
            this.xrChart_05.Legend.Direction = DevExpress.XtraCharts.LegendDirection.BottomToTop;
            this.xrChart_05.Legend.Name = "Default Legend";
            this.xrChart_05.Legend.Title.Text = "Moi truong sinh hoa dinh danh";
            this.xrChart_05.Legend.Title.Visible = true;
            this.xrChart_05.Legend.Title.WordWrap = true;
            this.xrChart_05.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            this.xrChart_05.LocationFloat = new DevExpress.Utils.PointFloat(673F, 0F);
            this.xrChart_05.Name = "xrChart_05";
            series1.CrosshairContentShowMode = DevExpress.XtraCharts.CrosshairContentShowMode.Legend;
            stackedBarSeriesLabel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            stackedBarSeriesLabel1.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            stackedBarSeriesLabel1.Indent = 1;
            stackedBarSeriesLabel1.LineVisibility = DevExpress.Utils.DefaultBoolean.True;
            stackedBarSeriesLabel1.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.Default;
            stackedBarSeriesLabel1.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            series1.Label = stackedBarSeriesLabel1;
            series1.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            series1.LegendName = "Default Legend";
            series1.LegendTextPattern = "AB";
            series1.Name = "value_point";
            series1.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint1,
            seriesPoint2,
            seriesPoint3,
            seriesPoint4});
            series1.SeriesPointsSorting = DevExpress.XtraCharts.SortingMode.Ascending;
            sideBySideStackedBarSeriesView1.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
            sideBySideStackedBarSeriesView1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(36)))), ((int)(((byte)(62)))));
            sideBySideStackedBarSeriesView1.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Gradient;
            sideBySideStackedBarSeriesView1.Transparency = ((byte)(20));
            series1.View = sideBySideStackedBarSeriesView1;
            this.xrChart_05.SeriesSerializable = new DevExpress.XtraCharts.Series[] {
        series1};
            this.xrChart_05.SeriesTemplate.View = sideBySideStackedBarSeriesView2;
            this.xrChart_05.SizeF = new System.Drawing.SizeF(160F, 307.2917F);
            chartTitle1.Dock = DevExpress.XtraCharts.ChartTitleDockStyle.Bottom;
            chartTitle1.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartTitle1.Text = "Định danh mẫu 3";
            chartTitle1.Visibility = DevExpress.Utils.DefaultBoolean.True;
            chartTitle1.WordWrap = true;
            this.xrChart_05.Titles.AddRange(new DevExpress.XtraCharts.ChartTitle[] {
            chartTitle1});
            // 
            // xrChart_04
            // 
            this.xrChart_04.BorderColor = System.Drawing.Color.Black;
            this.xrChart_04.Borders = DevExpress.XtraPrinting.BorderSide.None;
            xyDiagram2.AxisX.Label.Angle = 45;
            xyDiagram2.AxisX.Label.EnableAntialiasing = DevExpress.Utils.DefaultBoolean.True;
            xyDiagram2.AxisX.Label.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            xyDiagram2.AxisX.QualitativeScaleOptions.AutoGrid = false;
            xyDiagram2.AxisX.Tickmarks.MinorLength = 1;
            xyDiagram2.AxisX.Tickmarks.MinorVisible = false;
            xyDiagram2.AxisX.Visibility = DevExpress.Utils.DefaultBoolean.True;
            xyDiagram2.AxisX.VisibleInPanesSerializable = "-1";
            xyDiagram2.AxisY.Interlaced = true;
            xyDiagram2.AxisY.Tickmarks.MinorVisible = false;
            xyDiagram2.AxisY.Visibility = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram2.AxisY.VisibleInPanesSerializable = "-1";
            xyDiagram2.AxisY.VisualRange.Auto = false;
            xyDiagram2.AxisY.VisualRange.MaxValueSerializable = "4";
            xyDiagram2.AxisY.VisualRange.MinValueSerializable = "0";
            xyDiagram2.AxisY.WholeRange.Auto = false;
            xyDiagram2.AxisY.WholeRange.MaxValueSerializable = "4.3";
            xyDiagram2.AxisY.WholeRange.MinValueSerializable = "0";
            xyDiagram2.DefaultPane.EnableAxisXScrolling = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram2.DefaultPane.EnableAxisXZooming = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram2.DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram2.DefaultPane.EnableAxisYZooming = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram2.LabelsResolveOverlappingMinIndent = 0;
            this.xrChart_04.Diagram = xyDiagram2;
            this.xrChart_04.Legend.AlignmentHorizontal = DevExpress.XtraCharts.LegendAlignmentHorizontal.Center;
            this.xrChart_04.Legend.AlignmentVertical = DevExpress.XtraCharts.LegendAlignmentVertical.Center;
            this.xrChart_04.Legend.Direction = DevExpress.XtraCharts.LegendDirection.BottomToTop;
            this.xrChart_04.Legend.Name = "Default Legend";
            this.xrChart_04.Legend.Title.Text = "Moi truong sinh hoa dinh danh";
            this.xrChart_04.Legend.Title.Visible = true;
            this.xrChart_04.Legend.Title.WordWrap = true;
            this.xrChart_04.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            this.xrChart_04.LocationFloat = new DevExpress.Utils.PointFloat(513F, 0F);
            this.xrChart_04.Name = "xrChart_04";
            series2.CrosshairContentShowMode = DevExpress.XtraCharts.CrosshairContentShowMode.Legend;
            stackedBarSeriesLabel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            stackedBarSeriesLabel2.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            stackedBarSeriesLabel2.Indent = 1;
            stackedBarSeriesLabel2.LineVisibility = DevExpress.Utils.DefaultBoolean.True;
            stackedBarSeriesLabel2.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.Default;
            stackedBarSeriesLabel2.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            series2.Label = stackedBarSeriesLabel2;
            series2.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            series2.LegendName = "Default Legend";
            series2.LegendTextPattern = "AB";
            series2.Name = "value_point";
            series2.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint5,
            seriesPoint6,
            seriesPoint7,
            seriesPoint8});
            series2.SeriesPointsSorting = DevExpress.XtraCharts.SortingMode.Ascending;
            sideBySideStackedBarSeriesView3.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
            sideBySideStackedBarSeriesView3.Color = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(36)))), ((int)(((byte)(62)))));
            sideBySideStackedBarSeriesView3.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Gradient;
            sideBySideStackedBarSeriesView3.Transparency = ((byte)(20));
            series2.View = sideBySideStackedBarSeriesView3;
            this.xrChart_04.SeriesSerializable = new DevExpress.XtraCharts.Series[] {
        series2};
            this.xrChart_04.SeriesTemplate.View = sideBySideStackedBarSeriesView4;
            this.xrChart_04.SizeF = new System.Drawing.SizeF(159.9999F, 307.2917F);
            chartTitle2.Dock = DevExpress.XtraCharts.ChartTitleDockStyle.Bottom;
            chartTitle2.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartTitle2.Text = "Định danh mẫu 2";
            chartTitle2.Visibility = DevExpress.Utils.DefaultBoolean.True;
            chartTitle2.WordWrap = true;
            this.xrChart_04.Titles.AddRange(new DevExpress.XtraCharts.ChartTitle[] {
            chartTitle2});
            // 
            // xrChart_03
            // 
            this.xrChart_03.BorderColor = System.Drawing.Color.Black;
            this.xrChart_03.Borders = DevExpress.XtraPrinting.BorderSide.None;
            xyDiagram3.AxisX.Label.Angle = 45;
            xyDiagram3.AxisX.Label.EnableAntialiasing = DevExpress.Utils.DefaultBoolean.True;
            xyDiagram3.AxisX.Label.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            xyDiagram3.AxisX.QualitativeScaleOptions.AutoGrid = false;
            xyDiagram3.AxisX.Tickmarks.MinorLength = 1;
            xyDiagram3.AxisX.Tickmarks.MinorVisible = false;
            xyDiagram3.AxisX.Visibility = DevExpress.Utils.DefaultBoolean.True;
            xyDiagram3.AxisX.VisibleInPanesSerializable = "-1";
            xyDiagram3.AxisY.Interlaced = true;
            xyDiagram3.AxisY.Tickmarks.MinorVisible = false;
            xyDiagram3.AxisY.Visibility = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram3.AxisY.VisibleInPanesSerializable = "-1";
            xyDiagram3.AxisY.VisualRange.Auto = false;
            xyDiagram3.AxisY.VisualRange.MaxValueSerializable = "4";
            xyDiagram3.AxisY.VisualRange.MinValueSerializable = "0";
            xyDiagram3.AxisY.WholeRange.Auto = false;
            xyDiagram3.AxisY.WholeRange.MaxValueSerializable = "4.3";
            xyDiagram3.AxisY.WholeRange.MinValueSerializable = "0";
            xyDiagram3.DefaultPane.EnableAxisXScrolling = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram3.DefaultPane.EnableAxisXZooming = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram3.DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram3.DefaultPane.EnableAxisYZooming = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram3.LabelsResolveOverlappingMinIndent = 0;
            this.xrChart_03.Diagram = xyDiagram3;
            this.xrChart_03.Legend.AlignmentHorizontal = DevExpress.XtraCharts.LegendAlignmentHorizontal.Center;
            this.xrChart_03.Legend.AlignmentVertical = DevExpress.XtraCharts.LegendAlignmentVertical.Center;
            this.xrChart_03.Legend.Direction = DevExpress.XtraCharts.LegendDirection.BottomToTop;
            this.xrChart_03.Legend.Name = "Default Legend";
            this.xrChart_03.Legend.Title.Text = "Moi truong sinh hoa dinh danh";
            this.xrChart_03.Legend.Title.Visible = true;
            this.xrChart_03.Legend.Title.WordWrap = true;
            this.xrChart_03.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            this.xrChart_03.LocationFloat = new DevExpress.Utils.PointFloat(353F, 0F);
            this.xrChart_03.Name = "xrChart_03";
            series3.CrosshairContentShowMode = DevExpress.XtraCharts.CrosshairContentShowMode.Legend;
            stackedBarSeriesLabel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            stackedBarSeriesLabel3.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            stackedBarSeriesLabel3.Indent = 1;
            stackedBarSeriesLabel3.LineVisibility = DevExpress.Utils.DefaultBoolean.True;
            stackedBarSeriesLabel3.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.Default;
            stackedBarSeriesLabel3.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            series3.Label = stackedBarSeriesLabel3;
            series3.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            series3.LegendName = "Default Legend";
            series3.LegendTextPattern = "AB";
            series3.Name = "value_point";
            series3.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint9,
            seriesPoint10,
            seriesPoint11,
            seriesPoint12});
            series3.SeriesPointsSorting = DevExpress.XtraCharts.SortingMode.Ascending;
            sideBySideStackedBarSeriesView5.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
            sideBySideStackedBarSeriesView5.Color = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(36)))), ((int)(((byte)(62)))));
            sideBySideStackedBarSeriesView5.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Gradient;
            sideBySideStackedBarSeriesView5.Transparency = ((byte)(20));
            series3.View = sideBySideStackedBarSeriesView5;
            this.xrChart_03.SeriesSerializable = new DevExpress.XtraCharts.Series[] {
        series3};
            this.xrChart_03.SeriesTemplate.View = sideBySideStackedBarSeriesView6;
            this.xrChart_03.SizeF = new System.Drawing.SizeF(160F, 307.2917F);
            chartTitle3.Dock = DevExpress.XtraCharts.ChartTitleDockStyle.Bottom;
            chartTitle3.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartTitle3.Text = "Định danh mẫu 1";
            chartTitle3.Visibility = DevExpress.Utils.DefaultBoolean.True;
            chartTitle3.WordWrap = true;
            this.xrChart_03.Titles.AddRange(new DevExpress.XtraCharts.ChartTitle[] {
            chartTitle3});
            // 
            // xrChart_02
            // 
            this.xrChart_02.BorderColor = System.Drawing.Color.Black;
            this.xrChart_02.Borders = DevExpress.XtraPrinting.BorderSide.None;
            xyDiagram4.AxisX.Label.Angle = 45;
            xyDiagram4.AxisX.Label.EnableAntialiasing = DevExpress.Utils.DefaultBoolean.True;
            xyDiagram4.AxisX.Label.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            xyDiagram4.AxisX.QualitativeScaleOptions.AutoGrid = false;
            xyDiagram4.AxisX.Tickmarks.MinorLength = 1;
            xyDiagram4.AxisX.Tickmarks.MinorVisible = false;
            xyDiagram4.AxisX.Visibility = DevExpress.Utils.DefaultBoolean.True;
            xyDiagram4.AxisX.VisibleInPanesSerializable = "-1";
            xyDiagram4.AxisY.Interlaced = true;
            xyDiagram4.AxisY.Tickmarks.MinorVisible = false;
            xyDiagram4.AxisY.Visibility = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram4.AxisY.VisibleInPanesSerializable = "-1";
            xyDiagram4.AxisY.VisualRange.Auto = false;
            xyDiagram4.AxisY.VisualRange.MaxValueSerializable = "4";
            xyDiagram4.AxisY.VisualRange.MinValueSerializable = "0";
            xyDiagram4.AxisY.WholeRange.Auto = false;
            xyDiagram4.AxisY.WholeRange.MaxValueSerializable = "4.3";
            xyDiagram4.AxisY.WholeRange.MinValueSerializable = "0";
            xyDiagram4.DefaultPane.EnableAxisXScrolling = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram4.DefaultPane.EnableAxisXZooming = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram4.DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram4.DefaultPane.EnableAxisYZooming = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram4.LabelsResolveOverlappingMinIndent = 0;
            this.xrChart_02.Diagram = xyDiagram4;
            this.xrChart_02.Legend.AlignmentHorizontal = DevExpress.XtraCharts.LegendAlignmentHorizontal.Center;
            this.xrChart_02.Legend.AlignmentVertical = DevExpress.XtraCharts.LegendAlignmentVertical.Center;
            this.xrChart_02.Legend.Direction = DevExpress.XtraCharts.LegendDirection.BottomToTop;
            this.xrChart_02.Legend.Name = "Default Legend";
            this.xrChart_02.Legend.Title.Text = "Moi truong sinh hoa dinh danh";
            this.xrChart_02.Legend.Title.Visible = true;
            this.xrChart_02.Legend.Title.WordWrap = true;
            this.xrChart_02.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            this.xrChart_02.LocationFloat = new DevExpress.Utils.PointFloat(193F, 0F);
            this.xrChart_02.Name = "xrChart_02";
            series4.CrosshairContentShowMode = DevExpress.XtraCharts.CrosshairContentShowMode.Legend;
            stackedBarSeriesLabel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            stackedBarSeriesLabel4.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            stackedBarSeriesLabel4.Indent = 1;
            stackedBarSeriesLabel4.LineVisibility = DevExpress.Utils.DefaultBoolean.True;
            stackedBarSeriesLabel4.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.Default;
            stackedBarSeriesLabel4.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            series4.Label = stackedBarSeriesLabel4;
            series4.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            series4.LegendName = "Default Legend";
            series4.LegendTextPattern = "AB";
            series4.Name = "value_point";
            series4.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint13,
            seriesPoint14,
            seriesPoint15,
            seriesPoint16});
            series4.SeriesPointsSorting = DevExpress.XtraCharts.SortingMode.Ascending;
            sideBySideStackedBarSeriesView7.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
            sideBySideStackedBarSeriesView7.Color = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(36)))), ((int)(((byte)(62)))));
            sideBySideStackedBarSeriesView7.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Gradient;
            sideBySideStackedBarSeriesView7.Transparency = ((byte)(20));
            series4.View = sideBySideStackedBarSeriesView7;
            this.xrChart_02.SeriesSerializable = new DevExpress.XtraCharts.Series[] {
        series4};
            this.xrChart_02.SeriesTemplate.View = sideBySideStackedBarSeriesView8;
            this.xrChart_02.SizeF = new System.Drawing.SizeF(160F, 307.2917F);
            chartTitle4.Dock = DevExpress.XtraCharts.ChartTitleDockStyle.Bottom;
            chartTitle4.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartTitle4.Text = "Cấy Đlượng nước tiểu";
            chartTitle4.Visibility = DevExpress.Utils.DefaultBoolean.True;
            chartTitle4.WordWrap = true;
            this.xrChart_02.Titles.AddRange(new DevExpress.XtraCharts.ChartTitle[] {
            chartTitle4});
            // 
            // xrchart_01
            // 
            this.xrchart_01.BorderColor = System.Drawing.Color.Black;
            this.xrchart_01.Borders = DevExpress.XtraPrinting.BorderSide.None;
            xyDiagram5.AxisX.Label.Angle = 45;
            xyDiagram5.AxisX.Label.EnableAntialiasing = DevExpress.Utils.DefaultBoolean.True;
            xyDiagram5.AxisX.Label.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            xyDiagram5.AxisX.QualitativeScaleOptions.AutoGrid = false;
            xyDiagram5.AxisX.Tickmarks.MinorLength = 1;
            xyDiagram5.AxisX.Tickmarks.MinorVisible = false;
            xyDiagram5.AxisX.Visibility = DevExpress.Utils.DefaultBoolean.True;
            xyDiagram5.AxisX.VisibleInPanesSerializable = "-1";
            xyDiagram5.AxisY.Interlaced = true;
            xyDiagram5.AxisY.Tickmarks.MinorVisible = false;
            xyDiagram5.AxisY.Visibility = DevExpress.Utils.DefaultBoolean.True;
            xyDiagram5.AxisY.VisibleInPanesSerializable = "-1";
            xyDiagram5.AxisY.VisualRange.Auto = false;
            xyDiagram5.AxisY.VisualRange.MaxValueSerializable = "4";
            xyDiagram5.AxisY.VisualRange.MinValueSerializable = "0";
            xyDiagram5.AxisY.WholeRange.Auto = false;
            xyDiagram5.AxisY.WholeRange.MaxValueSerializable = "4.3";
            xyDiagram5.AxisY.WholeRange.MinValueSerializable = "0";
            xyDiagram5.DefaultPane.EnableAxisXScrolling = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram5.DefaultPane.EnableAxisXZooming = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram5.DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram5.DefaultPane.EnableAxisYZooming = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram5.LabelsResolveOverlappingMinIndent = 0;
            this.xrchart_01.Diagram = xyDiagram5;
            this.xrchart_01.Legend.AlignmentHorizontal = DevExpress.XtraCharts.LegendAlignmentHorizontal.Center;
            this.xrchart_01.Legend.AlignmentVertical = DevExpress.XtraCharts.LegendAlignmentVertical.Center;
            this.xrchart_01.Legend.Direction = DevExpress.XtraCharts.LegendDirection.BottomToTop;
            this.xrchart_01.Legend.Name = "Default Legend";
            this.xrchart_01.Legend.Title.Text = "Moi truong sinh hoa dinh danh";
            this.xrchart_01.Legend.Title.Visible = true;
            this.xrchart_01.Legend.Title.WordWrap = true;
            this.xrchart_01.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            this.xrchart_01.LocationFloat = new DevExpress.Utils.PointFloat(9.999998F, 0F);
            this.xrchart_01.Name = "xrchart_01";
            series5.CrosshairContentShowMode = DevExpress.XtraCharts.CrosshairContentShowMode.Legend;
            stackedBarSeriesLabel5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            stackedBarSeriesLabel5.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            stackedBarSeriesLabel5.Indent = 1;
            stackedBarSeriesLabel5.LineVisibility = DevExpress.Utils.DefaultBoolean.True;
            stackedBarSeriesLabel5.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.Default;
            stackedBarSeriesLabel5.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            series5.Label = stackedBarSeriesLabel5;
            series5.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            series5.LegendName = "Default Legend";
            series5.LegendTextPattern = "AB";
            series5.Name = "value_point";
            series5.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint17,
            seriesPoint18,
            seriesPoint19,
            seriesPoint20});
            series5.SeriesPointsSorting = DevExpress.XtraCharts.SortingMode.Ascending;
            sideBySideStackedBarSeriesView9.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
            sideBySideStackedBarSeriesView9.Color = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(36)))), ((int)(((byte)(62)))));
            sideBySideStackedBarSeriesView9.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Gradient;
            sideBySideStackedBarSeriesView9.Transparency = ((byte)(20));
            series5.View = sideBySideStackedBarSeriesView9;
            this.xrchart_01.SeriesSerializable = new DevExpress.XtraCharts.Series[] {
        series5};
            this.xrchart_01.SeriesTemplate.View = sideBySideStackedBarSeriesView10;
            this.xrchart_01.SizeF = new System.Drawing.SizeF(183F, 307.2917F);
            chartTitle5.Dock = DevExpress.XtraCharts.ChartTitleDockStyle.Bottom;
            chartTitle5.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartTitle5.Text = "Nhuộm Gram";
            chartTitle5.Visibility = DevExpress.Utils.DefaultBoolean.True;
            chartTitle5.WordWrap = true;
            this.xrchart_01.Titles.AddRange(new DevExpress.XtraCharts.ChartTitle[] {
            chartTitle5});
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
            // bar_char_vi_sinh_tong_ket
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin});
            this.Margins = new System.Drawing.Printing.Margins(0, 17, 0, 1);
            this.Version = "18.1";
            ((System.ComponentModel.ISupportInitialize)(xyDiagram1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrChart_05)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(xyDiagram2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrChart_04)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(xyDiagram3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrChart_03)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(xyDiagram4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrChart_02)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(xyDiagram5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(stackedBarSeriesLabel5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideStackedBarSeriesView10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrchart_01)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

    }

    #endregion
}

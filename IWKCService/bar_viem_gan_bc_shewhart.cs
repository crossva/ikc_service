using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

/// <summary>
/// Summary description for bar_nuoc_tieu_ket_qua_pxn_qua_cac_dot
/// </summary>
public class bar_viem_gan_bc_shewhart : DevExpress.XtraReports.UI.XtraReport
{
    private DevExpress.XtraReports.UI.DetailBand Detail;
    private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
    private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
    private XRChart xrChartMain;
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    public bar_viem_gan_bc_shewhart()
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
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel1 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel2 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel3 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel4 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel5 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel6 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel7 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel8 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel9 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel10 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel11 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel12 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel13 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel14 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel15 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel16 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel17 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel18 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel19 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel20 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel21 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel22 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel23 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel24 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel25 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel26 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel27 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel28 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel29 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel30 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.SecondaryAxisX secondaryAxisX1 = new DevExpress.XtraCharts.SecondaryAxisX();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel31 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel32 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel33 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel34 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel35 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel36 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel37 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel38 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel39 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel40 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel41 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel42 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel43 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel44 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel45 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel46 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel47 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.CustomAxisLabel customAxisLabel48 = new DevExpress.XtraCharts.CustomAxisLabel();
            DevExpress.XtraCharts.Series series1 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.SeriesPoint seriesPoint1 = new DevExpress.XtraCharts.SeriesPoint(-0.5D, new object[] {
            ((object)(2D)),
            ((object)(3.2D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint2 = new DevExpress.XtraCharts.SeriesPoint(30D, new object[] {
            ((object)(2D)),
            ((object)(3.2D))});
            DevExpress.XtraCharts.RangeAreaSeriesView rangeAreaSeriesView1 = new DevExpress.XtraCharts.RangeAreaSeriesView();
            DevExpress.XtraCharts.Series series2 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.SeriesPoint seriesPoint3 = new DevExpress.XtraCharts.SeriesPoint(-0.5D, new object[] {
            ((object)(-2D)),
            ((object)(-3.2D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint4 = new DevExpress.XtraCharts.SeriesPoint(30D, new object[] {
            ((object)(-2D)),
            ((object)(-3.2D))});
            DevExpress.XtraCharts.RangeAreaSeriesView rangeAreaSeriesView2 = new DevExpress.XtraCharts.RangeAreaSeriesView();
            DevExpress.XtraCharts.Series series3 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.SeriesPoint seriesPoint5 = new DevExpress.XtraCharts.SeriesPoint(-0.5D, new object[] {
            ((object)(1D)),
            ((object)(2D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint6 = new DevExpress.XtraCharts.SeriesPoint(30D, new object[] {
            ((object)(1D)),
            ((object)(2D))});
            DevExpress.XtraCharts.RangeAreaSeriesView rangeAreaSeriesView3 = new DevExpress.XtraCharts.RangeAreaSeriesView();
            DevExpress.XtraCharts.Series series4 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.SeriesPoint seriesPoint7 = new DevExpress.XtraCharts.SeriesPoint(-0.5D, new object[] {
            ((object)(-1D)),
            ((object)(-2D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint8 = new DevExpress.XtraCharts.SeriesPoint(30D, new object[] {
            ((object)(-1D)),
            ((object)(-2D))});
            DevExpress.XtraCharts.RangeAreaSeriesView rangeAreaSeriesView4 = new DevExpress.XtraCharts.RangeAreaSeriesView();
            DevExpress.XtraCharts.Series series5 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.SeriesPoint seriesPoint9 = new DevExpress.XtraCharts.SeriesPoint(-0.5D, new object[] {
            ((object)(2D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint10 = new DevExpress.XtraCharts.SeriesPoint(30D, new object[] {
            ((object)(2D))});
            DevExpress.XtraCharts.LineSeriesView lineSeriesView1 = new DevExpress.XtraCharts.LineSeriesView();
            DevExpress.XtraCharts.Series series6 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.SeriesPoint seriesPoint11 = new DevExpress.XtraCharts.SeriesPoint(-0.5D, new object[] {
            ((object)(-2D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint12 = new DevExpress.XtraCharts.SeriesPoint(30D, new object[] {
            ((object)(-2D))});
            DevExpress.XtraCharts.LineSeriesView lineSeriesView2 = new DevExpress.XtraCharts.LineSeriesView();
            DevExpress.XtraCharts.Series series7 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.SeriesPoint seriesPoint13 = new DevExpress.XtraCharts.SeriesPoint(-0.5D, new object[] {
            ((object)(0D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint14 = new DevExpress.XtraCharts.SeriesPoint(30D, new object[] {
            ((object)(0D))});
            DevExpress.XtraCharts.StepLineSeriesView stepLineSeriesView1 = new DevExpress.XtraCharts.StepLineSeriesView();
            DevExpress.XtraCharts.Series series8 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.SeriesPoint seriesPoint15 = new DevExpress.XtraCharts.SeriesPoint(-0.5D, new object[] {
            ((object)(3D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint16 = new DevExpress.XtraCharts.SeriesPoint(30D, new object[] {
            ((object)(3D))});
            DevExpress.XtraCharts.LineSeriesView lineSeriesView3 = new DevExpress.XtraCharts.LineSeriesView();
            DevExpress.XtraCharts.Series series9 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.SeriesPoint seriesPoint17 = new DevExpress.XtraCharts.SeriesPoint(-0.5D, new object[] {
            ((object)(-3D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint18 = new DevExpress.XtraCharts.SeriesPoint(30D, new object[] {
            ((object)(-3D))});
            DevExpress.XtraCharts.LineSeriesView lineSeriesView4 = new DevExpress.XtraCharts.LineSeriesView();
            DevExpress.XtraCharts.Series series10 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.SeriesPoint seriesPoint19 = new DevExpress.XtraCharts.SeriesPoint(2D, new object[] {
            ((object)(1D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint20 = new DevExpress.XtraCharts.SeriesPoint(3D, new object[] {
            ((object)(2D))});
            DevExpress.XtraCharts.LineSeriesView lineSeriesView5 = new DevExpress.XtraCharts.LineSeriesView();
            DevExpress.XtraCharts.Series series11 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.SeriesPoint seriesPoint21 = new DevExpress.XtraCharts.SeriesPoint(0D, new object[] {
            ((object)(3D))});
            DevExpress.XtraCharts.PointSeriesView pointSeriesView1 = new DevExpress.XtraCharts.PointSeriesView();
            DevExpress.XtraCharts.Series series12 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.SeriesPoint seriesPoint22 = new DevExpress.XtraCharts.SeriesPoint(1D, new object[] {
            ((object)(2D))});
            DevExpress.XtraCharts.PointSeriesView pointSeriesView2 = new DevExpress.XtraCharts.PointSeriesView();
            DevExpress.XtraCharts.LineSeriesView lineSeriesView6 = new DevExpress.XtraCharts.LineSeriesView();
            DevExpress.XtraCharts.ChartTitle chartTitle1 = new DevExpress.XtraCharts.ChartTitle();
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.xrChartMain = new DevExpress.XtraReports.UI.XRChart();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            ((System.ComponentModel.ISupportInitialize)(this.xrChartMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(xyDiagram1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(secondaryAxisX1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(rangeAreaSeriesView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(rangeAreaSeriesView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(rangeAreaSeriesView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(rangeAreaSeriesView4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(lineSeriesView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(lineSeriesView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(stepLineSeriesView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(lineSeriesView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(lineSeriesView4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(lineSeriesView5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series12)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(lineSeriesView6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrChartMain});
            this.Detail.HeightF = 278.4167F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrChartMain
            // 
            this.xrChartMain.BorderColor = System.Drawing.Color.Black;
            this.xrChartMain.Borders = DevExpress.XtraPrinting.BorderSide.None;
            xyDiagram1.AxisX.CrosshairAxisLabelOptions.EnableAntialiasing = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram1.AxisX.CrosshairAxisLabelOptions.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            xyDiagram1.AxisX.CrosshairAxisLabelOptions.Visibility = DevExpress.Utils.DefaultBoolean.True;
            customAxisLabel1.AxisValueSerializable = "0";
            customAxisLabel1.Name = "1";
            customAxisLabel2.AxisValueSerializable = "1";
            customAxisLabel2.Name = "Label 1";
            customAxisLabel3.AxisValueSerializable = "2";
            customAxisLabel3.Name = "Label 2";
            customAxisLabel4.AxisValueSerializable = "3";
            customAxisLabel4.Name = "Label 3";
            customAxisLabel5.AxisValueSerializable = "4";
            customAxisLabel5.Name = "Label 4";
            customAxisLabel6.AxisValueSerializable = "5";
            customAxisLabel6.Name = "Label 5";
            customAxisLabel7.AxisValueSerializable = "6";
            customAxisLabel7.Name = "Label 6";
            customAxisLabel8.AxisValueSerializable = "7";
            customAxisLabel8.Name = "Label 7";
            customAxisLabel9.AxisValueSerializable = "8";
            customAxisLabel9.Name = "Label 8";
            customAxisLabel10.AxisValueSerializable = "9";
            customAxisLabel10.Name = "Label 9";
            customAxisLabel11.AxisValueSerializable = "10";
            customAxisLabel11.Name = "Label 10";
            customAxisLabel12.AxisValueSerializable = "11";
            customAxisLabel12.Name = "Label 11";
            customAxisLabel13.AxisValueSerializable = "12";
            customAxisLabel13.Name = "Label 12";
            customAxisLabel14.AxisValueSerializable = "13";
            customAxisLabel14.Name = "Label 13";
            customAxisLabel15.AxisValueSerializable = "14";
            customAxisLabel15.Name = "Label 14";
            customAxisLabel16.AxisValueSerializable = "15";
            customAxisLabel16.Name = "Label 15";
            customAxisLabel17.AxisValueSerializable = "16";
            customAxisLabel17.Name = "Label 16";
            customAxisLabel18.AxisValueSerializable = "17";
            customAxisLabel18.Name = "Label 17";
            customAxisLabel19.AxisValueSerializable = "18";
            customAxisLabel19.Name = "Label 18";
            customAxisLabel20.AxisValueSerializable = "19";
            customAxisLabel20.Name = "Label 19";
            customAxisLabel21.AxisValueSerializable = "20";
            customAxisLabel21.Name = "Label 20";
            customAxisLabel22.AxisValueSerializable = "21";
            customAxisLabel22.Name = "Label 21";
            customAxisLabel23.AxisValueSerializable = "22";
            customAxisLabel23.Name = "Label 22";
            xyDiagram1.AxisX.CustomLabels.AddRange(new DevExpress.XtraCharts.CustomAxisLabel[] {
            customAxisLabel1,
            customAxisLabel2,
            customAxisLabel3,
            customAxisLabel4,
            customAxisLabel5,
            customAxisLabel6,
            customAxisLabel7,
            customAxisLabel8,
            customAxisLabel9,
            customAxisLabel10,
            customAxisLabel11,
            customAxisLabel12,
            customAxisLabel13,
            customAxisLabel14,
            customAxisLabel15,
            customAxisLabel16,
            customAxisLabel17,
            customAxisLabel18,
            customAxisLabel19,
            customAxisLabel20,
            customAxisLabel21,
            customAxisLabel22,
            customAxisLabel23});
            xyDiagram1.AxisX.Label.Angle = 270;
            xyDiagram1.AxisX.Label.EnableAntialiasing = DevExpress.Utils.DefaultBoolean.True;
            xyDiagram1.AxisX.Label.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Empty;
            xyDiagram1.AxisX.Label.Font = new System.Drawing.Font("Arial Unicode MS", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            xyDiagram1.AxisX.Label.TextAlignment = System.Drawing.StringAlignment.Far;
            xyDiagram1.AxisX.Label.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            xyDiagram1.AxisX.MinorCount = 1;
            xyDiagram1.AxisX.NumericScaleOptions.AutoGrid = false;
            xyDiagram1.AxisX.NumericScaleOptions.GridSpacing = 2D;
            xyDiagram1.AxisX.Tickmarks.MinorVisible = false;
            xyDiagram1.AxisX.Visibility = DevExpress.Utils.DefaultBoolean.True;
            xyDiagram1.AxisX.VisibleInPanesSerializable = "-1";
            xyDiagram1.AxisX.VisualRange.Auto = false;
            xyDiagram1.AxisX.VisualRange.AutoSideMargins = false;
            xyDiagram1.AxisX.VisualRange.MaxValueSerializable = "18";
            xyDiagram1.AxisX.VisualRange.MinValueSerializable = "-0.5";
            xyDiagram1.AxisX.VisualRange.SideMarginsValue = 0D;
            xyDiagram1.AxisX.WholeRange.Auto = false;
            xyDiagram1.AxisX.WholeRange.AutoSideMargins = false;
            xyDiagram1.AxisX.WholeRange.MaxValueSerializable = "18";
            xyDiagram1.AxisX.WholeRange.MinValueSerializable = "-0.5";
            xyDiagram1.AxisX.WholeRange.SideMarginsValue = 1D;
            xyDiagram1.AxisY.CrosshairAxisLabelOptions.BackColor = System.Drawing.Color.Black;
            xyDiagram1.AxisY.CrosshairAxisLabelOptions.TextColor = System.Drawing.Color.Black;
            customAxisLabel24.AxisValueSerializable = "0";
            customAxisLabel24.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            customAxisLabel24.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Empty;
            customAxisLabel24.Name = "0";
            customAxisLabel25.AxisValueSerializable = "1";
            customAxisLabel25.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            customAxisLabel25.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Empty;
            customAxisLabel25.Name = "1";
            customAxisLabel26.AxisValueSerializable = "3";
            customAxisLabel26.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            customAxisLabel26.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Empty;
            customAxisLabel26.Name = "3";
            customAxisLabel27.AxisValueSerializable = "-1";
            customAxisLabel27.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Empty;
            customAxisLabel27.Name = "-1";
            customAxisLabel28.AxisValueSerializable = "-2";
            customAxisLabel28.Name = "-2";
            customAxisLabel29.AxisValueSerializable = "-3";
            customAxisLabel29.Name = "-3";
            customAxisLabel30.AxisValueSerializable = "2";
            customAxisLabel30.Name = "2";
            xyDiagram1.AxisY.CustomLabels.AddRange(new DevExpress.XtraCharts.CustomAxisLabel[] {
            customAxisLabel24,
            customAxisLabel25,
            customAxisLabel26,
            customAxisLabel27,
            customAxisLabel28,
            customAxisLabel29,
            customAxisLabel30});
            xyDiagram1.AxisY.GridLines.Visible = false;
            xyDiagram1.AxisY.InterlacedFillStyle.FillMode = DevExpress.XtraCharts.FillMode.Solid;
            xyDiagram1.AxisY.Label.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            xyDiagram1.AxisY.Label.Border.Color = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            xyDiagram1.AxisY.Label.Font = new System.Drawing.Font("Arial Unicode MS", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            xyDiagram1.AxisY.Label.ResolveOverlappingOptions.AllowHide = false;
            xyDiagram1.AxisY.Label.ResolveOverlappingOptions.AllowRotate = false;
            xyDiagram1.AxisY.Label.ResolveOverlappingOptions.MinIndent = 3;
            xyDiagram1.AxisY.NumericScaleOptions.AutoGrid = false;
            xyDiagram1.AxisY.NumericScaleOptions.GridSpacing = 2D;
            xyDiagram1.AxisY.ScaleBreakOptions.Color = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            xyDiagram1.AxisY.ScaleBreakOptions.Style = DevExpress.XtraCharts.ScaleBreakStyle.Straight;
            xyDiagram1.AxisY.Tickmarks.CrossAxis = true;
            xyDiagram1.AxisY.Tickmarks.MinorVisible = false;
            xyDiagram1.AxisY.Tickmarks.Visible = false;
            xyDiagram1.AxisY.Title.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            xyDiagram1.AxisY.Title.MaxLineCount = 5;
            xyDiagram1.AxisY.Title.Text = "Số lượng thiết bị";
            xyDiagram1.AxisY.VisibleInPanesSerializable = "-1";
            xyDiagram1.AxisY.VisualRange.Auto = false;
            xyDiagram1.AxisY.VisualRange.AutoSideMargins = false;
            xyDiagram1.AxisY.VisualRange.MaxValueSerializable = "3.2";
            xyDiagram1.AxisY.VisualRange.MinValueSerializable = "-3.2";
            xyDiagram1.AxisY.VisualRange.SideMarginsValue = 0D;
            xyDiagram1.AxisY.WholeRange.Auto = false;
            xyDiagram1.AxisY.WholeRange.AutoSideMargins = false;
            xyDiagram1.AxisY.WholeRange.MaxValueSerializable = "3.2";
            xyDiagram1.AxisY.WholeRange.MinValueSerializable = "-3.2";
            xyDiagram1.AxisY.WholeRange.SideMarginsValue = 0D;
            xyDiagram1.DefaultPane.BorderColor = System.Drawing.Color.White;
            xyDiagram1.DefaultPane.BorderVisible = false;
            xyDiagram1.DefaultPane.EnableAxisXScrolling = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram1.DefaultPane.EnableAxisXZooming = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram1.DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram1.DefaultPane.EnableAxisYZooming = DevExpress.Utils.DefaultBoolean.False;
            xyDiagram1.LabelsResolveOverlappingMinIndent = 0;
            xyDiagram1.Margins.Bottom = 3;
            xyDiagram1.Margins.Left = 3;
            xyDiagram1.Margins.Right = 3;
            xyDiagram1.Margins.Top = 3;
            xyDiagram1.PaneDistance = 0;
            secondaryAxisX1.AxisID = 0;
            secondaryAxisX1.CrosshairAxisLabelOptions.EnableAntialiasing = DevExpress.Utils.DefaultBoolean.True;
            customAxisLabel31.AxisValueSerializable = "0";
            customAxisLabel31.Name = "1";
            customAxisLabel32.AxisValueSerializable = "1";
            customAxisLabel32.Name = "Label 1";
            customAxisLabel33.AxisValueSerializable = "2";
            customAxisLabel33.Name = "Label 2";
            customAxisLabel34.AxisValueSerializable = "3";
            customAxisLabel34.Name = "Label 3";
            customAxisLabel35.AxisValueSerializable = "4";
            customAxisLabel35.Name = "Label 4";
            customAxisLabel36.AxisValueSerializable = "5";
            customAxisLabel36.Name = "Label 5";
            customAxisLabel37.AxisValueSerializable = "6";
            customAxisLabel37.Name = "Label 6";
            customAxisLabel38.AxisValueSerializable = "7";
            customAxisLabel38.Name = "Label 7";
            customAxisLabel39.AxisValueSerializable = "8";
            customAxisLabel39.Name = "Label 8";
            customAxisLabel40.AxisValueSerializable = "9";
            customAxisLabel40.Name = "Label 9";
            customAxisLabel41.AxisValueSerializable = "10";
            customAxisLabel41.Name = "Label 10";
            customAxisLabel42.AxisValueSerializable = "11";
            customAxisLabel42.Name = "Label 11";
            customAxisLabel43.AxisValueSerializable = "12";
            customAxisLabel43.Name = "Label 12";
            customAxisLabel44.AxisValueSerializable = "13";
            customAxisLabel44.Name = "Label 13";
            customAxisLabel45.AxisValueSerializable = "14";
            customAxisLabel45.Name = "Label 14";
            customAxisLabel46.AxisValueSerializable = "15";
            customAxisLabel46.Name = "Label 15";
            customAxisLabel47.AxisValueSerializable = "16";
            customAxisLabel47.Name = "Label 16";
            customAxisLabel48.AxisValueSerializable = "17";
            customAxisLabel48.Name = "Label 17";
            secondaryAxisX1.CustomLabels.AddRange(new DevExpress.XtraCharts.CustomAxisLabel[] {
            customAxisLabel31,
            customAxisLabel32,
            customAxisLabel33,
            customAxisLabel34,
            customAxisLabel35,
            customAxisLabel36,
            customAxisLabel37,
            customAxisLabel38,
            customAxisLabel39,
            customAxisLabel40,
            customAxisLabel41,
            customAxisLabel42,
            customAxisLabel43,
            customAxisLabel44,
            customAxisLabel45,
            customAxisLabel46,
            customAxisLabel47,
            customAxisLabel48});
            secondaryAxisX1.Label.Angle = 270;
            secondaryAxisX1.Label.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Empty;
            secondaryAxisX1.Label.Font = new System.Drawing.Font("Arial Unicode MS", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            secondaryAxisX1.MinorCount = 1;
            secondaryAxisX1.Name = "Secondary AxisX1";
            secondaryAxisX1.NumericScaleOptions.AutoGrid = false;
            secondaryAxisX1.NumericScaleOptions.ScaleMode = DevExpress.XtraCharts.ScaleMode.Manual;
            secondaryAxisX1.Tickmarks.MinorVisible = false;
            secondaryAxisX1.Visibility = DevExpress.Utils.DefaultBoolean.True;
            secondaryAxisX1.VisibleInPanesSerializable = "-1";
            secondaryAxisX1.VisualRange.Auto = false;
            secondaryAxisX1.VisualRange.AutoSideMargins = false;
            secondaryAxisX1.VisualRange.MaxValueSerializable = "18";
            secondaryAxisX1.VisualRange.MinValueSerializable = "-0.5";
            secondaryAxisX1.VisualRange.SideMarginsValue = 0D;
            secondaryAxisX1.WholeRange.Auto = false;
            secondaryAxisX1.WholeRange.AutoSideMargins = false;
            secondaryAxisX1.WholeRange.MaxValueSerializable = "18";
            secondaryAxisX1.WholeRange.MinValueSerializable = "-0.5";
            secondaryAxisX1.WholeRange.SideMarginsValue = 1D;
            xyDiagram1.SecondaryAxesX.AddRange(new DevExpress.XtraCharts.SecondaryAxisX[] {
            secondaryAxisX1});
            this.xrChartMain.Diagram = xyDiagram1;
            this.xrChartMain.Legend.Name = "Default Legend";
            this.xrChartMain.Legend.TextVisible = false;
            this.xrChartMain.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            this.xrChartMain.LocationFloat = new DevExpress.Utils.PointFloat(11.99999F, 0F);
            this.xrChartMain.Name = "xrChartMain";
            series1.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            series1.Name = "series_area_2_3";
            series1.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint1,
            seriesPoint2});
            series1.ShowInLegend = false;
            rangeAreaSeriesView1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(218)))), ((int)(((byte)(118)))));
            rangeAreaSeriesView1.Marker1Visibility = DevExpress.Utils.DefaultBoolean.False;
            rangeAreaSeriesView1.Marker2Visibility = DevExpress.Utils.DefaultBoolean.False;
            series1.View = rangeAreaSeriesView1;
            series2.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            series2.Name = "series_area_am_2_3";
            series2.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint3,
            seriesPoint4});
            series2.ShowInLegend = false;
            rangeAreaSeriesView2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(218)))), ((int)(((byte)(118)))));
            rangeAreaSeriesView2.Marker1Visibility = DevExpress.Utils.DefaultBoolean.False;
            rangeAreaSeriesView2.Marker2Visibility = DevExpress.Utils.DefaultBoolean.False;
            series2.View = rangeAreaSeriesView2;
            series3.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            series3.Name = "series_area_1_2";
            series3.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint5,
            seriesPoint6});
            series3.ShowInLegend = false;
            rangeAreaSeriesView3.Color = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(247)))), ((int)(((byte)(223)))));
            series3.View = rangeAreaSeriesView3;
            series4.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            series4.Name = "series_area_am_1_2";
            series4.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint7,
            seriesPoint8});
            series4.ShowInLegend = false;
            rangeAreaSeriesView4.Color = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(247)))), ((int)(((byte)(223)))));
            rangeAreaSeriesView4.Marker1Visibility = DevExpress.Utils.DefaultBoolean.False;
            rangeAreaSeriesView4.Marker2Visibility = DevExpress.Utils.DefaultBoolean.False;
            series4.View = rangeAreaSeriesView4;
            series5.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            series5.Name = "series_duong_2";
            series5.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint9,
            seriesPoint10});
            series5.ShowInLegend = false;
            lineSeriesView1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            lineSeriesView1.LineStyle.Thickness = 1;
            lineSeriesView1.MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;
            series5.View = lineSeriesView1;
            series6.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            series6.Name = "series_am_2";
            series6.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint11,
            seriesPoint12});
            series6.ShowInLegend = false;
            lineSeriesView2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            lineSeriesView2.LineStyle.Thickness = 1;
            lineSeriesView2.MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;
            series6.View = lineSeriesView2;
            series7.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            series7.Name = "series_0";
            series7.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint13,
            seriesPoint14});
            series7.ShowInLegend = false;
            stepLineSeriesView1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            stepLineSeriesView1.LineStyle.Thickness = 1;
            stepLineSeriesView1.MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;
            series7.View = stepLineSeriesView1;
            series8.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            series8.Name = "series_duong_3";
            series8.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint15,
            seriesPoint16});
            series8.ShowInLegend = false;
            lineSeriesView3.Color = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            lineSeriesView3.LineStyle.Thickness = 1;
            lineSeriesView3.MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;
            series8.View = lineSeriesView3;
            series8.Visible = false;
            series9.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            series9.Name = "series_am_10";
            series9.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint17,
            seriesPoint18});
            series9.ShowInLegend = false;
            lineSeriesView4.Color = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            lineSeriesView4.LineStyle.Thickness = 1;
            lineSeriesView4.MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;
            series9.View = lineSeriesView4;
            series9.Visible = false;
            series10.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            series10.Name = "series_line_zscore";
            series10.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint19,
            seriesPoint20});
            series10.ShowInLegend = false;
            lineSeriesView5.Color = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            lineSeriesView5.LineMarkerOptions.Size = 6;
            series10.View = lineSeriesView5;
            series11.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            series11.Name = "series_vuong";
            series11.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint21});
            series11.ShowInLegend = false;
            pointSeriesView1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            pointSeriesView1.PointMarkerOptions.Kind = DevExpress.XtraCharts.MarkerKind.Square;
            pointSeriesView1.PointMarkerOptions.Size = 6;
            series11.View = pointSeriesView1;
            series12.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            series12.Name = "series_tron";
            series12.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint22});
            series12.ShowInLegend = false;
            pointSeriesView2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            pointSeriesView2.PointMarkerOptions.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Solid;
            pointSeriesView2.PointMarkerOptions.Size = 6;
            series12.View = pointSeriesView2;
            this.xrChartMain.SeriesSerializable = new DevExpress.XtraCharts.Series[] {
        series1,
        series2,
        series3,
        series4,
        series5,
        series6,
        series7,
        series8,
        series9,
        series10,
        series11,
        series12};
            this.xrChartMain.SeriesTemplate.View = lineSeriesView6;
            this.xrChartMain.SizeF = new System.Drawing.SizeF(345F, 278.4167F);
            chartTitle1.Dock = DevExpress.XtraCharts.ChartTitleDockStyle.Bottom;
            chartTitle1.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartTitle1.Text = "Biểu đồ biểu diễn kết quả của các PXN tham gia";
            chartTitle1.Visibility = DevExpress.Utils.DefaultBoolean.False;
            this.xrChartMain.Titles.AddRange(new DevExpress.XtraCharts.ChartTitle[] {
            chartTitle1});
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
            this.BottomMargin.HeightF = 1.333109F;
            this.BottomMargin.Name = "BottomMargin";
            this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // bar_viem_gan_bc_shewhart
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin});
            this.Margins = new System.Drawing.Printing.Margins(100, 393, 0, 1);
            this.Version = "18.1";
            ((System.ComponentModel.ISupportInitialize)(secondaryAxisX1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(xyDiagram1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(rangeAreaSeriesView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(rangeAreaSeriesView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(rangeAreaSeriesView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(rangeAreaSeriesView4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(lineSeriesView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(lineSeriesView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(stepLineSeriesView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(lineSeriesView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(lineSeriesView4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(lineSeriesView5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pointSeriesView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series12)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(lineSeriesView6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrChartMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

    }

    #endregion
}

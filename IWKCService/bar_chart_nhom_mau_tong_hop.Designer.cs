namespace IWKCService
{
    partial class bar_chart_nhom_mau_tong_hop
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            DevExpress.XtraCharts.XYDiagram3D xyDiagram3D1 = new DevExpress.XtraCharts.XYDiagram3D();
            DevExpress.XtraCharts.Series series1 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.Bar3DSeriesLabel bar3DSeriesLabel1 = new DevExpress.XtraCharts.Bar3DSeriesLabel();
            DevExpress.XtraCharts.SeriesPoint seriesPoint1 = new DevExpress.XtraCharts.SeriesPoint("Đạt", new object[] {
            ((object)(90D))});
            DevExpress.XtraCharts.SeriesPoint seriesPoint2 = new DevExpress.XtraCharts.SeriesPoint("Không đạt", new object[] {
            ((object)(10D))});
            DevExpress.XtraCharts.SideBySideBar3DSeriesView sideBySideBar3DSeriesView1 = new DevExpress.XtraCharts.SideBySideBar3DSeriesView();
            DevExpress.XtraCharts.SideBySideBar3DSeriesView sideBySideBar3DSeriesView2 = new DevExpress.XtraCharts.SideBySideBar3DSeriesView();
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.xrChart_Tong_Hop = new DevExpress.XtraReports.UI.XRChart();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            ((System.ComponentModel.ISupportInitialize)(this.xrChart_Tong_Hop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(xyDiagram3D1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(bar3DSeriesLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideBar3DSeriesView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideBar3DSeriesView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrChart_Tong_Hop});
            this.Detail.HeightF = 377F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrChart_Tong_Hop
            // 
            this.xrChart_Tong_Hop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.xrChart_Tong_Hop.BorderColor = System.Drawing.Color.Black;
            this.xrChart_Tong_Hop.Borders = DevExpress.XtraPrinting.BorderSide.None;
            xyDiagram3D1.AxisX.InterlacedFillStyle.FillMode = DevExpress.XtraCharts.FillMode3D.Gradient;
            xyDiagram3D1.AxisX.Label.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            xyDiagram3D1.AxisY.MinorCount = 1;
            xyDiagram3D1.AxisY.VisualRange.Auto = false;
            xyDiagram3D1.AxisY.VisualRange.MaxValueSerializable = "100";
            xyDiagram3D1.AxisY.VisualRange.MinValueSerializable = "0";
            xyDiagram3D1.AxisY.WholeRange.Auto = false;
            xyDiagram3D1.AxisY.WholeRange.MaxValueSerializable = "100";
            xyDiagram3D1.AxisY.WholeRange.MinValueSerializable = "0";
            xyDiagram3D1.PerspectiveEnabled = false;
            xyDiagram3D1.PlaneDepthFixed = 1;
            xyDiagram3D1.RotationAngleX = 5;
            xyDiagram3D1.RotationAngleY = -1;
            xyDiagram3D1.RotationType = DevExpress.XtraCharts.RotationType.UseAngles;
            xyDiagram3D1.ZoomPercent = 130;
            this.xrChart_Tong_Hop.Diagram = xyDiagram3D1;
            this.xrChart_Tong_Hop.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Empty;
            this.xrChart_Tong_Hop.Legend.Name = "Default Legend";
            this.xrChart_Tong_Hop.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            this.xrChart_Tong_Hop.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrChart_Tong_Hop.Name = "xrChart_Tong_Hop";
            this.xrChart_Tong_Hop.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 96F);
            this.xrChart_Tong_Hop.PaletteName = "Foundry";
            bar3DSeriesLabel1.ShowForZeroValues = true;
            series1.Label = bar3DSeriesLabel1;
            series1.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            series1.Name = "seri_chart";
            series1.Points.AddRange(new DevExpress.XtraCharts.SeriesPoint[] {
            seriesPoint1,
            seriesPoint2});
            series1.ShowInLegend = false;
            sideBySideBar3DSeriesView1.BarDepthAuto = false;
            sideBySideBar3DSeriesView1.BarWidth = 0.3D;
            sideBySideBar3DSeriesView1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(73)))), ((int)(((byte)(125)))));
            sideBySideBar3DSeriesView1.FillStyle.FillMode = DevExpress.XtraCharts.FillMode3D.Solid;
            series1.View = sideBySideBar3DSeriesView1;
            this.xrChart_Tong_Hop.SeriesSerializable = new DevExpress.XtraCharts.Series[] {
        series1};
            this.xrChart_Tong_Hop.SeriesTemplate.View = sideBySideBar3DSeriesView2;
            this.xrChart_Tong_Hop.SizeF = new System.Drawing.SizeF(487F, 377F);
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
            this.BottomMargin.HeightF = 3.208287F;
            this.BottomMargin.Name = "BottomMargin";
            this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // bar_chart_nhom_mau_tong_hop
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin});
            this.Margins = new System.Drawing.Printing.Margins(100, 100, 0, 3);
            this.Version = "18.1";
            ((System.ComponentModel.ISupportInitialize)(xyDiagram3D1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(bar3DSeriesLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideBar3DSeriesView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(sideBySideBar3DSeriesView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrChart_Tong_Hop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private DevExpress.XtraReports.UI.XRChart xrChart_Tong_Hop;
    }
}

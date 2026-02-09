using System;
using System.Collections.Generic;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Dml;
using NPOI.OpenXmlFormats.Dml.Chart;
using NPOI.SS.UserModel;
using NPOI.SS.UserModel.Charts;
using NPOI.XSSF.UserModel.Charts;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000047 RID: 71
	public class XSSFChart : POIXMLDocumentPart, IChart, ManuallyPositionable, IChartAxisFactory
	{
		// Token: 0x0600034B RID: 843 RVA: 0x0000F5A1 File Offset: 0x0000D7A1
		public XSSFChart()
		{
			this.CreateChart();
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0000F5BC File Offset: 0x0000D7BC
		protected XSSFChart(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
			XmlDocument xmldoc = POIXMLDocumentPart.ConvertStreamToXml(part.GetInputStream());
			this.chartSpaceDocument = ChartSpaceDocument.Parse(xmldoc, POIXMLDocumentPart.NamespaceManager);
			this.chart = this.chartSpaceDocument.GetChartSpace().chart;
		}

		// Token: 0x0600034D RID: 845 RVA: 0x0000F610 File Offset: 0x0000D810
		private void CreateChart()
		{
			this.chartSpaceDocument = new ChartSpaceDocument();
			this.chart = this.chartSpaceDocument.GetChartSpace().AddNewChart();
			CT_PlotArea ct_PlotArea = this.chart.AddNewPlotArea();
			ct_PlotArea.AddNewLayout();
			this.chart.AddNewPlotVisOnly().val = 1;
			CT_PrintSettings ct_PrintSettings = this.chartSpaceDocument.GetChartSpace().AddNewPrintSettings();
			ct_PrintSettings.AddNewHeaderFooter();
			CT_PageMargins ct_PageMargins = ct_PrintSettings.AddNewPageMargins();
			ct_PageMargins.b = 0.75;
			ct_PageMargins.l = 0.7;
			ct_PageMargins.r = 0.7;
			ct_PageMargins.t = 0.75;
			ct_PageMargins.header = 0.3;
			ct_PageMargins.footer = 0.3;
			ct_PrintSettings.AddNewPageSetup();
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0000F6E2 File Offset: 0x0000D8E2
		internal CT_ChartSpace GetCTChartSpace()
		{
			return this.chartSpaceDocument.GetChartSpace();
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0000F6EF File Offset: 0x0000D8EF
		internal CT_Chart GetCTChart()
		{
			return this.chart;
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0000F6F8 File Offset: 0x0000D8F8
		protected internal override void Commit()
		{
			PackagePart packagePart = base.GetPackagePart();
			this.chartSpaceDocument.Save(packagePart.GetOutputStream());
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0000F71D File Offset: 0x0000D91D
		public XSSFGraphicFrame GetGraphicFrame()
		{
			return this.frame;
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0000F725 File Offset: 0x0000D925
		internal void SetGraphicFrame(XSSFGraphicFrame frame)
		{
			this.frame = frame;
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000353 RID: 851 RVA: 0x0000F72E File Offset: 0x0000D92E
		public IChartDataFactory ChartDataFactory
		{
			get
			{
				return XSSFChartDataFactory.GetInstance();
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000354 RID: 852 RVA: 0x0000F735 File Offset: 0x0000D935
		public IChartAxisFactory ChartAxisFactory
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0000F738 File Offset: 0x0000D938
		public void Plot(IChartData data, params IChartAxis[] axis)
		{
			data.FillChart(this, axis);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0000F744 File Offset: 0x0000D944
		public IValueAxis CreateValueAxis(AxisPosition pos)
		{
			long id = (long)(this.axis.Count + 1);
			XSSFValueAxis xssfvalueAxis = new XSSFValueAxis(this, id, pos);
			if (this.axis.Count == 1)
			{
				IChartAxis chartAxis = this.axis[0];
				chartAxis.CrossAxis(xssfvalueAxis);
				xssfvalueAxis.CrossAxis(chartAxis);
			}
			this.axis.Add(xssfvalueAxis);
			return xssfvalueAxis;
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0000F7A0 File Offset: 0x0000D9A0
		public IChartAxis CreateCategoryAxis(AxisPosition pos)
		{
			long id = (long)(this.axis.Count + 1);
			XSSFCategoryAxis xssfcategoryAxis = new XSSFCategoryAxis(this, id, pos);
			if (this.axis.Count == 1)
			{
				IChartAxis chartAxis = this.axis[0];
				chartAxis.CrossAxis(xssfcategoryAxis);
				xssfcategoryAxis.CrossAxis(chartAxis);
			}
			this.axis.Add(xssfcategoryAxis);
			return xssfcategoryAxis;
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0000F7FB File Offset: 0x0000D9FB
		public List<IChartAxis> GetAxis()
		{
			if (this.axis.Count == 0 && this.HasAxis())
			{
				this.ParseAxis();
			}
			return this.axis;
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0000F81E File Offset: 0x0000DA1E
		public IManualLayout GetManualLayout()
		{
			return new XSSFManualLayout(this);
		}

		// Token: 0x0600035A RID: 858 RVA: 0x0000F826 File Offset: 0x0000DA26
		public bool IsPlotOnlyVisibleCells()
		{
			return this.chart.plotVisOnly.val == 1;
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0000F83E File Offset: 0x0000DA3E
		public void SetPlotOnlyVisibleCells(bool plotVisOnly)
		{
			this.chart.plotVisOnly.val = (plotVisOnly ? 1 : 0);
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600035C RID: 860 RVA: 0x0000F858 File Offset: 0x0000DA58
		public XSSFRichTextString Title
		{
			get
			{
				if (!this.chart.IsSetTitle())
				{
					return null;
				}
				CT_Title title = this.chart.title;
				if (title.tx == null)
				{
					return null;
				}
				if (title.tx.rich == null)
				{
					return null;
				}
				return new XSSFRichTextString(title.tx.rich.ToString());
			}
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0000F8AE File Offset: 0x0000DAAE
		public IChartLegend GetOrCreateLegend()
		{
			return new XSSFChartLegend(this);
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0000F8B6 File Offset: 0x0000DAB6
		public void DeleteLegend()
		{
			if (this.chart.IsSetLegend())
			{
				this.chart.unsetLegend();
			}
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0000F8D0 File Offset: 0x0000DAD0
		private bool HasAxis()
		{
			CT_PlotArea plotArea = this.chart.plotArea;
			int num = ((plotArea.valAx == null) ? 0 : plotArea.valAx.Count) + ((plotArea.catAx == null) ? 0 : plotArea.catAx.Count) + ((plotArea.dateAx == null) ? 0 : plotArea.dateAx.Count) + ((plotArea.serAx == null) ? 0 : plotArea.serAx.Count);
			return num > 0;
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0000F949 File Offset: 0x0000DB49
		private void ParseAxis()
		{
			this.ParseCategoryAxis();
			this.ParseValueAxis();
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0000F958 File Offset: 0x0000DB58
		private void ParseCategoryAxis()
		{
			if (this.chart.plotArea.catAx == null)
			{
				return;
			}
			foreach (CT_CatAx ctCatAx in this.chart.plotArea.catAx)
			{
				this.axis.Add(new XSSFCategoryAxis(this, ctCatAx));
			}
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0000F9D4 File Offset: 0x0000DBD4
		private void ParseValueAxis()
		{
			if (this.chart.plotArea.valAx == null)
			{
				return;
			}
			foreach (CT_ValAx ctValAx in this.chart.plotArea.valAx)
			{
				this.axis.Add(new XSSFValueAxis(this, ctValAx));
			}
		}

		// Token: 0x04000114 RID: 276
		private XSSFGraphicFrame frame;

		// Token: 0x04000115 RID: 277
		private ChartSpaceDocument chartSpaceDocument;

		// Token: 0x04000116 RID: 278
		private CT_Chart chart;

		// Token: 0x04000117 RID: 279
		private List<IChartAxis> axis = new List<IChartAxis>();
	}
}

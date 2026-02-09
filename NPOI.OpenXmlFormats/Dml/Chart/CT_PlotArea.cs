using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000F2 RID: 242
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_PlotArea
	{
		// Token: 0x060008E9 RID: 2281 RVA: 0x0001553C File Offset: 0x0001373C
		public static CT_PlotArea Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PlotArea ct_PlotArea = new CT_PlotArea();
			ct_PlotArea.surfaceChart = new List<CT_SurfaceChart>();
			ct_PlotArea.lineChart = new List<CT_LineChart>();
			ct_PlotArea.bubbleChart = new List<CT_BubbleChart>();
			ct_PlotArea.bar3DChart = new List<CT_Bar3DChart>();
			ct_PlotArea.area3DChart = new List<CT_Area3DChart>();
			ct_PlotArea.doughnutChart = new List<CT_DoughnutChart>();
			ct_PlotArea.pie3DChart = new List<CT_Pie3DChart>();
			ct_PlotArea.line3DChart = new List<CT_Line3DChart>();
			ct_PlotArea.surface3DChart = new List<CT_Surface3DChart>();
			ct_PlotArea.barChart = new List<CT_BarChart>();
			ct_PlotArea.radarChart = new List<CT_RadarChart>();
			ct_PlotArea.areaChart = new List<CT_AreaChart>();
			ct_PlotArea.scatterChart = new List<CT_ScatterChart>();
			ct_PlotArea.ofPieChart = new List<CT_OfPieChart>();
			ct_PlotArea.pieChart = new List<CT_PieChart>();
			ct_PlotArea.stockChart = new List<CT_StockChart>();
			ct_PlotArea.valAx = new List<CT_ValAx>();
			ct_PlotArea.serAx = new List<CT_SerAx>();
			ct_PlotArea.dateAx = new List<CT_DateAx>();
			ct_PlotArea.catAx = new List<CT_CatAx>();
			ct_PlotArea.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "layout")
				{
					ct_PlotArea.layout = CT_Layout.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dTable")
				{
					ct_PlotArea.dTable = CT_DTable.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_PlotArea.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "surfaceChart")
				{
					ct_PlotArea.surfaceChart.Add(CT_SurfaceChart.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "lineChart")
				{
					ct_PlotArea.lineChart.Add(CT_LineChart.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "bubbleChart")
				{
					ct_PlotArea.bubbleChart.Add(CT_BubbleChart.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "bar3DChart")
				{
					ct_PlotArea.bar3DChart.Add(CT_Bar3DChart.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "area3DChart")
				{
					ct_PlotArea.area3DChart.Add(CT_Area3DChart.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "doughnutChart")
				{
					ct_PlotArea.doughnutChart.Add(CT_DoughnutChart.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "pie3DChart")
				{
					ct_PlotArea.pie3DChart.Add(CT_Pie3DChart.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "line3DChart")
				{
					ct_PlotArea.line3DChart.Add(CT_Line3DChart.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "surface3DChart")
				{
					ct_PlotArea.surface3DChart.Add(CT_Surface3DChart.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "barChart")
				{
					ct_PlotArea.barChart.Add(CT_BarChart.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "radarChart")
				{
					ct_PlotArea.radarChart.Add(CT_RadarChart.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "areaChart")
				{
					ct_PlotArea.areaChart.Add(CT_AreaChart.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "scatterChart")
				{
					ct_PlotArea.scatterChart.Add(CT_ScatterChart.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "ofPieChart")
				{
					ct_PlotArea.ofPieChart.Add(CT_OfPieChart.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "pieChart")
				{
					ct_PlotArea.pieChart.Add(CT_PieChart.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "stockChart")
				{
					ct_PlotArea.stockChart.Add(CT_StockChart.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "valAx")
				{
					ct_PlotArea.valAx.Add(CT_ValAx.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "serAx")
				{
					ct_PlotArea.serAx.Add(CT_SerAx.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "dateAx")
				{
					ct_PlotArea.dateAx.Add(CT_DateAx.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "catAx")
				{
					ct_PlotArea.catAx.Add(CT_CatAx.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_PlotArea.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_PlotArea;
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x00015A50 File Offset: 0x00013C50
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.layout != null)
			{
				this.layout.Write(sw, "layout");
			}
			if (this.dTable != null)
			{
				this.dTable.Write(sw, "dTable");
			}
			if (this.surfaceChart != null)
			{
				foreach (CT_SurfaceChart ct_SurfaceChart in this.surfaceChart)
				{
					ct_SurfaceChart.Write(sw, "surfaceChart");
				}
			}
			if (this.bubbleChart != null)
			{
				foreach (CT_BubbleChart ct_BubbleChart in this.bubbleChart)
				{
					ct_BubbleChart.Write(sw, "bubbleChart");
				}
			}
			if (this.bar3DChart != null)
			{
				foreach (CT_Bar3DChart ct_Bar3DChart in this.bar3DChart)
				{
					ct_Bar3DChart.Write(sw, "bar3DChart");
				}
			}
			if (this.area3DChart != null)
			{
				foreach (CT_Area3DChart ct_Area3DChart in this.area3DChart)
				{
					ct_Area3DChart.Write(sw, "area3DChart");
				}
			}
			if (this.doughnutChart != null)
			{
				foreach (CT_DoughnutChart ct_DoughnutChart in this.doughnutChart)
				{
					ct_DoughnutChart.Write(sw, "doughnutChart");
				}
			}
			if (this.pie3DChart != null)
			{
				foreach (CT_Pie3DChart ct_Pie3DChart in this.pie3DChart)
				{
					ct_Pie3DChart.Write(sw, "pie3DChart");
				}
			}
			if (this.line3DChart != null)
			{
				foreach (CT_Line3DChart ct_Line3DChart in this.line3DChart)
				{
					ct_Line3DChart.Write(sw, "line3DChart");
				}
			}
			if (this.surface3DChart != null)
			{
				foreach (CT_Surface3DChart ct_Surface3DChart in this.surface3DChart)
				{
					ct_Surface3DChart.Write(sw, "surface3DChart");
				}
			}
			if (this.barChart != null)
			{
				foreach (CT_BarChart ct_BarChart in this.barChart)
				{
					ct_BarChart.Write(sw, "barChart");
				}
			}
			if (this.lineChart != null)
			{
				foreach (CT_LineChart ct_LineChart in this.lineChart)
				{
					ct_LineChart.Write(sw, "lineChart");
				}
			}
			if (this.radarChart != null)
			{
				foreach (CT_RadarChart ct_RadarChart in this.radarChart)
				{
					ct_RadarChart.Write(sw, "radarChart");
				}
			}
			if (this.areaChart != null)
			{
				foreach (CT_AreaChart ct_AreaChart in this.areaChart)
				{
					ct_AreaChart.Write(sw, "areaChart");
				}
			}
			if (this.scatterChart != null)
			{
				foreach (CT_ScatterChart ct_ScatterChart in this.scatterChart)
				{
					ct_ScatterChart.Write(sw, "scatterChart");
				}
			}
			if (this.ofPieChart != null)
			{
				foreach (CT_OfPieChart ct_OfPieChart in this.ofPieChart)
				{
					ct_OfPieChart.Write(sw, "ofPieChart");
				}
			}
			if (this.pieChart != null)
			{
				foreach (CT_PieChart ct_PieChart in this.pieChart)
				{
					ct_PieChart.Write(sw, "pieChart");
				}
			}
			if (this.stockChart != null)
			{
				foreach (CT_StockChart ct_StockChart in this.stockChart)
				{
					ct_StockChart.Write(sw, "stockChart");
				}
			}
			if (this.serAx != null)
			{
				foreach (CT_SerAx ct_SerAx in this.serAx)
				{
					ct_SerAx.Write(sw, "serAx");
				}
			}
			if (this.dateAx != null)
			{
				foreach (CT_DateAx ct_DateAx in this.dateAx)
				{
					ct_DateAx.Write(sw, "dateAx");
				}
			}
			if (this.catAx != null)
			{
				foreach (CT_CatAx ct_CatAx in this.catAx)
				{
					ct_CatAx.Write(sw, "catAx");
				}
			}
			if (this.valAx != null)
			{
				foreach (CT_ValAx ct_ValAx in this.valAx)
				{
					ct_ValAx.Write(sw, "valAx");
				}
			}
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "spPr");
			}
			if (this.extLst != null)
			{
				foreach (CT_Extension ct_Extension in this.extLst)
				{
					ct_Extension.Write(sw, "extLst");
				}
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x00016288 File Offset: 0x00014488
		public CT_ValAx AddNewValAx()
		{
			if (this.valAxField == null)
			{
				this.valAxField = new List<CT_ValAx>();
			}
			CT_ValAx ct_ValAx = new CT_ValAx();
			this.valAxField.Add(ct_ValAx);
			return ct_ValAx;
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x000162BC File Offset: 0x000144BC
		public CT_SerAx AddNewSerAx()
		{
			if (this.serAxField == null)
			{
				this.serAxField = new List<CT_SerAx>();
			}
			CT_SerAx ct_SerAx = new CT_SerAx();
			this.serAxField.Add(ct_SerAx);
			return ct_SerAx;
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x000162EF File Offset: 0x000144EF
		public bool IsSetLayout()
		{
			return this.layoutField != null;
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x060008EE RID: 2286 RVA: 0x000162FD File Offset: 0x000144FD
		// (set) Token: 0x060008EF RID: 2287 RVA: 0x00016305 File Offset: 0x00014505
		[XmlElement(Order = 0)]
		public CT_Layout layout
		{
			get
			{
				return this.layoutField;
			}
			set
			{
				this.layoutField = value;
			}
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x0001630E File Offset: 0x0001450E
		public CT_Layout AddNewLayout()
		{
			this.layoutField = new CT_Layout();
			return this.layoutField;
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x00016324 File Offset: 0x00014524
		public CT_Pie3DChart AddNewPie3DChart()
		{
			if (this.pie3DChartField == null)
			{
				this.pie3DChartField = new List<CT_Pie3DChart>();
			}
			CT_Pie3DChart ct_Pie3DChart = new CT_Pie3DChart();
			this.pie3DChartField.Add(ct_Pie3DChart);
			return ct_Pie3DChart;
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x00016358 File Offset: 0x00014558
		public CT_ScatterChart AddNewScatterChart()
		{
			if (this.scatterChartField == null)
			{
				this.scatterChartField = new List<CT_ScatterChart>();
			}
			CT_ScatterChart ct_ScatterChart = new CT_ScatterChart();
			this.scatterChartField.Add(ct_ScatterChart);
			return ct_ScatterChart;
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x060008F3 RID: 2291 RVA: 0x0001638B File Offset: 0x0001458B
		// (set) Token: 0x060008F4 RID: 2292 RVA: 0x00016393 File Offset: 0x00014593
		public List<CT_SurfaceChart> surfaceChart
		{
			get
			{
				return this.surfaceChartField;
			}
			set
			{
				this.surfaceChartField = value;
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x060008F5 RID: 2293 RVA: 0x0001639C File Offset: 0x0001459C
		// (set) Token: 0x060008F6 RID: 2294 RVA: 0x000163A4 File Offset: 0x000145A4
		public List<CT_LineChart> lineChart
		{
			get
			{
				return this.lineChartField;
			}
			set
			{
				this.lineChartField = value;
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x060008F7 RID: 2295 RVA: 0x000163AD File Offset: 0x000145AD
		// (set) Token: 0x060008F8 RID: 2296 RVA: 0x000163B5 File Offset: 0x000145B5
		public List<CT_BubbleChart> bubbleChart
		{
			get
			{
				return this.bubbleChartField;
			}
			set
			{
				this.bubbleChartField = value;
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x060008F9 RID: 2297 RVA: 0x000163BE File Offset: 0x000145BE
		// (set) Token: 0x060008FA RID: 2298 RVA: 0x000163C6 File Offset: 0x000145C6
		public List<CT_Bar3DChart> bar3DChart
		{
			get
			{
				return this.bar3DChartField;
			}
			set
			{
				this.bar3DChartField = value;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x060008FB RID: 2299 RVA: 0x000163CF File Offset: 0x000145CF
		// (set) Token: 0x060008FC RID: 2300 RVA: 0x000163D7 File Offset: 0x000145D7
		public List<CT_Area3DChart> area3DChart
		{
			get
			{
				return this.area3DChartField;
			}
			set
			{
				this.area3DChartField = value;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x060008FD RID: 2301 RVA: 0x000163E0 File Offset: 0x000145E0
		// (set) Token: 0x060008FE RID: 2302 RVA: 0x000163E8 File Offset: 0x000145E8
		public List<CT_DoughnutChart> doughnutChart
		{
			get
			{
				return this.doughnutChartField;
			}
			set
			{
				this.doughnutChartField = value;
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x060008FF RID: 2303 RVA: 0x000163F1 File Offset: 0x000145F1
		// (set) Token: 0x06000900 RID: 2304 RVA: 0x000163F9 File Offset: 0x000145F9
		public List<CT_Pie3DChart> pie3DChart
		{
			get
			{
				return this.pie3DChartField;
			}
			set
			{
				this.pie3DChartField = value;
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000901 RID: 2305 RVA: 0x00016402 File Offset: 0x00014602
		// (set) Token: 0x06000902 RID: 2306 RVA: 0x0001640A File Offset: 0x0001460A
		public List<CT_Line3DChart> line3DChart
		{
			get
			{
				return this.line3DChartField;
			}
			set
			{
				this.line3DChartField = value;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000903 RID: 2307 RVA: 0x00016413 File Offset: 0x00014613
		// (set) Token: 0x06000904 RID: 2308 RVA: 0x0001641B File Offset: 0x0001461B
		public List<CT_Surface3DChart> surface3DChart
		{
			get
			{
				return this.surface3DChartField;
			}
			set
			{
				this.surface3DChartField = value;
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000905 RID: 2309 RVA: 0x00016424 File Offset: 0x00014624
		// (set) Token: 0x06000906 RID: 2310 RVA: 0x0001642C File Offset: 0x0001462C
		public List<CT_BarChart> barChart
		{
			get
			{
				return this.barChartField;
			}
			set
			{
				this.barChartField = value;
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000907 RID: 2311 RVA: 0x00016435 File Offset: 0x00014635
		// (set) Token: 0x06000908 RID: 2312 RVA: 0x0001643D File Offset: 0x0001463D
		public List<CT_RadarChart> radarChart
		{
			get
			{
				return this.radarChartField;
			}
			set
			{
				this.radarChartField = value;
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000909 RID: 2313 RVA: 0x00016446 File Offset: 0x00014646
		// (set) Token: 0x0600090A RID: 2314 RVA: 0x0001644E File Offset: 0x0001464E
		public List<CT_AreaChart> areaChart
		{
			get
			{
				return this.areaChartField;
			}
			set
			{
				this.areaChartField = value;
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x0600090B RID: 2315 RVA: 0x00016457 File Offset: 0x00014657
		// (set) Token: 0x0600090C RID: 2316 RVA: 0x0001645F File Offset: 0x0001465F
		public List<CT_ScatterChart> scatterChart
		{
			get
			{
				return this.scatterChartField;
			}
			set
			{
				this.scatterChartField = value;
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x00016468 File Offset: 0x00014668
		// (set) Token: 0x0600090E RID: 2318 RVA: 0x00016470 File Offset: 0x00014670
		public List<CT_OfPieChart> ofPieChart
		{
			get
			{
				return this.ofPieChartField;
			}
			set
			{
				this.ofPieChartField = value;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x00016479 File Offset: 0x00014679
		// (set) Token: 0x06000910 RID: 2320 RVA: 0x00016481 File Offset: 0x00014681
		public List<CT_PieChart> pieChart
		{
			get
			{
				return this.pieChartField;
			}
			set
			{
				this.pieChartField = value;
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x0001648A File Offset: 0x0001468A
		// (set) Token: 0x06000912 RID: 2322 RVA: 0x00016492 File Offset: 0x00014692
		public List<CT_StockChart> stockChart
		{
			get
			{
				return this.stockChartField;
			}
			set
			{
				this.stockChartField = value;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x0001649B File Offset: 0x0001469B
		// (set) Token: 0x06000914 RID: 2324 RVA: 0x000164A3 File Offset: 0x000146A3
		[XmlElement(Order = 21)]
		public List<CT_ValAx> valAx
		{
			get
			{
				return this.valAxField;
			}
			set
			{
				this.valAxField = value;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x000164AC File Offset: 0x000146AC
		// (set) Token: 0x06000916 RID: 2326 RVA: 0x000164B4 File Offset: 0x000146B4
		[XmlElement(Order = 22)]
		public List<CT_SerAx> serAx
		{
			get
			{
				return this.serAxField;
			}
			set
			{
				this.serAxField = value;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x000164BD File Offset: 0x000146BD
		// (set) Token: 0x06000918 RID: 2328 RVA: 0x000164C5 File Offset: 0x000146C5
		[XmlElement(Order = 23)]
		public List<CT_DateAx> dateAx
		{
			get
			{
				return this.dateAxField;
			}
			set
			{
				this.dateAxField = value;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x000164CE File Offset: 0x000146CE
		// (set) Token: 0x0600091A RID: 2330 RVA: 0x000164D6 File Offset: 0x000146D6
		[XmlElement(Order = 24)]
		public List<CT_CatAx> catAx
		{
			get
			{
				return this.catAxField;
			}
			set
			{
				this.catAxField = value;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x000164DF File Offset: 0x000146DF
		// (set) Token: 0x0600091C RID: 2332 RVA: 0x000164E7 File Offset: 0x000146E7
		[XmlElement(Order = 25)]
		public CT_DTable dTable
		{
			get
			{
				return this.dTableField;
			}
			set
			{
				this.dTableField = value;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x0600091D RID: 2333 RVA: 0x000164F0 File Offset: 0x000146F0
		// (set) Token: 0x0600091E RID: 2334 RVA: 0x000164F8 File Offset: 0x000146F8
		[XmlElement(Order = 26)]
		public CT_ShapeProperties spPr
		{
			get
			{
				return this.spPrField;
			}
			set
			{
				this.spPrField = value;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x0600091F RID: 2335 RVA: 0x00016501 File Offset: 0x00014701
		// (set) Token: 0x06000920 RID: 2336 RVA: 0x00016509 File Offset: 0x00014709
		[XmlElement(Order = 27)]
		public List<CT_Extension> extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x00016514 File Offset: 0x00014714
		public CT_LineChart AddNewLineChart()
		{
			CT_LineChart ct_LineChart = new CT_LineChart();
			if (this.lineChartField == null)
			{
				this.lineChartField = new List<CT_LineChart>();
			}
			this.lineChartField.Add(ct_LineChart);
			return ct_LineChart;
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x00016548 File Offset: 0x00014748
		public CT_CatAx AddNewCatAx()
		{
			CT_CatAx ct_CatAx = new CT_CatAx();
			if (this.catAxField == null)
			{
				this.catAxField = new List<CT_CatAx>();
			}
			this.catAxField.Add(ct_CatAx);
			return ct_CatAx;
		}

		// Token: 0x040004E7 RID: 1255
		private CT_Layout layoutField;

		// Token: 0x040004E8 RID: 1256
		private CT_DTable dTableField;

		// Token: 0x040004E9 RID: 1257
		private CT_ShapeProperties spPrField;

		// Token: 0x040004EA RID: 1258
		private List<CT_Extension> extLstField;

		// Token: 0x040004EB RID: 1259
		private List<CT_ValAx> valAxField;

		// Token: 0x040004EC RID: 1260
		private List<CT_SerAx> serAxField;

		// Token: 0x040004ED RID: 1261
		private List<CT_CatAx> catAxField;

		// Token: 0x040004EE RID: 1262
		private List<CT_DateAx> dateAxField;

		// Token: 0x040004EF RID: 1263
		private List<CT_SurfaceChart> surfaceChartField;

		// Token: 0x040004F0 RID: 1264
		private List<CT_LineChart> lineChartField;

		// Token: 0x040004F1 RID: 1265
		private List<CT_BubbleChart> bubbleChartField;

		// Token: 0x040004F2 RID: 1266
		private List<CT_Bar3DChart> bar3DChartField;

		// Token: 0x040004F3 RID: 1267
		private List<CT_Area3DChart> area3DChartField;

		// Token: 0x040004F4 RID: 1268
		private List<CT_DoughnutChart> doughnutChartField;

		// Token: 0x040004F5 RID: 1269
		private List<CT_Pie3DChart> pie3DChartField;

		// Token: 0x040004F6 RID: 1270
		private List<CT_Line3DChart> line3DChartField;

		// Token: 0x040004F7 RID: 1271
		private List<CT_Surface3DChart> surface3DChartField;

		// Token: 0x040004F8 RID: 1272
		private List<CT_BarChart> barChartField;

		// Token: 0x040004F9 RID: 1273
		private List<CT_RadarChart> radarChartField;

		// Token: 0x040004FA RID: 1274
		private List<CT_AreaChart> areaChartField;

		// Token: 0x040004FB RID: 1275
		private List<CT_ScatterChart> scatterChartField;

		// Token: 0x040004FC RID: 1276
		private List<CT_OfPieChart> ofPieChartField;

		// Token: 0x040004FD RID: 1277
		private List<CT_PieChart> pieChartField;

		// Token: 0x040004FE RID: 1278
		private List<CT_StockChart> stockChartField;
	}
}

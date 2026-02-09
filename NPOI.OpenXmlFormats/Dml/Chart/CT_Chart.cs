using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000FA RID: 250
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", ElementName = "chart", IsNullable = true)]
	[Serializable]
	public class CT_Chart
	{
		// Token: 0x0600095D RID: 2397 RVA: 0x00016E94 File Offset: 0x00015094
		public static CT_Chart Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Chart ct_Chart = new CT_Chart();
			ct_Chart.pivotFmts = new List<CT_PivotFmt>();
			ct_Chart.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "title")
				{
					ct_Chart.title = CT_Title.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "autoTitleDeleted")
				{
					ct_Chart.autoTitleDeleted = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "view3D")
				{
					ct_Chart.view3D = CT_View3D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "floor")
				{
					ct_Chart.floor = CT_Surface.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sideWall")
				{
					ct_Chart.sideWall = CT_Surface.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "backWall")
				{
					ct_Chart.backWall = CT_Surface.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "plotArea")
				{
					ct_Chart.plotArea = CT_PlotArea.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "legend")
				{
					ct_Chart.legend = CT_Legend.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "plotVisOnly")
				{
					ct_Chart.plotVisOnly = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dispBlanksAs")
				{
					ct_Chart.dispBlanksAs = CT_DispBlanksAs.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "showDLblsOverMax")
				{
					ct_Chart.showDLblsOverMax = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pivotFmts")
				{
					ct_Chart.pivotFmts.Add(CT_PivotFmt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Chart.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Chart;
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x000170EC File Offset: 0x000152EC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.title != null)
			{
				this.title.Write(sw, "title");
			}
			if (this.autoTitleDeleted != null)
			{
				this.autoTitleDeleted.Write(sw, "autoTitleDeleted");
			}
			if (this.view3D != null)
			{
				this.view3D.Write(sw, "view3D");
			}
			if (this.floor != null)
			{
				this.floor.Write(sw, "floor");
			}
			if (this.sideWall != null)
			{
				this.sideWall.Write(sw, "sideWall");
			}
			if (this.backWall != null)
			{
				this.backWall.Write(sw, "backWall");
			}
			if (this.plotArea != null)
			{
				this.plotArea.Write(sw, "plotArea");
			}
			if (this.legend != null)
			{
				this.legend.Write(sw, "legend");
			}
			if (this.plotVisOnly != null)
			{
				this.plotVisOnly.Write(sw, "plotVisOnly");
			}
			if (this.dispBlanksAs != null)
			{
				this.dispBlanksAs.Write(sw, "dispBlanksAs");
			}
			if (this.showDLblsOverMax != null)
			{
				this.showDLblsOverMax.Write(sw, "showDLblsOverMax");
			}
			if (this.pivotFmts != null)
			{
				foreach (CT_PivotFmt ct_PivotFmt in this.pivotFmts)
				{
					ct_PivotFmt.Write(sw, "pivotFmts");
				}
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

		// Token: 0x0600095F RID: 2399 RVA: 0x000172DC File Offset: 0x000154DC
		public CT_Boolean AddNewPlotVisOnly()
		{
			this.plotVisOnlyField = new CT_Boolean();
			return this.plotVisOnlyField;
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x000172EF File Offset: 0x000154EF
		public CT_PlotArea AddNewPlotArea()
		{
			this.plotAreaField = new CT_PlotArea();
			return this.plotAreaField;
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x00017302 File Offset: 0x00015502
		public bool IsSetTitle()
		{
			return this.titleField != null;
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x00017310 File Offset: 0x00015510
		public bool IsSetLegend()
		{
			return this.legendField != null;
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x0001731E File Offset: 0x0001551E
		public void unsetLegend()
		{
			this.legendField = null;
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x00017327 File Offset: 0x00015527
		public CT_Legend AddNewLegend()
		{
			if (this.legendField == null)
			{
				this.legendField = new CT_Legend();
			}
			return this.legendField;
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000965 RID: 2405 RVA: 0x00017342 File Offset: 0x00015542
		// (set) Token: 0x06000966 RID: 2406 RVA: 0x0001734A File Offset: 0x0001554A
		[XmlElement(Order = 0)]
		public CT_Title title
		{
			get
			{
				return this.titleField;
			}
			set
			{
				this.titleField = value;
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000967 RID: 2407 RVA: 0x00017353 File Offset: 0x00015553
		// (set) Token: 0x06000968 RID: 2408 RVA: 0x0001735B File Offset: 0x0001555B
		[XmlElement(Order = 1)]
		public CT_Boolean autoTitleDeleted
		{
			get
			{
				return this.autoTitleDeletedField;
			}
			set
			{
				this.autoTitleDeletedField = value;
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000969 RID: 2409 RVA: 0x00017364 File Offset: 0x00015564
		// (set) Token: 0x0600096A RID: 2410 RVA: 0x0001736C File Offset: 0x0001556C
		[XmlElement(Order = 2)]
		public List<CT_PivotFmt> pivotFmts
		{
			get
			{
				return this.pivotFmtsField;
			}
			set
			{
				this.pivotFmtsField = value;
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x0600096B RID: 2411 RVA: 0x00017375 File Offset: 0x00015575
		// (set) Token: 0x0600096C RID: 2412 RVA: 0x0001737D File Offset: 0x0001557D
		[XmlElement(Order = 3)]
		public CT_View3D view3D
		{
			get
			{
				return this.view3DField;
			}
			set
			{
				this.view3DField = value;
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x0600096D RID: 2413 RVA: 0x00017386 File Offset: 0x00015586
		// (set) Token: 0x0600096E RID: 2414 RVA: 0x0001738E File Offset: 0x0001558E
		[XmlElement(Order = 4)]
		public CT_Surface floor
		{
			get
			{
				return this.floorField;
			}
			set
			{
				this.floorField = value;
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x0600096F RID: 2415 RVA: 0x00017397 File Offset: 0x00015597
		// (set) Token: 0x06000970 RID: 2416 RVA: 0x0001739F File Offset: 0x0001559F
		[XmlElement(Order = 5)]
		public CT_Surface sideWall
		{
			get
			{
				return this.sideWallField;
			}
			set
			{
				this.sideWallField = value;
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000971 RID: 2417 RVA: 0x000173A8 File Offset: 0x000155A8
		// (set) Token: 0x06000972 RID: 2418 RVA: 0x000173B0 File Offset: 0x000155B0
		[XmlElement(Order = 6)]
		public CT_Surface backWall
		{
			get
			{
				return this.backWallField;
			}
			set
			{
				this.backWallField = value;
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000973 RID: 2419 RVA: 0x000173B9 File Offset: 0x000155B9
		// (set) Token: 0x06000974 RID: 2420 RVA: 0x000173C1 File Offset: 0x000155C1
		[XmlElement(Order = 7)]
		public CT_PlotArea plotArea
		{
			get
			{
				return this.plotAreaField;
			}
			set
			{
				this.plotAreaField = value;
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000975 RID: 2421 RVA: 0x000173CA File Offset: 0x000155CA
		// (set) Token: 0x06000976 RID: 2422 RVA: 0x000173D2 File Offset: 0x000155D2
		[XmlElement(Order = 8)]
		public CT_Legend legend
		{
			get
			{
				return this.legendField;
			}
			set
			{
				this.legendField = value;
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000977 RID: 2423 RVA: 0x000173DB File Offset: 0x000155DB
		// (set) Token: 0x06000978 RID: 2424 RVA: 0x000173E3 File Offset: 0x000155E3
		[XmlElement(Order = 9)]
		public CT_Boolean plotVisOnly
		{
			get
			{
				return this.plotVisOnlyField;
			}
			set
			{
				this.plotVisOnlyField = value;
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000979 RID: 2425 RVA: 0x000173EC File Offset: 0x000155EC
		// (set) Token: 0x0600097A RID: 2426 RVA: 0x000173F4 File Offset: 0x000155F4
		[XmlElement(Order = 10)]
		public CT_DispBlanksAs dispBlanksAs
		{
			get
			{
				return this.dispBlanksAsField;
			}
			set
			{
				this.dispBlanksAsField = value;
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x0600097B RID: 2427 RVA: 0x000173FD File Offset: 0x000155FD
		// (set) Token: 0x0600097C RID: 2428 RVA: 0x00017405 File Offset: 0x00015605
		[XmlElement(Order = 11)]
		public CT_Boolean showDLblsOverMax
		{
			get
			{
				return this.showDLblsOverMaxField;
			}
			set
			{
				this.showDLblsOverMaxField = value;
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x0600097D RID: 2429 RVA: 0x0001740E File Offset: 0x0001560E
		// (set) Token: 0x0600097E RID: 2430 RVA: 0x00017416 File Offset: 0x00015616
		[XmlElement(Order = 12)]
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

		// Token: 0x04000511 RID: 1297
		private CT_Title titleField;

		// Token: 0x04000512 RID: 1298
		private CT_Boolean autoTitleDeletedField;

		// Token: 0x04000513 RID: 1299
		private List<CT_PivotFmt> pivotFmtsField;

		// Token: 0x04000514 RID: 1300
		private CT_View3D view3DField;

		// Token: 0x04000515 RID: 1301
		private CT_Surface floorField;

		// Token: 0x04000516 RID: 1302
		private CT_Surface sideWallField;

		// Token: 0x04000517 RID: 1303
		private CT_Surface backWallField;

		// Token: 0x04000518 RID: 1304
		private CT_PlotArea plotAreaField;

		// Token: 0x04000519 RID: 1305
		private CT_Legend legendField;

		// Token: 0x0400051A RID: 1306
		private CT_Boolean plotVisOnlyField;

		// Token: 0x0400051B RID: 1307
		private CT_DispBlanksAs dispBlanksAsField;

		// Token: 0x0400051C RID: 1308
		private CT_Boolean showDLblsOverMaxField;

		// Token: 0x0400051D RID: 1309
		private List<CT_Extension> extLstField;
	}
}

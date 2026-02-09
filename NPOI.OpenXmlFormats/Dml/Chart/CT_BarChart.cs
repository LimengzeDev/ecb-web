using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x0200001A RID: 26
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_BarChart
	{
		// Token: 0x060000FB RID: 251 RVA: 0x000042B8 File Offset: 0x000024B8
		public static CT_BarChart Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_BarChart ct_BarChart = new CT_BarChart();
			ct_BarChart.ser = new List<CT_BarSer>();
			ct_BarChart.serLines = new List<CT_ChartLines>();
			ct_BarChart.axId = new List<CT_UnsignedInt>();
			ct_BarChart.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "barDir")
				{
					ct_BarChart.barDir = CT_BarDir.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "grouping")
				{
					ct_BarChart.grouping = CT_BarGrouping.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "varyColors")
				{
					ct_BarChart.varyColors = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLbls")
				{
					ct_BarChart.dLbls = CT_DLbls.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "gapWidth")
				{
					ct_BarChart.gapWidth = CT_GapAmount.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "overlap")
				{
					ct_BarChart.overlap = CT_Overlap.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ser")
				{
					ct_BarChart.ser.Add(CT_BarSer.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "serLines")
				{
					ct_BarChart.serLines.Add(CT_ChartLines.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "axId")
				{
					ct_BarChart.axId.Add(CT_UnsignedInt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_BarChart.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_BarChart;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000044C4 File Offset: 0x000026C4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.barDir != null)
			{
				this.barDir.Write(sw, "barDir");
			}
			if (this.grouping != null)
			{
				this.grouping.Write(sw, "grouping");
			}
			if (this.varyColors != null)
			{
				this.varyColors.Write(sw, "varyColors");
			}
			if (this.gapWidth != null)
			{
				this.gapWidth.Write(sw, "gapWidth");
			}
			if (this.overlap != null)
			{
				this.overlap.Write(sw, "overlap");
			}
			if (this.ser != null)
			{
				foreach (CT_BarSer ct_BarSer in this.ser)
				{
					ct_BarSer.Write(sw, "ser");
				}
			}
			if (this.serLines != null)
			{
				foreach (CT_ChartLines ct_ChartLines in this.serLines)
				{
					ct_ChartLines.Write(sw, "serLines");
				}
			}
			if (this.dLbls != null)
			{
				this.dLbls.Write(sw, "dLbls");
			}
			if (this.axId != null)
			{
				foreach (CT_UnsignedInt ct_UnsignedInt in this.axId)
				{
					ct_UnsignedInt.Write(sw, "axId");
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

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000FD RID: 253 RVA: 0x000046D8 File Offset: 0x000028D8
		// (set) Token: 0x060000FE RID: 254 RVA: 0x000046E0 File Offset: 0x000028E0
		[XmlElement(Order = 0)]
		public CT_BarDir barDir
		{
			get
			{
				return this.barDirField;
			}
			set
			{
				this.barDirField = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000FF RID: 255 RVA: 0x000046E9 File Offset: 0x000028E9
		// (set) Token: 0x06000100 RID: 256 RVA: 0x000046F1 File Offset: 0x000028F1
		[XmlElement(Order = 1)]
		public CT_BarGrouping grouping
		{
			get
			{
				return this.groupingField;
			}
			set
			{
				this.groupingField = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000101 RID: 257 RVA: 0x000046FA File Offset: 0x000028FA
		// (set) Token: 0x06000102 RID: 258 RVA: 0x00004702 File Offset: 0x00002902
		[XmlElement(Order = 2)]
		public CT_Boolean varyColors
		{
			get
			{
				return this.varyColorsField;
			}
			set
			{
				this.varyColorsField = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000103 RID: 259 RVA: 0x0000470B File Offset: 0x0000290B
		// (set) Token: 0x06000104 RID: 260 RVA: 0x00004713 File Offset: 0x00002913
		[XmlElement("ser", Order = 3)]
		public List<CT_BarSer> ser
		{
			get
			{
				return this.serField;
			}
			set
			{
				this.serField = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000105 RID: 261 RVA: 0x0000471C File Offset: 0x0000291C
		// (set) Token: 0x06000106 RID: 262 RVA: 0x00004724 File Offset: 0x00002924
		[XmlElement(Order = 4)]
		public CT_DLbls dLbls
		{
			get
			{
				return this.dLblsField;
			}
			set
			{
				this.dLblsField = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000107 RID: 263 RVA: 0x0000472D File Offset: 0x0000292D
		// (set) Token: 0x06000108 RID: 264 RVA: 0x00004735 File Offset: 0x00002935
		[XmlElement(Order = 5)]
		public CT_GapAmount gapWidth
		{
			get
			{
				return this.gapWidthField;
			}
			set
			{
				this.gapWidthField = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000109 RID: 265 RVA: 0x0000473E File Offset: 0x0000293E
		// (set) Token: 0x0600010A RID: 266 RVA: 0x00004746 File Offset: 0x00002946
		[XmlElement(Order = 6)]
		public CT_Overlap overlap
		{
			get
			{
				return this.overlapField;
			}
			set
			{
				this.overlapField = value;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600010B RID: 267 RVA: 0x0000474F File Offset: 0x0000294F
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00004757 File Offset: 0x00002957
		[XmlElement("serLines", Order = 7)]
		public List<CT_ChartLines> serLines
		{
			get
			{
				return this.serLinesField;
			}
			set
			{
				this.serLinesField = value;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00004760 File Offset: 0x00002960
		// (set) Token: 0x0600010E RID: 270 RVA: 0x00004768 File Offset: 0x00002968
		[XmlElement("axId", Order = 8)]
		public List<CT_UnsignedInt> axId
		{
			get
			{
				return this.axIdField;
			}
			set
			{
				this.axIdField = value;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00004771 File Offset: 0x00002971
		// (set) Token: 0x06000110 RID: 272 RVA: 0x00004779 File Offset: 0x00002979
		[XmlArrayItem("ext", IsNullable = false)]
		[XmlArray(Order = 9)]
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

		// Token: 0x0400006B RID: 107
		private CT_BarDir barDirField;

		// Token: 0x0400006C RID: 108
		private CT_BarGrouping groupingField;

		// Token: 0x0400006D RID: 109
		private CT_Boolean varyColorsField;

		// Token: 0x0400006E RID: 110
		private List<CT_BarSer> serField;

		// Token: 0x0400006F RID: 111
		private CT_DLbls dLblsField;

		// Token: 0x04000070 RID: 112
		private CT_GapAmount gapWidthField;

		// Token: 0x04000071 RID: 113
		private CT_Overlap overlapField;

		// Token: 0x04000072 RID: 114
		private List<CT_ChartLines> serLinesField;

		// Token: 0x04000073 RID: 115
		private List<CT_UnsignedInt> axIdField;

		// Token: 0x04000074 RID: 116
		private List<CT_Extension> extLstField;
	}
}

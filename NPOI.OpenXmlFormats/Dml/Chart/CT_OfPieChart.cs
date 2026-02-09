using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x0200002D RID: 45
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_OfPieChart
	{
		// Token: 0x060001CA RID: 458 RVA: 0x00006ADC File Offset: 0x00004CDC
		public static CT_OfPieChart Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_OfPieChart ct_OfPieChart = new CT_OfPieChart();
			ct_OfPieChart.ser = new List<CT_PieSer>();
			ct_OfPieChart.custSplit = new List<CT_UnsignedInt>();
			ct_OfPieChart.serLines = new List<CT_ChartLines>();
			ct_OfPieChart.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "ofPieType")
				{
					ct_OfPieChart.ofPieType = CT_OfPieType.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "varyColors")
				{
					ct_OfPieChart.varyColors = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLbls")
				{
					ct_OfPieChart.dLbls = CT_DLbls.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "gapWidth")
				{
					ct_OfPieChart.gapWidth = CT_GapAmount.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "splitType")
				{
					ct_OfPieChart.splitType = CT_SplitType.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "splitPos")
				{
					ct_OfPieChart.splitPos = CT_Double.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "secondPieSize")
				{
					ct_OfPieChart.secondPieSize = CT_SecondPieSize.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ser")
				{
					ct_OfPieChart.ser.Add(CT_PieSer.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "custSplit")
				{
					ct_OfPieChart.custSplit.Add(CT_UnsignedInt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "serLines")
				{
					ct_OfPieChart.serLines.Add(CT_ChartLines.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_OfPieChart.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_OfPieChart;
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00006D0C File Offset: 0x00004F0C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.ofPieType != null)
			{
				this.ofPieType.Write(sw, "ofPieType");
			}
			if (this.varyColors != null)
			{
				this.varyColors.Write(sw, "varyColors");
			}
			if (this.dLbls != null)
			{
				this.dLbls.Write(sw, "dLbls");
			}
			if (this.gapWidth != null)
			{
				this.gapWidth.Write(sw, "gapWidth");
			}
			if (this.splitType != null)
			{
				this.splitType.Write(sw, "splitType");
			}
			if (this.splitPos != null)
			{
				this.splitPos.Write(sw, "splitPos");
			}
			if (this.secondPieSize != null)
			{
				this.secondPieSize.Write(sw, "secondPieSize");
			}
			if (this.ser != null)
			{
				foreach (CT_PieSer ct_PieSer in this.ser)
				{
					ct_PieSer.Write(sw, "ser");
				}
			}
			if (this.custSplit != null)
			{
				foreach (CT_UnsignedInt ct_UnsignedInt in this.custSplit)
				{
					ct_UnsignedInt.Write(sw, "custSplit");
				}
			}
			if (this.serLines != null)
			{
				foreach (CT_ChartLines ct_ChartLines in this.serLines)
				{
					ct_ChartLines.Write(sw, "serLines");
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

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00006F3C File Offset: 0x0000513C
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00006F44 File Offset: 0x00005144
		[XmlElement(Order = 0)]
		public CT_OfPieType ofPieType
		{
			get
			{
				return this.ofPieTypeField;
			}
			set
			{
				this.ofPieTypeField = value;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00006F4D File Offset: 0x0000514D
		// (set) Token: 0x060001CF RID: 463 RVA: 0x00006F55 File Offset: 0x00005155
		[XmlElement(Order = 1)]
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

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00006F5E File Offset: 0x0000515E
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x00006F66 File Offset: 0x00005166
		[XmlElement("ser", Order = 2)]
		public List<CT_PieSer> ser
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

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x00006F6F File Offset: 0x0000516F
		// (set) Token: 0x060001D3 RID: 467 RVA: 0x00006F77 File Offset: 0x00005177
		[XmlElement(Order = 3)]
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

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x00006F80 File Offset: 0x00005180
		// (set) Token: 0x060001D5 RID: 469 RVA: 0x00006F88 File Offset: 0x00005188
		[XmlElement(Order = 4)]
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

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x00006F91 File Offset: 0x00005191
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x00006F99 File Offset: 0x00005199
		[XmlElement(Order = 5)]
		public CT_SplitType splitType
		{
			get
			{
				return this.splitTypeField;
			}
			set
			{
				this.splitTypeField = value;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x00006FA2 File Offset: 0x000051A2
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x00006FAA File Offset: 0x000051AA
		[XmlElement(Order = 6)]
		public CT_Double splitPos
		{
			get
			{
				return this.splitPosField;
			}
			set
			{
				this.splitPosField = value;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060001DA RID: 474 RVA: 0x00006FB3 File Offset: 0x000051B3
		// (set) Token: 0x060001DB RID: 475 RVA: 0x00006FBB File Offset: 0x000051BB
		[XmlElement(Order = 7)]
		public List<CT_UnsignedInt> custSplit
		{
			get
			{
				return this.custSplitField;
			}
			set
			{
				this.custSplitField = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060001DC RID: 476 RVA: 0x00006FC4 File Offset: 0x000051C4
		// (set) Token: 0x060001DD RID: 477 RVA: 0x00006FCC File Offset: 0x000051CC
		[XmlElement(Order = 8)]
		public CT_SecondPieSize secondPieSize
		{
			get
			{
				return this.secondPieSizeField;
			}
			set
			{
				this.secondPieSizeField = value;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060001DE RID: 478 RVA: 0x00006FD5 File Offset: 0x000051D5
		// (set) Token: 0x060001DF RID: 479 RVA: 0x00006FDD File Offset: 0x000051DD
		[XmlElement("serLines", Order = 9)]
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

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x00006FE6 File Offset: 0x000051E6
		// (set) Token: 0x060001E1 RID: 481 RVA: 0x00006FEE File Offset: 0x000051EE
		[XmlArray(Order = 10)]
		[XmlArrayItem("ext", IsNullable = false)]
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

		// Token: 0x040000CB RID: 203
		private CT_OfPieType ofPieTypeField;

		// Token: 0x040000CC RID: 204
		private CT_Boolean varyColorsField;

		// Token: 0x040000CD RID: 205
		private List<CT_PieSer> serField;

		// Token: 0x040000CE RID: 206
		private CT_DLbls dLblsField;

		// Token: 0x040000CF RID: 207
		private CT_GapAmount gapWidthField;

		// Token: 0x040000D0 RID: 208
		private CT_SplitType splitTypeField;

		// Token: 0x040000D1 RID: 209
		private CT_Double splitPosField;

		// Token: 0x040000D2 RID: 210
		private List<CT_UnsignedInt> custSplitField;

		// Token: 0x040000D3 RID: 211
		private CT_SecondPieSize secondPieSizeField;

		// Token: 0x040000D4 RID: 212
		private List<CT_ChartLines> serLinesField;

		// Token: 0x040000D5 RID: 213
		private List<CT_Extension> extLstField;
	}
}

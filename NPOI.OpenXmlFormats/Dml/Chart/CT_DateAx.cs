using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000B8 RID: 184
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_DateAx
	{
		// Token: 0x060006AC RID: 1708 RVA: 0x0000F8E4 File Offset: 0x0000DAE4
		public static CT_DateAx Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DateAx ct_DateAx = new CT_DateAx();
			ct_DateAx.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "axId")
				{
					ct_DateAx.axId = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "scaling")
				{
					ct_DateAx.scaling = CT_Scaling.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "delete")
				{
					ct_DateAx.delete = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "axPos")
				{
					ct_DateAx.axPos = CT_AxPos.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "majorGridlines")
				{
					ct_DateAx.majorGridlines = CT_ChartLines.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "minorGridlines")
				{
					ct_DateAx.minorGridlines = CT_ChartLines.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "title")
				{
					ct_DateAx.title = CT_Title.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numFmt")
				{
					ct_DateAx.numFmt = CT_NumFmt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "majorTickMark")
				{
					ct_DateAx.majorTickMark = CT_TickMark.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "minorTickMark")
				{
					ct_DateAx.minorTickMark = CT_TickMark.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tickLblPos")
				{
					ct_DateAx.tickLblPos = CT_TickLblPos.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_DateAx.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "txPr")
				{
					ct_DateAx.txPr = CT_TextBody.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "crossAx")
				{
					ct_DateAx.crossAx = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "Item")
				{
					ct_DateAx.Item = new object();
				}
				else if (xmlNode.LocalName == "auto")
				{
					ct_DateAx.auto = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lblOffset")
				{
					ct_DateAx.lblOffset = CT_LblOffset.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "baseTimeUnit")
				{
					ct_DateAx.baseTimeUnit = CT_TimeUnit.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "majorUnit")
				{
					ct_DateAx.majorUnit = CT_AxisUnit.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "majorTimeUnit")
				{
					ct_DateAx.majorTimeUnit = CT_TimeUnit.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "minorUnit")
				{
					ct_DateAx.minorUnit = CT_AxisUnit.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "minorTimeUnit")
				{
					ct_DateAx.minorTimeUnit = CT_TimeUnit.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_DateAx.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_DateAx;
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x0000FC90 File Offset: 0x0000DE90
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.axId != null)
			{
				this.axId.Write(sw, "axId");
			}
			if (this.scaling != null)
			{
				this.scaling.Write(sw, "scaling");
			}
			if (this.delete != null)
			{
				this.delete.Write(sw, "delete");
			}
			if (this.axPos != null)
			{
				this.axPos.Write(sw, "axPos");
			}
			if (this.majorGridlines != null)
			{
				this.majorGridlines.Write(sw, "majorGridlines");
			}
			if (this.minorGridlines != null)
			{
				this.minorGridlines.Write(sw, "minorGridlines");
			}
			if (this.title != null)
			{
				this.title.Write(sw, "title");
			}
			if (this.numFmt != null)
			{
				this.numFmt.Write(sw, "numFmt");
			}
			if (this.majorTickMark != null)
			{
				this.majorTickMark.Write(sw, "majorTickMark");
			}
			if (this.minorTickMark != null)
			{
				this.minorTickMark.Write(sw, "minorTickMark");
			}
			if (this.tickLblPos != null)
			{
				this.tickLblPos.Write(sw, "tickLblPos");
			}
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "spPr");
			}
			if (this.txPr != null)
			{
				this.txPr.Write(sw, "txPr");
			}
			if (this.crossAx != null)
			{
				this.crossAx.Write(sw, "crossAx");
			}
			if (this.Item != null)
			{
				sw.Write("<Item/>");
			}
			if (this.auto != null)
			{
				this.auto.Write(sw, "auto");
			}
			if (this.lblOffset != null)
			{
				this.lblOffset.Write(sw, "lblOffset");
			}
			if (this.baseTimeUnit != null)
			{
				this.baseTimeUnit.Write(sw, "baseTimeUnit");
			}
			if (this.majorUnit != null)
			{
				this.majorUnit.Write(sw, "majorUnit");
			}
			if (this.majorTimeUnit != null)
			{
				this.majorTimeUnit.Write(sw, "majorTimeUnit");
			}
			if (this.minorUnit != null)
			{
				this.minorUnit.Write(sw, "minorUnit");
			}
			if (this.minorTimeUnit != null)
			{
				this.minorTimeUnit.Write(sw, "minorTimeUnit");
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

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x0000FF40 File Offset: 0x0000E140
		// (set) Token: 0x060006AF RID: 1711 RVA: 0x0000FF48 File Offset: 0x0000E148
		[XmlElement(Order = 0)]
		public CT_UnsignedInt axId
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

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x060006B0 RID: 1712 RVA: 0x0000FF51 File Offset: 0x0000E151
		// (set) Token: 0x060006B1 RID: 1713 RVA: 0x0000FF59 File Offset: 0x0000E159
		[XmlElement(Order = 1)]
		public CT_Scaling scaling
		{
			get
			{
				return this.scalingField;
			}
			set
			{
				this.scalingField = value;
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x060006B2 RID: 1714 RVA: 0x0000FF62 File Offset: 0x0000E162
		// (set) Token: 0x060006B3 RID: 1715 RVA: 0x0000FF6A File Offset: 0x0000E16A
		[XmlElement(Order = 2)]
		public CT_Boolean delete
		{
			get
			{
				return this.deleteField;
			}
			set
			{
				this.deleteField = value;
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x0000FF73 File Offset: 0x0000E173
		// (set) Token: 0x060006B5 RID: 1717 RVA: 0x0000FF7B File Offset: 0x0000E17B
		[XmlElement(Order = 3)]
		public CT_AxPos axPos
		{
			get
			{
				return this.axPosField;
			}
			set
			{
				this.axPosField = value;
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x0000FF84 File Offset: 0x0000E184
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x0000FF8C File Offset: 0x0000E18C
		[XmlElement(Order = 4)]
		public CT_ChartLines majorGridlines
		{
			get
			{
				return this.majorGridlinesField;
			}
			set
			{
				this.majorGridlinesField = value;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x0000FF95 File Offset: 0x0000E195
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x0000FF9D File Offset: 0x0000E19D
		[XmlElement(Order = 5)]
		public CT_ChartLines minorGridlines
		{
			get
			{
				return this.minorGridlinesField;
			}
			set
			{
				this.minorGridlinesField = value;
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x0000FFA6 File Offset: 0x0000E1A6
		// (set) Token: 0x060006BB RID: 1723 RVA: 0x0000FFAE File Offset: 0x0000E1AE
		[XmlElement(Order = 6)]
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

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x0000FFB7 File Offset: 0x0000E1B7
		// (set) Token: 0x060006BD RID: 1725 RVA: 0x0000FFBF File Offset: 0x0000E1BF
		[XmlElement(Order = 7)]
		public CT_NumFmt numFmt
		{
			get
			{
				return this.numFmtField;
			}
			set
			{
				this.numFmtField = value;
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x0000FFC8 File Offset: 0x0000E1C8
		// (set) Token: 0x060006BF RID: 1727 RVA: 0x0000FFD0 File Offset: 0x0000E1D0
		[XmlElement(Order = 8)]
		public CT_TickMark majorTickMark
		{
			get
			{
				return this.majorTickMarkField;
			}
			set
			{
				this.majorTickMarkField = value;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x0000FFD9 File Offset: 0x0000E1D9
		// (set) Token: 0x060006C1 RID: 1729 RVA: 0x0000FFE1 File Offset: 0x0000E1E1
		[XmlElement(Order = 9)]
		public CT_TickMark minorTickMark
		{
			get
			{
				return this.minorTickMarkField;
			}
			set
			{
				this.minorTickMarkField = value;
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x0000FFEA File Offset: 0x0000E1EA
		// (set) Token: 0x060006C3 RID: 1731 RVA: 0x0000FFF2 File Offset: 0x0000E1F2
		[XmlElement(Order = 10)]
		public CT_TickLblPos tickLblPos
		{
			get
			{
				return this.tickLblPosField;
			}
			set
			{
				this.tickLblPosField = value;
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x0000FFFB File Offset: 0x0000E1FB
		// (set) Token: 0x060006C5 RID: 1733 RVA: 0x00010003 File Offset: 0x0000E203
		[XmlElement(Order = 11)]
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

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x0001000C File Offset: 0x0000E20C
		// (set) Token: 0x060006C7 RID: 1735 RVA: 0x00010014 File Offset: 0x0000E214
		[XmlElement(Order = 12)]
		public CT_TextBody txPr
		{
			get
			{
				return this.txPrField;
			}
			set
			{
				this.txPrField = value;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x0001001D File Offset: 0x0000E21D
		// (set) Token: 0x060006C9 RID: 1737 RVA: 0x00010025 File Offset: 0x0000E225
		[XmlElement(Order = 13)]
		public CT_UnsignedInt crossAx
		{
			get
			{
				return this.crossAxField;
			}
			set
			{
				this.crossAxField = value;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x0001002E File Offset: 0x0000E22E
		// (set) Token: 0x060006CB RID: 1739 RVA: 0x00010036 File Offset: 0x0000E236
		[XmlElement("crosses", typeof(CT_Crosses), Order = 14)]
		[XmlElement("crossesAt", typeof(CT_Double), Order = 14)]
		public object Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x0001003F File Offset: 0x0000E23F
		// (set) Token: 0x060006CD RID: 1741 RVA: 0x00010047 File Offset: 0x0000E247
		[XmlElement(Order = 15)]
		public CT_Boolean auto
		{
			get
			{
				return this.autoField;
			}
			set
			{
				this.autoField = value;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x00010050 File Offset: 0x0000E250
		// (set) Token: 0x060006CF RID: 1743 RVA: 0x00010058 File Offset: 0x0000E258
		[XmlElement(Order = 16)]
		public CT_LblOffset lblOffset
		{
			get
			{
				return this.lblOffsetField;
			}
			set
			{
				this.lblOffsetField = value;
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060006D0 RID: 1744 RVA: 0x00010061 File Offset: 0x0000E261
		// (set) Token: 0x060006D1 RID: 1745 RVA: 0x00010069 File Offset: 0x0000E269
		[XmlElement(Order = 17)]
		public CT_TimeUnit baseTimeUnit
		{
			get
			{
				return this.baseTimeUnitField;
			}
			set
			{
				this.baseTimeUnitField = value;
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x00010072 File Offset: 0x0000E272
		// (set) Token: 0x060006D3 RID: 1747 RVA: 0x0001007A File Offset: 0x0000E27A
		[XmlElement(Order = 18)]
		public CT_AxisUnit majorUnit
		{
			get
			{
				return this.majorUnitField;
			}
			set
			{
				this.majorUnitField = value;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060006D4 RID: 1748 RVA: 0x00010083 File Offset: 0x0000E283
		// (set) Token: 0x060006D5 RID: 1749 RVA: 0x0001008B File Offset: 0x0000E28B
		[XmlElement(Order = 19)]
		public CT_TimeUnit majorTimeUnit
		{
			get
			{
				return this.majorTimeUnitField;
			}
			set
			{
				this.majorTimeUnitField = value;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060006D6 RID: 1750 RVA: 0x00010094 File Offset: 0x0000E294
		// (set) Token: 0x060006D7 RID: 1751 RVA: 0x0001009C File Offset: 0x0000E29C
		[XmlElement(Order = 20)]
		public CT_AxisUnit minorUnit
		{
			get
			{
				return this.minorUnitField;
			}
			set
			{
				this.minorUnitField = value;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x000100A5 File Offset: 0x0000E2A5
		// (set) Token: 0x060006D9 RID: 1753 RVA: 0x000100AD File Offset: 0x0000E2AD
		[XmlElement(Order = 21)]
		public CT_TimeUnit minorTimeUnit
		{
			get
			{
				return this.minorTimeUnitField;
			}
			set
			{
				this.minorTimeUnitField = value;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x000100B6 File Offset: 0x0000E2B6
		// (set) Token: 0x060006DB RID: 1755 RVA: 0x000100BE File Offset: 0x0000E2BE
		[XmlElement(Order = 22)]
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

		// Token: 0x040003CC RID: 972
		private CT_UnsignedInt axIdField;

		// Token: 0x040003CD RID: 973
		private CT_Scaling scalingField;

		// Token: 0x040003CE RID: 974
		private CT_Boolean deleteField;

		// Token: 0x040003CF RID: 975
		private CT_AxPos axPosField;

		// Token: 0x040003D0 RID: 976
		private CT_ChartLines majorGridlinesField;

		// Token: 0x040003D1 RID: 977
		private CT_ChartLines minorGridlinesField;

		// Token: 0x040003D2 RID: 978
		private CT_Title titleField;

		// Token: 0x040003D3 RID: 979
		private CT_NumFmt numFmtField;

		// Token: 0x040003D4 RID: 980
		private CT_TickMark majorTickMarkField;

		// Token: 0x040003D5 RID: 981
		private CT_TickMark minorTickMarkField;

		// Token: 0x040003D6 RID: 982
		private CT_TickLblPos tickLblPosField;

		// Token: 0x040003D7 RID: 983
		private CT_ShapeProperties spPrField;

		// Token: 0x040003D8 RID: 984
		private CT_TextBody txPrField;

		// Token: 0x040003D9 RID: 985
		private CT_UnsignedInt crossAxField;

		// Token: 0x040003DA RID: 986
		private object itemField;

		// Token: 0x040003DB RID: 987
		private CT_Boolean autoField;

		// Token: 0x040003DC RID: 988
		private CT_LblOffset lblOffsetField;

		// Token: 0x040003DD RID: 989
		private CT_TimeUnit baseTimeUnitField;

		// Token: 0x040003DE RID: 990
		private CT_AxisUnit majorUnitField;

		// Token: 0x040003DF RID: 991
		private CT_TimeUnit majorTimeUnitField;

		// Token: 0x040003E0 RID: 992
		private CT_AxisUnit minorUnitField;

		// Token: 0x040003E1 RID: 993
		private CT_TimeUnit minorTimeUnitField;

		// Token: 0x040003E2 RID: 994
		private List<CT_Extension> extLstField;
	}
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000BD RID: 189
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_CatAx
	{
		// Token: 0x060006EC RID: 1772 RVA: 0x000102E4 File Offset: 0x0000E4E4
		public static CT_CatAx Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CatAx ct_CatAx = new CT_CatAx();
			ct_CatAx.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "axId")
				{
					ct_CatAx.axId = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "scaling")
				{
					ct_CatAx.scaling = CT_Scaling.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "delete")
				{
					ct_CatAx.delete = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "axPos")
				{
					ct_CatAx.axPos = CT_AxPos.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "majorGridlines")
				{
					ct_CatAx.majorGridlines = CT_ChartLines.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "minorGridlines")
				{
					ct_CatAx.minorGridlines = CT_ChartLines.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "title")
				{
					ct_CatAx.title = CT_Title.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numFmt")
				{
					ct_CatAx.numFmt = CT_NumFmt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "majorTickMark")
				{
					ct_CatAx.majorTickMark = CT_TickMark.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "minorTickMark")
				{
					ct_CatAx.minorTickMark = CT_TickMark.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tickLblPos")
				{
					ct_CatAx.tickLblPos = CT_TickLblPos.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_CatAx.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "txPr")
				{
					ct_CatAx.txPr = CT_TextBody.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "crossAx")
				{
					ct_CatAx.crossAx = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "crosses")
				{
					ct_CatAx.crosses = CT_Crosses.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "crossesAt")
				{
					ct_CatAx.crossesAt = CT_Double.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "auto")
				{
					ct_CatAx.auto = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lblAlgn")
				{
					ct_CatAx.lblAlgn = CT_LblAlgn.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lblOffset")
				{
					ct_CatAx.lblOffset = CT_LblOffset.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tickLblSkip")
				{
					ct_CatAx.tickLblSkip = CT_Skip.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tickMarkSkip")
				{
					ct_CatAx.tickMarkSkip = CT_Skip.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "noMultiLvlLbl")
				{
					ct_CatAx.noMultiLvlLbl = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_CatAx.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_CatAx;
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00010694 File Offset: 0x0000E894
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
			if (this.crossesAt != null)
			{
				this.crossesAt.Write(sw, "crossesAt");
			}
			if (this.crosses != null)
			{
				this.crosses.Write(sw, "crosses");
			}
			if (this.auto != null)
			{
				this.auto.Write(sw, "auto");
			}
			if (this.lblAlgn != null)
			{
				this.lblAlgn.Write(sw, "lblAlgn");
			}
			if (this.lblOffset != null)
			{
				this.lblOffset.Write(sw, "lblOffset");
			}
			if (this.tickLblSkip != null)
			{
				this.tickLblSkip.Write(sw, "tickLblSkip");
			}
			if (this.tickMarkSkip != null)
			{
				this.tickMarkSkip.Write(sw, "tickMarkSkip");
			}
			if (this.noMultiLvlLbl != null)
			{
				this.noMultiLvlLbl.Write(sw, "noMultiLvlLbl");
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

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x00010948 File Offset: 0x0000EB48
		// (set) Token: 0x060006EF RID: 1775 RVA: 0x00010950 File Offset: 0x0000EB50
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

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x00010959 File Offset: 0x0000EB59
		// (set) Token: 0x060006F1 RID: 1777 RVA: 0x00010961 File Offset: 0x0000EB61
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

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x0001096A File Offset: 0x0000EB6A
		// (set) Token: 0x060006F3 RID: 1779 RVA: 0x00010972 File Offset: 0x0000EB72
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

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x0001097B File Offset: 0x0000EB7B
		// (set) Token: 0x060006F5 RID: 1781 RVA: 0x00010983 File Offset: 0x0000EB83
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

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x0001098C File Offset: 0x0000EB8C
		// (set) Token: 0x060006F7 RID: 1783 RVA: 0x00010994 File Offset: 0x0000EB94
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

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060006F8 RID: 1784 RVA: 0x0001099D File Offset: 0x0000EB9D
		// (set) Token: 0x060006F9 RID: 1785 RVA: 0x000109A5 File Offset: 0x0000EBA5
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

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x000109AE File Offset: 0x0000EBAE
		// (set) Token: 0x060006FB RID: 1787 RVA: 0x000109B6 File Offset: 0x0000EBB6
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

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060006FC RID: 1788 RVA: 0x000109BF File Offset: 0x0000EBBF
		// (set) Token: 0x060006FD RID: 1789 RVA: 0x000109C7 File Offset: 0x0000EBC7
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

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060006FE RID: 1790 RVA: 0x000109D0 File Offset: 0x0000EBD0
		// (set) Token: 0x060006FF RID: 1791 RVA: 0x000109D8 File Offset: 0x0000EBD8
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

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000700 RID: 1792 RVA: 0x000109E1 File Offset: 0x0000EBE1
		// (set) Token: 0x06000701 RID: 1793 RVA: 0x000109E9 File Offset: 0x0000EBE9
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

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000702 RID: 1794 RVA: 0x000109F2 File Offset: 0x0000EBF2
		// (set) Token: 0x06000703 RID: 1795 RVA: 0x000109FA File Offset: 0x0000EBFA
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

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x00010A03 File Offset: 0x0000EC03
		// (set) Token: 0x06000705 RID: 1797 RVA: 0x00010A0B File Offset: 0x0000EC0B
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

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x00010A14 File Offset: 0x0000EC14
		// (set) Token: 0x06000707 RID: 1799 RVA: 0x00010A1C File Offset: 0x0000EC1C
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

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x00010A25 File Offset: 0x0000EC25
		// (set) Token: 0x06000709 RID: 1801 RVA: 0x00010A2D File Offset: 0x0000EC2D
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

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x00010A36 File Offset: 0x0000EC36
		// (set) Token: 0x0600070B RID: 1803 RVA: 0x00010A3E File Offset: 0x0000EC3E
		[XmlElement(Order = 14)]
		public CT_Double crossesAt
		{
			get
			{
				return this.crossesAtField;
			}
			set
			{
				this.crossesAtField = value;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x0600070C RID: 1804 RVA: 0x00010A47 File Offset: 0x0000EC47
		// (set) Token: 0x0600070D RID: 1805 RVA: 0x00010A4F File Offset: 0x0000EC4F
		[XmlElement(Order = 14)]
		public CT_Crosses crosses
		{
			get
			{
				return this.crossesField;
			}
			set
			{
				this.crossesField = value;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x00010A58 File Offset: 0x0000EC58
		// (set) Token: 0x0600070F RID: 1807 RVA: 0x00010A60 File Offset: 0x0000EC60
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

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000710 RID: 1808 RVA: 0x00010A69 File Offset: 0x0000EC69
		// (set) Token: 0x06000711 RID: 1809 RVA: 0x00010A71 File Offset: 0x0000EC71
		[XmlElement(Order = 16)]
		public CT_LblAlgn lblAlgn
		{
			get
			{
				return this.lblAlgnField;
			}
			set
			{
				this.lblAlgnField = value;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000712 RID: 1810 RVA: 0x00010A7A File Offset: 0x0000EC7A
		// (set) Token: 0x06000713 RID: 1811 RVA: 0x00010A82 File Offset: 0x0000EC82
		[XmlElement(Order = 17)]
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

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000714 RID: 1812 RVA: 0x00010A8B File Offset: 0x0000EC8B
		// (set) Token: 0x06000715 RID: 1813 RVA: 0x00010A93 File Offset: 0x0000EC93
		[XmlElement(Order = 18)]
		public CT_Skip tickLblSkip
		{
			get
			{
				return this.tickLblSkipField;
			}
			set
			{
				this.tickLblSkipField = value;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000716 RID: 1814 RVA: 0x00010A9C File Offset: 0x0000EC9C
		// (set) Token: 0x06000717 RID: 1815 RVA: 0x00010AA4 File Offset: 0x0000ECA4
		[XmlElement(Order = 19)]
		public CT_Skip tickMarkSkip
		{
			get
			{
				return this.tickMarkSkipField;
			}
			set
			{
				this.tickMarkSkipField = value;
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000718 RID: 1816 RVA: 0x00010AAD File Offset: 0x0000ECAD
		// (set) Token: 0x06000719 RID: 1817 RVA: 0x00010AB5 File Offset: 0x0000ECB5
		[XmlElement(Order = 20)]
		public CT_Boolean noMultiLvlLbl
		{
			get
			{
				return this.noMultiLvlLblField;
			}
			set
			{
				this.noMultiLvlLblField = value;
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x00010ABE File Offset: 0x0000ECBE
		// (set) Token: 0x0600071B RID: 1819 RVA: 0x00010AC6 File Offset: 0x0000ECC6
		[XmlElement(Order = 21)]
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

		// Token: 0x0600071C RID: 1820 RVA: 0x00010ACF File Offset: 0x0000ECCF
		public CT_NumFmt AddNewNumFmt()
		{
			this.numFmtField = new CT_NumFmt();
			return this.numFmtField;
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00010AE2 File Offset: 0x0000ECE2
		public bool IsSetNumFmt()
		{
			return this.numFmtField != null;
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00010AF0 File Offset: 0x0000ECF0
		public CT_UnsignedInt AddNewAxId()
		{
			this.axIdField = new CT_UnsignedInt();
			return this.axIdField;
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x00010B03 File Offset: 0x0000ED03
		public CT_AxPos AddNewAxPos()
		{
			this.axPosField = new CT_AxPos();
			return this.axPosField;
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x00010B16 File Offset: 0x0000ED16
		public CT_Scaling AddNewScaling()
		{
			this.scalingField = new CT_Scaling();
			return this.scalingField;
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x00010B29 File Offset: 0x0000ED29
		public CT_Crosses AddNewCrosses()
		{
			this.crossesField = new CT_Crosses();
			return this.crossesField;
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00010B3C File Offset: 0x0000ED3C
		public CT_UnsignedInt AddNewCrossAx()
		{
			this.crossAxField = new CT_UnsignedInt();
			return this.crossAxField;
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x00010B4F File Offset: 0x0000ED4F
		public CT_TickLblPos AddNewTickLblPos()
		{
			this.tickLblPosField = new CT_TickLblPos();
			return this.tickLblPosField;
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x00010B62 File Offset: 0x0000ED62
		public CT_Boolean AddNewDelete()
		{
			this.deleteField = new CT_Boolean();
			return this.deleteField;
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00010B75 File Offset: 0x0000ED75
		public CT_TickMark AddNewMajorTickMark()
		{
			this.majorTickMarkField = new CT_TickMark();
			return this.majorTickMarkField;
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x00010B88 File Offset: 0x0000ED88
		public CT_TickMark AddNewMinorTickMark()
		{
			this.minorTickMarkField = new CT_TickMark();
			return this.minorTickMarkField;
		}

		// Token: 0x040003EA RID: 1002
		private CT_UnsignedInt axIdField;

		// Token: 0x040003EB RID: 1003
		private CT_Scaling scalingField;

		// Token: 0x040003EC RID: 1004
		private CT_Boolean deleteField;

		// Token: 0x040003ED RID: 1005
		private CT_AxPos axPosField;

		// Token: 0x040003EE RID: 1006
		private CT_ChartLines majorGridlinesField;

		// Token: 0x040003EF RID: 1007
		private CT_ChartLines minorGridlinesField;

		// Token: 0x040003F0 RID: 1008
		private CT_Title titleField;

		// Token: 0x040003F1 RID: 1009
		private CT_NumFmt numFmtField;

		// Token: 0x040003F2 RID: 1010
		private CT_TickMark majorTickMarkField;

		// Token: 0x040003F3 RID: 1011
		private CT_TickMark minorTickMarkField;

		// Token: 0x040003F4 RID: 1012
		private CT_TickLblPos tickLblPosField;

		// Token: 0x040003F5 RID: 1013
		private CT_ShapeProperties spPrField;

		// Token: 0x040003F6 RID: 1014
		private CT_TextBody txPrField;

		// Token: 0x040003F7 RID: 1015
		private CT_UnsignedInt crossAxField;

		// Token: 0x040003F8 RID: 1016
		private CT_Boolean autoField;

		// Token: 0x040003F9 RID: 1017
		private CT_LblAlgn lblAlgnField;

		// Token: 0x040003FA RID: 1018
		private CT_LblOffset lblOffsetField;

		// Token: 0x040003FB RID: 1019
		private CT_Skip tickLblSkipField;

		// Token: 0x040003FC RID: 1020
		private CT_Skip tickMarkSkipField;

		// Token: 0x040003FD RID: 1021
		private CT_Boolean noMultiLvlLblField;

		// Token: 0x040003FE RID: 1022
		private List<CT_Extension> extLstField;

		// Token: 0x040003FF RID: 1023
		private CT_Double crossesAtField;

		// Token: 0x04000400 RID: 1024
		private CT_Crosses crossesField;
	}
}

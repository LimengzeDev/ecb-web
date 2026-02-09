using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000C4 RID: 196
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_ValAx
	{
		// Token: 0x06000746 RID: 1862 RVA: 0x00010EBC File Offset: 0x0000F0BC
		public static CT_ValAx Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ValAx ct_ValAx = new CT_ValAx();
			ct_ValAx.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "axId")
				{
					ct_ValAx.axId = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "scaling")
				{
					ct_ValAx.scaling = CT_Scaling.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "delete")
				{
					ct_ValAx.delete = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "axPos")
				{
					ct_ValAx.axPos = CT_AxPos.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "majorGridlines")
				{
					ct_ValAx.majorGridlines = CT_ChartLines.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "minorGridlines")
				{
					ct_ValAx.minorGridlines = CT_ChartLines.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "title")
				{
					ct_ValAx.title = CT_Title.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numFmt")
				{
					ct_ValAx.numFmt = CT_NumFmt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "majorTickMark")
				{
					ct_ValAx.majorTickMark = CT_TickMark.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "minorTickMark")
				{
					ct_ValAx.minorTickMark = CT_TickMark.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tickLblPos")
				{
					ct_ValAx.tickLblPos = CT_TickLblPos.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_ValAx.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "txPr")
				{
					ct_ValAx.txPr = CT_TextBody.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "crossAx")
				{
					ct_ValAx.crossAx = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "crosses")
				{
					ct_ValAx.crosses = CT_Crosses.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "crossesAt")
				{
					ct_ValAx.crossesAt = CT_Double.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "crossBetween")
				{
					ct_ValAx.crossBetween = CT_CrossBetween.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "majorUnit")
				{
					ct_ValAx.majorUnit = CT_AxisUnit.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "minorUnit")
				{
					ct_ValAx.minorUnit = CT_AxisUnit.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dispUnits")
				{
					ct_ValAx.dispUnits = CT_DispUnits.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_ValAx.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_ValAx;
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00011224 File Offset: 0x0000F424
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
			if (this.crosses != null)
			{
				this.crosses.Write(sw, "crosses");
			}
			if (this.crossesAt != null)
			{
				this.crossesAt.Write(sw, "crossesAt");
			}
			if (this.crossBetween != null)
			{
				this.crossBetween.Write(sw, "crossBetween");
			}
			if (this.majorUnit != null)
			{
				this.majorUnit.Write(sw, "majorUnit");
			}
			if (this.minorUnit != null)
			{
				this.minorUnit.Write(sw, "minorUnit");
			}
			if (this.dispUnits != null)
			{
				this.dispUnits.Write(sw, "dispUnits");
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

		// Token: 0x06000748 RID: 1864 RVA: 0x000114A8 File Offset: 0x0000F6A8
		public bool IsSetNumFmt()
		{
			return this.numFmtField != null;
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x000114B6 File Offset: 0x0000F6B6
		public CT_NumFmt AddNewNumFmt()
		{
			this.numFmtField = new CT_NumFmt();
			return this.numFmtField;
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x000114C9 File Offset: 0x0000F6C9
		public CT_Crosses AddNewCrosses()
		{
			this.crossesField = new CT_Crosses();
			return this.crossesField;
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x000114DC File Offset: 0x0000F6DC
		public CT_UnsignedInt AddNewAxId()
		{
			this.axIdField = new CT_UnsignedInt();
			return this.axIdField;
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x000114EF File Offset: 0x0000F6EF
		public CT_AxPos AddNewAxPos()
		{
			this.axPosField = new CT_AxPos();
			return this.axPosField;
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x00011502 File Offset: 0x0000F702
		public CT_Scaling AddNewScaling()
		{
			this.scalingField = new CT_Scaling();
			return this.scalingField;
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00011515 File Offset: 0x0000F715
		public CT_CrossBetween AddNewCrossBetween()
		{
			this.crossBetweenField = new CT_CrossBetween();
			return this.crossBetweenField;
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x00011528 File Offset: 0x0000F728
		public CT_UnsignedInt AddNewCrossAx()
		{
			this.crossAxField = new CT_UnsignedInt();
			return this.crossAxField;
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x0001153B File Offset: 0x0000F73B
		public CT_TickLblPos AddNewTickLblPos()
		{
			this.tickLblPosField = new CT_TickLblPos();
			return this.tickLblPosField;
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x0001154E File Offset: 0x0000F74E
		// (set) Token: 0x06000752 RID: 1874 RVA: 0x00011556 File Offset: 0x0000F756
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

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000753 RID: 1875 RVA: 0x0001155F File Offset: 0x0000F75F
		// (set) Token: 0x06000754 RID: 1876 RVA: 0x00011567 File Offset: 0x0000F767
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

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000755 RID: 1877 RVA: 0x00011570 File Offset: 0x0000F770
		// (set) Token: 0x06000756 RID: 1878 RVA: 0x00011578 File Offset: 0x0000F778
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

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000757 RID: 1879 RVA: 0x00011581 File Offset: 0x0000F781
		// (set) Token: 0x06000758 RID: 1880 RVA: 0x00011589 File Offset: 0x0000F789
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

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000759 RID: 1881 RVA: 0x00011592 File Offset: 0x0000F792
		// (set) Token: 0x0600075A RID: 1882 RVA: 0x0001159A File Offset: 0x0000F79A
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

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x000115A3 File Offset: 0x0000F7A3
		// (set) Token: 0x0600075C RID: 1884 RVA: 0x000115AB File Offset: 0x0000F7AB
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

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x0600075D RID: 1885 RVA: 0x000115B4 File Offset: 0x0000F7B4
		// (set) Token: 0x0600075E RID: 1886 RVA: 0x000115BC File Offset: 0x0000F7BC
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

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x0600075F RID: 1887 RVA: 0x000115C5 File Offset: 0x0000F7C5
		// (set) Token: 0x06000760 RID: 1888 RVA: 0x000115CD File Offset: 0x0000F7CD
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

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000761 RID: 1889 RVA: 0x000115D6 File Offset: 0x0000F7D6
		// (set) Token: 0x06000762 RID: 1890 RVA: 0x000115DE File Offset: 0x0000F7DE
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

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000763 RID: 1891 RVA: 0x000115E7 File Offset: 0x0000F7E7
		// (set) Token: 0x06000764 RID: 1892 RVA: 0x000115EF File Offset: 0x0000F7EF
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

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000765 RID: 1893 RVA: 0x000115F8 File Offset: 0x0000F7F8
		// (set) Token: 0x06000766 RID: 1894 RVA: 0x00011600 File Offset: 0x0000F800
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

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x00011609 File Offset: 0x0000F809
		// (set) Token: 0x06000768 RID: 1896 RVA: 0x00011611 File Offset: 0x0000F811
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

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x0001161A File Offset: 0x0000F81A
		// (set) Token: 0x0600076A RID: 1898 RVA: 0x00011622 File Offset: 0x0000F822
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

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x0600076B RID: 1899 RVA: 0x0001162B File Offset: 0x0000F82B
		// (set) Token: 0x0600076C RID: 1900 RVA: 0x00011633 File Offset: 0x0000F833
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

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x0600076D RID: 1901 RVA: 0x0001163C File Offset: 0x0000F83C
		// (set) Token: 0x0600076E RID: 1902 RVA: 0x00011644 File Offset: 0x0000F844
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

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x0600076F RID: 1903 RVA: 0x0001164D File Offset: 0x0000F84D
		// (set) Token: 0x06000770 RID: 1904 RVA: 0x00011655 File Offset: 0x0000F855
		[XmlElement(Order = 15)]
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

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x0001165E File Offset: 0x0000F85E
		// (set) Token: 0x06000772 RID: 1906 RVA: 0x00011666 File Offset: 0x0000F866
		[XmlElement(Order = 16)]
		public CT_CrossBetween crossBetween
		{
			get
			{
				return this.crossBetweenField;
			}
			set
			{
				this.crossBetweenField = value;
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000773 RID: 1907 RVA: 0x0001166F File Offset: 0x0000F86F
		// (set) Token: 0x06000774 RID: 1908 RVA: 0x00011677 File Offset: 0x0000F877
		[XmlElement(Order = 17)]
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

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000775 RID: 1909 RVA: 0x00011680 File Offset: 0x0000F880
		// (set) Token: 0x06000776 RID: 1910 RVA: 0x00011688 File Offset: 0x0000F888
		[XmlElement(Order = 18)]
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

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000777 RID: 1911 RVA: 0x00011691 File Offset: 0x0000F891
		// (set) Token: 0x06000778 RID: 1912 RVA: 0x00011699 File Offset: 0x0000F899
		[XmlElement(Order = 19)]
		public CT_DispUnits dispUnits
		{
			get
			{
				return this.dispUnitsField;
			}
			set
			{
				this.dispUnitsField = value;
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x000116A2 File Offset: 0x0000F8A2
		// (set) Token: 0x0600077A RID: 1914 RVA: 0x000116AA File Offset: 0x0000F8AA
		[XmlElement(Order = 20)]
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

		// Token: 0x0600077B RID: 1915 RVA: 0x000116B3 File Offset: 0x0000F8B3
		public CT_Boolean AddNewDelete()
		{
			this.deleteField = new CT_Boolean();
			return this.deleteField;
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x000116C6 File Offset: 0x0000F8C6
		public CT_TickMark AddNewMajorTickMark()
		{
			this.majorTickMarkField = new CT_TickMark();
			return this.majorTickMarkField;
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x000116D9 File Offset: 0x0000F8D9
		public CT_TickMark AddNewMinorTickMark()
		{
			this.minorTickMarkField = new CT_TickMark();
			return this.minorTickMarkField;
		}

		// Token: 0x04000418 RID: 1048
		private CT_UnsignedInt axIdField;

		// Token: 0x04000419 RID: 1049
		private CT_Scaling scalingField;

		// Token: 0x0400041A RID: 1050
		private CT_Boolean deleteField;

		// Token: 0x0400041B RID: 1051
		private CT_AxPos axPosField;

		// Token: 0x0400041C RID: 1052
		private CT_ChartLines majorGridlinesField;

		// Token: 0x0400041D RID: 1053
		private CT_ChartLines minorGridlinesField;

		// Token: 0x0400041E RID: 1054
		private CT_Title titleField;

		// Token: 0x0400041F RID: 1055
		private CT_NumFmt numFmtField;

		// Token: 0x04000420 RID: 1056
		private CT_TickMark majorTickMarkField;

		// Token: 0x04000421 RID: 1057
		private CT_TickMark minorTickMarkField;

		// Token: 0x04000422 RID: 1058
		private CT_TickLblPos tickLblPosField;

		// Token: 0x04000423 RID: 1059
		private CT_ShapeProperties spPrField;

		// Token: 0x04000424 RID: 1060
		private CT_TextBody txPrField;

		// Token: 0x04000425 RID: 1061
		private CT_UnsignedInt crossAxField;

		// Token: 0x04000426 RID: 1062
		private CT_CrossBetween crossBetweenField;

		// Token: 0x04000427 RID: 1063
		private CT_AxisUnit majorUnitField;

		// Token: 0x04000428 RID: 1064
		private CT_AxisUnit minorUnitField;

		// Token: 0x04000429 RID: 1065
		private CT_DispUnits dispUnitsField;

		// Token: 0x0400042A RID: 1066
		private List<CT_Extension> extLstField;

		// Token: 0x0400042B RID: 1067
		private CT_Crosses crossesField;

		// Token: 0x0400042C RID: 1068
		private CT_Double crossesAtField;
	}
}

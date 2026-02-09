using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000D0 RID: 208
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_DLbl
	{
		// Token: 0x060007E8 RID: 2024 RVA: 0x00012888 File Offset: 0x00010A88
		public static CT_DLbl Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DLbl ct_DLbl = new CT_DLbl();
			ct_DLbl.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "idx")
				{
					ct_DLbl.idx = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "layout")
				{
					ct_DLbl.layout = CT_Layout.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLblPos")
				{
					ct_DLbl.dLblPos = CT_DLblPos.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numFmt")
				{
					ct_DLbl.numFmt = CT_NumFmt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_DLbl.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "txPr")
				{
					ct_DLbl.txPr = CT_TextBody.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "delete")
				{
					ct_DLbl.delete = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "showBubbleSize")
				{
					ct_DLbl.showBubbleSize = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "showCatName")
				{
					ct_DLbl.showCatName = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "showLegendKey")
				{
					ct_DLbl.showLegendKey = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "showPercent")
				{
					ct_DLbl.showPercent = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "showSerName")
				{
					ct_DLbl.showSerName = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "showVal")
				{
					ct_DLbl.showVal = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "separator")
				{
					ct_DLbl.separator = xmlNode.InnerText;
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_DLbl.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_DLbl;
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x00012B18 File Offset: 0x00010D18
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.idx != null)
			{
				this.idx.Write(sw, "idx");
			}
			if (this.layout != null)
			{
				this.layout.Write(sw, "layout");
			}
			if (this.dLblPos != null)
			{
				this.dLblPos.Write(sw, "dLblPos");
			}
			if (this.numFmt != null)
			{
				this.numFmt.Write(sw, "numFmt");
			}
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "spPr");
			}
			if (this.txPr != null)
			{
				this.txPr.Write(sw, "txPr");
			}
			if (this.delete != null)
			{
				this.delete.Write(sw, "delete");
			}
			if (this.showBubbleSize != null)
			{
				this.showBubbleSize.Write(sw, "showBubbleSize");
			}
			if (this.showCatName != null)
			{
				this.showCatName.Write(sw, "showCatName");
			}
			if (this.showLegendKey != null)
			{
				this.showLegendKey.Write(sw, "showLegendKey");
			}
			if (this.showPercent != null)
			{
				this.showPercent.Write(sw, "showPercent");
			}
			if (this.showSerName != null)
			{
				this.showSerName.Write(sw, "showSerName");
			}
			if (this.showVal != null)
			{
				this.showVal.Write(sw, "showVal");
			}
			if (this.separator != null)
			{
				sw.Write(string.Format("<separator>{0}</separator>", this.separator));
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

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060007EA RID: 2026 RVA: 0x00012D08 File Offset: 0x00010F08
		// (set) Token: 0x060007EB RID: 2027 RVA: 0x00012D10 File Offset: 0x00010F10
		[XmlElement(Order = 0)]
		public CT_UnsignedInt idx
		{
			get
			{
				return this.idxField;
			}
			set
			{
				this.idxField = value;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060007EC RID: 2028 RVA: 0x00012D19 File Offset: 0x00010F19
		// (set) Token: 0x060007ED RID: 2029 RVA: 0x00012D21 File Offset: 0x00010F21
		[XmlElement(Order = 1)]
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

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x060007EE RID: 2030 RVA: 0x00012D2A File Offset: 0x00010F2A
		// (set) Token: 0x060007EF RID: 2031 RVA: 0x00012D32 File Offset: 0x00010F32
		[XmlElement(Order = 2)]
		public CT_DLblPos dLblPos
		{
			get
			{
				return this.dLblPosField;
			}
			set
			{
				this.dLblPosField = value;
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060007F0 RID: 2032 RVA: 0x00012D3B File Offset: 0x00010F3B
		// (set) Token: 0x060007F1 RID: 2033 RVA: 0x00012D43 File Offset: 0x00010F43
		[XmlElement(Order = 3)]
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

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060007F2 RID: 2034 RVA: 0x00012D4C File Offset: 0x00010F4C
		// (set) Token: 0x060007F3 RID: 2035 RVA: 0x00012D54 File Offset: 0x00010F54
		[XmlElement(Order = 4)]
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

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x060007F4 RID: 2036 RVA: 0x00012D5D File Offset: 0x00010F5D
		// (set) Token: 0x060007F5 RID: 2037 RVA: 0x00012D65 File Offset: 0x00010F65
		[XmlElement(Order = 5)]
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

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x060007F6 RID: 2038 RVA: 0x00012D6E File Offset: 0x00010F6E
		// (set) Token: 0x060007F7 RID: 2039 RVA: 0x00012D76 File Offset: 0x00010F76
		[XmlElement(Order = 8)]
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

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x060007F8 RID: 2040 RVA: 0x00012D7F File Offset: 0x00010F7F
		// (set) Token: 0x060007F9 RID: 2041 RVA: 0x00012D87 File Offset: 0x00010F87
		[XmlElement(Order = 9)]
		public CT_Boolean showBubbleSize
		{
			get
			{
				return this.showBubbleSizeField;
			}
			set
			{
				this.showBubbleSizeField = value;
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x060007FA RID: 2042 RVA: 0x00012D90 File Offset: 0x00010F90
		// (set) Token: 0x060007FB RID: 2043 RVA: 0x00012D98 File Offset: 0x00010F98
		[XmlElement(Order = 10)]
		public CT_Boolean showCatName
		{
			get
			{
				return this.showCatNameField;
			}
			set
			{
				this.showCatNameField = value;
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x060007FC RID: 2044 RVA: 0x00012DA1 File Offset: 0x00010FA1
		// (set) Token: 0x060007FD RID: 2045 RVA: 0x00012DA9 File Offset: 0x00010FA9
		[XmlElement(Order = 11)]
		public CT_Boolean showLegendKey
		{
			get
			{
				return this.showLegendKeyField;
			}
			set
			{
				this.showLegendKeyField = value;
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x060007FE RID: 2046 RVA: 0x00012DB2 File Offset: 0x00010FB2
		// (set) Token: 0x060007FF RID: 2047 RVA: 0x00012DBA File Offset: 0x00010FBA
		[XmlElement(Order = 12)]
		public CT_Boolean showPercent
		{
			get
			{
				return this.showPercentField;
			}
			set
			{
				this.showPercentField = value;
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000800 RID: 2048 RVA: 0x00012DC3 File Offset: 0x00010FC3
		// (set) Token: 0x06000801 RID: 2049 RVA: 0x00012DCB File Offset: 0x00010FCB
		[XmlElement(Order = 13)]
		public CT_Boolean showSerName
		{
			get
			{
				return this.showSerNameField;
			}
			set
			{
				this.showSerNameField = value;
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000802 RID: 2050 RVA: 0x00012DD4 File Offset: 0x00010FD4
		// (set) Token: 0x06000803 RID: 2051 RVA: 0x00012DDC File Offset: 0x00010FDC
		[XmlElement(Order = 14)]
		public CT_Boolean showVal
		{
			get
			{
				return this.showValField;
			}
			set
			{
				this.showValField = value;
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000804 RID: 2052 RVA: 0x00012DE5 File Offset: 0x00010FE5
		// (set) Token: 0x06000805 RID: 2053 RVA: 0x00012DED File Offset: 0x00010FED
		[XmlElement(Order = 15)]
		public string separator
		{
			get
			{
				return this.separatorField;
			}
			set
			{
				this.separatorField = value;
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x00012DF6 File Offset: 0x00010FF6
		// (set) Token: 0x06000807 RID: 2055 RVA: 0x00012DFE File Offset: 0x00010FFE
		[XmlElement(Order = 18)]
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

		// Token: 0x04000463 RID: 1123
		private CT_UnsignedInt idxField;

		// Token: 0x04000464 RID: 1124
		private string separatorField;

		// Token: 0x04000465 RID: 1125
		private CT_NumFmt numFmtField;

		// Token: 0x04000466 RID: 1126
		private CT_Boolean showBubbleSizeField;

		// Token: 0x04000467 RID: 1127
		private CT_Boolean showCatNameField;

		// Token: 0x04000468 RID: 1128
		private CT_Boolean showLegendKeyField;

		// Token: 0x04000469 RID: 1129
		private CT_Boolean showPercentField;

		// Token: 0x0400046A RID: 1130
		private CT_Boolean showSerNameField;

		// Token: 0x0400046B RID: 1131
		private CT_Boolean showValField;

		// Token: 0x0400046C RID: 1132
		private CT_Boolean deleteField;

		// Token: 0x0400046D RID: 1133
		private CT_DLblPos dLblPosField;

		// Token: 0x0400046E RID: 1134
		private CT_Layout layoutField;

		// Token: 0x0400046F RID: 1135
		private List<CT_Extension> extLstField;

		// Token: 0x04000470 RID: 1136
		private CT_ShapeProperties spPrField;

		// Token: 0x04000471 RID: 1137
		private CT_TextBody txPrField;
	}
}

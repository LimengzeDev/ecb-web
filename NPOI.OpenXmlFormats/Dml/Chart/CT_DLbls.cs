using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000CF RID: 207
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_DLbls
	{
		// Token: 0x060007C7 RID: 1991 RVA: 0x000122B8 File Offset: 0x000104B8
		public static CT_DLbls Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DLbls ct_DLbls = new CT_DLbls();
			ct_DLbls.dLbl = new List<CT_DLbl>();
			ct_DLbls.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "dLblPos")
				{
					ct_DLbls.dLblPos = CT_DLblPos.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numFmt")
				{
					ct_DLbls.numFmt = CT_NumFmt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_DLbls.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "txPr")
				{
					ct_DLbls.txPr = CT_TextBody.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "showBubbleSize")
				{
					ct_DLbls.showBubbleSize = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "showCatName")
				{
					ct_DLbls.showCatName = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "showLegendKey")
				{
					ct_DLbls.showLegendKey = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "showPercent")
				{
					ct_DLbls.showPercent = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "showSerName")
				{
					ct_DLbls.showSerName = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "showVal")
				{
					ct_DLbls.showVal = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "delete")
				{
					ct_DLbls.delete = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "separator")
				{
					ct_DLbls.separator = xmlNode.InnerText;
				}
				else if (xmlNode.LocalName == "showLeaderLines")
				{
					ct_DLbls.showLeaderLines = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLbl")
				{
					ct_DLbls.dLbl.Add(CT_DLbl.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_DLbls.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_DLbls;
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x00012558 File Offset: 0x00010758
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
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
			if (this.showLegendKey != null)
			{
				this.showLegendKey.Write(sw, "showLegendKey");
			}
			if (this.showVal != null)
			{
				this.showVal.Write(sw, "showVal");
			}
			if (this.showCatName != null)
			{
				this.showCatName.Write(sw, "showCatName");
			}
			if (this.showSerName != null)
			{
				this.showSerName.Write(sw, "showSerName");
			}
			if (this.showPercent != null)
			{
				this.showPercent.Write(sw, "showPercent");
			}
			if (this.showBubbleSize != null)
			{
				this.showBubbleSize.Write(sw, "showBubbleSize");
			}
			if (this.delete != null)
			{
				this.delete.Write(sw, "delete");
			}
			if (this.separator != null)
			{
				sw.Write(string.Format("<separator>{0}</separator>", this.separator));
			}
			if (this.showLeaderLines != null)
			{
				this.showLeaderLines.Write(sw, "showLeaderLines");
			}
			if (this.dLbl != null)
			{
				foreach (CT_DLbl ct_DLbl in this.dLbl)
				{
					ct_DLbl.Write(sw, "dLbl");
				}
			}
			if (this.dLblPos != null)
			{
				this.dLblPos.Write(sw, "dLblPos");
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

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x060007C9 RID: 1993 RVA: 0x00012780 File Offset: 0x00010980
		// (set) Token: 0x060007CA RID: 1994 RVA: 0x00012788 File Offset: 0x00010988
		[XmlElement("dLbl", Order = 0)]
		public List<CT_DLbl> dLbl
		{
			get
			{
				return this.dLblField;
			}
			set
			{
				this.dLblField = value;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x060007CB RID: 1995 RVA: 0x00012791 File Offset: 0x00010991
		// (set) Token: 0x060007CC RID: 1996 RVA: 0x00012799 File Offset: 0x00010999
		[XmlElement(Order = 1)]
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

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060007CD RID: 1997 RVA: 0x000127A2 File Offset: 0x000109A2
		// (set) Token: 0x060007CE RID: 1998 RVA: 0x000127AA File Offset: 0x000109AA
		[XmlElement(Order = 2)]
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

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060007CF RID: 1999 RVA: 0x000127B3 File Offset: 0x000109B3
		// (set) Token: 0x060007D0 RID: 2000 RVA: 0x000127BB File Offset: 0x000109BB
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

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060007D1 RID: 2001 RVA: 0x000127C4 File Offset: 0x000109C4
		// (set) Token: 0x060007D2 RID: 2002 RVA: 0x000127CC File Offset: 0x000109CC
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

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060007D3 RID: 2003 RVA: 0x000127D5 File Offset: 0x000109D5
		// (set) Token: 0x060007D4 RID: 2004 RVA: 0x000127DD File Offset: 0x000109DD
		[XmlElement(Order = 8)]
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

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060007D5 RID: 2005 RVA: 0x000127E6 File Offset: 0x000109E6
		// (set) Token: 0x060007D6 RID: 2006 RVA: 0x000127EE File Offset: 0x000109EE
		[XmlElement(Order = 9)]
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

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060007D7 RID: 2007 RVA: 0x000127F7 File Offset: 0x000109F7
		// (set) Token: 0x060007D8 RID: 2008 RVA: 0x000127FF File Offset: 0x000109FF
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

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060007D9 RID: 2009 RVA: 0x00012808 File Offset: 0x00010A08
		// (set) Token: 0x060007DA RID: 2010 RVA: 0x00012810 File Offset: 0x00010A10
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

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060007DB RID: 2011 RVA: 0x00012819 File Offset: 0x00010A19
		// (set) Token: 0x060007DC RID: 2012 RVA: 0x00012821 File Offset: 0x00010A21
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

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060007DD RID: 2013 RVA: 0x0001282A File Offset: 0x00010A2A
		// (set) Token: 0x060007DE RID: 2014 RVA: 0x00012832 File Offset: 0x00010A32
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

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060007DF RID: 2015 RVA: 0x0001283B File Offset: 0x00010A3B
		// (set) Token: 0x060007E0 RID: 2016 RVA: 0x00012843 File Offset: 0x00010A43
		[XmlElement(Order = 15)]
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

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060007E1 RID: 2017 RVA: 0x0001284C File Offset: 0x00010A4C
		// (set) Token: 0x060007E2 RID: 2018 RVA: 0x00012854 File Offset: 0x00010A54
		[XmlElement(Order = 16)]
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

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060007E3 RID: 2019 RVA: 0x0001285D File Offset: 0x00010A5D
		// (set) Token: 0x060007E4 RID: 2020 RVA: 0x00012865 File Offset: 0x00010A65
		[XmlElement(Order = 17)]
		public CT_Boolean showLeaderLines
		{
			get
			{
				return this.showLeaderLinesField;
			}
			set
			{
				this.showLeaderLinesField = value;
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060007E5 RID: 2021 RVA: 0x0001286E File Offset: 0x00010A6E
		// (set) Token: 0x060007E6 RID: 2022 RVA: 0x00012876 File Offset: 0x00010A76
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

		// Token: 0x04000454 RID: 1108
		private List<CT_DLbl> dLblField;

		// Token: 0x04000455 RID: 1109
		private string separatorField;

		// Token: 0x04000456 RID: 1110
		private CT_NumFmt numFmtField;

		// Token: 0x04000457 RID: 1111
		private CT_Boolean showBubbleSizeField;

		// Token: 0x04000458 RID: 1112
		private CT_Boolean showCatNameField;

		// Token: 0x04000459 RID: 1113
		private CT_Boolean showLeaderLinesField;

		// Token: 0x0400045A RID: 1114
		private CT_Boolean showLegendKeyField;

		// Token: 0x0400045B RID: 1115
		private CT_Boolean showPercentField;

		// Token: 0x0400045C RID: 1116
		private CT_Boolean showSerNameField;

		// Token: 0x0400045D RID: 1117
		private CT_Boolean showValField;

		// Token: 0x0400045E RID: 1118
		private CT_Boolean deleteField;

		// Token: 0x0400045F RID: 1119
		private CT_DLblPos dLblPosField;

		// Token: 0x04000460 RID: 1120
		private List<CT_Extension> extLstField;

		// Token: 0x04000461 RID: 1121
		private CT_ShapeProperties spPrField;

		// Token: 0x04000462 RID: 1122
		private CT_TextBody txPrField;
	}
}

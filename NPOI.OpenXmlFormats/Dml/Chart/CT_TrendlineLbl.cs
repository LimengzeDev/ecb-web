using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000D8 RID: 216
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_TrendlineLbl
	{
		// Token: 0x06000838 RID: 2104 RVA: 0x000135AC File Offset: 0x000117AC
		public static CT_TrendlineLbl Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TrendlineLbl ct_TrendlineLbl = new CT_TrendlineLbl();
			ct_TrendlineLbl.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "layout")
				{
					ct_TrendlineLbl.layout = CT_Layout.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tx")
				{
					ct_TrendlineLbl.tx = CT_Tx.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numFmt")
				{
					ct_TrendlineLbl.numFmt = CT_NumFmt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_TrendlineLbl.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "txPr")
				{
					ct_TrendlineLbl.txPr = CT_TextBody.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_TrendlineLbl.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_TrendlineLbl;
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x000136EC File Offset: 0x000118EC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.layout != null)
			{
				this.layout.Write(sw, "layout");
			}
			if (this.tx != null)
			{
				this.tx.Write(sw, "tx");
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
			if (this.extLst != null)
			{
				foreach (CT_Extension ct_Extension in this.extLst)
				{
					ct_Extension.Write(sw, "extLst");
				}
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x0600083A RID: 2106 RVA: 0x000137F8 File Offset: 0x000119F8
		// (set) Token: 0x0600083B RID: 2107 RVA: 0x00013800 File Offset: 0x00011A00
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

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x0600083C RID: 2108 RVA: 0x00013809 File Offset: 0x00011A09
		// (set) Token: 0x0600083D RID: 2109 RVA: 0x00013811 File Offset: 0x00011A11
		[XmlElement(Order = 1)]
		public CT_Tx tx
		{
			get
			{
				return this.txField;
			}
			set
			{
				this.txField = value;
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x0600083E RID: 2110 RVA: 0x0001381A File Offset: 0x00011A1A
		// (set) Token: 0x0600083F RID: 2111 RVA: 0x00013822 File Offset: 0x00011A22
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

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000840 RID: 2112 RVA: 0x0001382B File Offset: 0x00011A2B
		// (set) Token: 0x06000841 RID: 2113 RVA: 0x00013833 File Offset: 0x00011A33
		[XmlElement(Order = 3)]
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

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000842 RID: 2114 RVA: 0x0001383C File Offset: 0x00011A3C
		// (set) Token: 0x06000843 RID: 2115 RVA: 0x00013844 File Offset: 0x00011A44
		[XmlElement(Order = 4)]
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

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000844 RID: 2116 RVA: 0x0001384D File Offset: 0x00011A4D
		// (set) Token: 0x06000845 RID: 2117 RVA: 0x00013855 File Offset: 0x00011A55
		[XmlElement(Order = 5)]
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

		// Token: 0x04000493 RID: 1171
		private CT_Layout layoutField;

		// Token: 0x04000494 RID: 1172
		private CT_Tx txField;

		// Token: 0x04000495 RID: 1173
		private CT_NumFmt numFmtField;

		// Token: 0x04000496 RID: 1174
		private CT_ShapeProperties spPrField;

		// Token: 0x04000497 RID: 1175
		private CT_TextBody txPrField;

		// Token: 0x04000498 RID: 1176
		private List<CT_Extension> extLstField;
	}
}

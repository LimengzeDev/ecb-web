using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000018 RID: 24
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_BubbleSer
	{
		// Token: 0x060000C7 RID: 199 RVA: 0x0000386C File Offset: 0x00001A6C
		public static CT_BubbleSer Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_BubbleSer ct_BubbleSer = new CT_BubbleSer();
			ct_BubbleSer.dPt = new List<CT_DPt>();
			ct_BubbleSer.trendline = new List<CT_Trendline>();
			ct_BubbleSer.errBars = new List<CT_ErrBars>();
			ct_BubbleSer.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "idx")
				{
					ct_BubbleSer.idx = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "order")
				{
					ct_BubbleSer.order = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tx")
				{
					ct_BubbleSer.tx = CT_SerTx.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_BubbleSer.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "invertIfNegative")
				{
					ct_BubbleSer.invertIfNegative = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLbls")
				{
					ct_BubbleSer.dLbls = CT_DLbls.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "xVal")
				{
					ct_BubbleSer.xVal = CT_AxDataSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "yVal")
				{
					ct_BubbleSer.yVal = CT_NumDataSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bubbleSize")
				{
					ct_BubbleSer.bubbleSize = CT_NumDataSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bubble3D")
				{
					ct_BubbleSer.bubble3D = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dPt")
				{
					ct_BubbleSer.dPt.Add(CT_DPt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "trendline")
				{
					ct_BubbleSer.trendline.Add(CT_Trendline.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "errBars")
				{
					ct_BubbleSer.errBars.Add(CT_ErrBars.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_BubbleSer.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_BubbleSer;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00003B08 File Offset: 0x00001D08
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.idx != null)
			{
				this.idx.Write(sw, "idx");
			}
			if (this.order != null)
			{
				this.order.Write(sw, "order");
			}
			if (this.tx != null)
			{
				this.tx.Write(sw, "tx");
			}
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "spPr");
			}
			if (this.invertIfNegative != null)
			{
				this.invertIfNegative.Write(sw, "invertIfNegative");
			}
			if (this.dLbls != null)
			{
				this.dLbls.Write(sw, "dLbls");
			}
			if (this.xVal != null)
			{
				this.xVal.Write(sw, "xVal");
			}
			if (this.yVal != null)
			{
				this.yVal.Write(sw, "yVal");
			}
			if (this.bubbleSize != null)
			{
				this.bubbleSize.Write(sw, "bubbleSize");
			}
			if (this.bubble3D != null)
			{
				this.bubble3D.Write(sw, "bubble3D");
			}
			if (this.dPt != null)
			{
				foreach (CT_DPt ct_DPt in this.dPt)
				{
					ct_DPt.Write(sw, "dPt");
				}
			}
			if (this.trendline != null)
			{
				foreach (CT_Trendline ct_Trendline in this.trendline)
				{
					ct_Trendline.Write(sw, "trendline");
				}
			}
			if (this.errBars != null)
			{
				foreach (CT_ErrBars ct_ErrBars in this.errBars)
				{
					ct_ErrBars.Write(sw, "errBars");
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

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00003D80 File Offset: 0x00001F80
		// (set) Token: 0x060000CA RID: 202 RVA: 0x00003D88 File Offset: 0x00001F88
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

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00003D91 File Offset: 0x00001F91
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00003D99 File Offset: 0x00001F99
		[XmlElement(Order = 1)]
		public CT_UnsignedInt order
		{
			get
			{
				return this.orderField;
			}
			set
			{
				this.orderField = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00003DA2 File Offset: 0x00001FA2
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00003DAA File Offset: 0x00001FAA
		[XmlElement(Order = 2)]
		public CT_SerTx tx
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

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00003DB3 File Offset: 0x00001FB3
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00003DBB File Offset: 0x00001FBB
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

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00003DC4 File Offset: 0x00001FC4
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00003DCC File Offset: 0x00001FCC
		[XmlElement(Order = 4)]
		public CT_Boolean invertIfNegative
		{
			get
			{
				return this.invertIfNegativeField;
			}
			set
			{
				this.invertIfNegativeField = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00003DD5 File Offset: 0x00001FD5
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00003DDD File Offset: 0x00001FDD
		[XmlElement("dPt", Order = 5)]
		public List<CT_DPt> dPt
		{
			get
			{
				return this.dPtField;
			}
			set
			{
				this.dPtField = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00003DE6 File Offset: 0x00001FE6
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00003DEE File Offset: 0x00001FEE
		[XmlElement(Order = 6)]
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

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00003DF7 File Offset: 0x00001FF7
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x00003DFF File Offset: 0x00001FFF
		[XmlElement("trendline", Order = 7)]
		public List<CT_Trendline> trendline
		{
			get
			{
				return this.trendlineField;
			}
			set
			{
				this.trendlineField = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00003E08 File Offset: 0x00002008
		// (set) Token: 0x060000DA RID: 218 RVA: 0x00003E10 File Offset: 0x00002010
		[XmlElement("errBars", Order = 8)]
		public List<CT_ErrBars> errBars
		{
			get
			{
				return this.errBarsField;
			}
			set
			{
				this.errBarsField = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00003E19 File Offset: 0x00002019
		// (set) Token: 0x060000DC RID: 220 RVA: 0x00003E21 File Offset: 0x00002021
		[XmlElement(Order = 9)]
		public CT_AxDataSource xVal
		{
			get
			{
				return this.xValField;
			}
			set
			{
				this.xValField = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00003E2A File Offset: 0x0000202A
		// (set) Token: 0x060000DE RID: 222 RVA: 0x00003E32 File Offset: 0x00002032
		[XmlElement(Order = 10)]
		public CT_NumDataSource yVal
		{
			get
			{
				return this.yValField;
			}
			set
			{
				this.yValField = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00003E3B File Offset: 0x0000203B
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00003E43 File Offset: 0x00002043
		[XmlElement(Order = 11)]
		public CT_NumDataSource bubbleSize
		{
			get
			{
				return this.bubbleSizeField;
			}
			set
			{
				this.bubbleSizeField = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00003E4C File Offset: 0x0000204C
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00003E54 File Offset: 0x00002054
		[XmlElement(Order = 12)]
		public CT_Boolean bubble3D
		{
			get
			{
				return this.bubble3DField;
			}
			set
			{
				this.bubble3DField = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00003E5D File Offset: 0x0000205D
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00003E65 File Offset: 0x00002065
		[XmlElement(Order = 13)]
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

		// Token: 0x04000054 RID: 84
		private CT_UnsignedInt idxField;

		// Token: 0x04000055 RID: 85
		private CT_UnsignedInt orderField;

		// Token: 0x04000056 RID: 86
		private CT_SerTx txField;

		// Token: 0x04000057 RID: 87
		private CT_ShapeProperties spPrField;

		// Token: 0x04000058 RID: 88
		private CT_Boolean invertIfNegativeField;

		// Token: 0x04000059 RID: 89
		private List<CT_DPt> dPtField;

		// Token: 0x0400005A RID: 90
		private CT_DLbls dLblsField;

		// Token: 0x0400005B RID: 91
		private List<CT_Trendline> trendlineField;

		// Token: 0x0400005C RID: 92
		private List<CT_ErrBars> errBarsField;

		// Token: 0x0400005D RID: 93
		private CT_AxDataSource xValField;

		// Token: 0x0400005E RID: 94
		private CT_NumDataSource yValField;

		// Token: 0x0400005F RID: 95
		private CT_NumDataSource bubbleSizeField;

		// Token: 0x04000060 RID: 96
		private CT_Boolean bubble3DField;

		// Token: 0x04000061 RID: 97
		private List<CT_Extension> extLstField;
	}
}

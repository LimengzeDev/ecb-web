using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000013 RID: 19
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_AreaSer
	{
		// Token: 0x06000090 RID: 144 RVA: 0x00002DD4 File Offset: 0x00000FD4
		public static CT_AreaSer Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_AreaSer ct_AreaSer = new CT_AreaSer();
			ct_AreaSer.dPt = new List<CT_DPt>();
			ct_AreaSer.trendline = new List<CT_Trendline>();
			ct_AreaSer.errBars = new List<CT_ErrBars>();
			ct_AreaSer.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "idx")
				{
					ct_AreaSer.idx = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "order")
				{
					ct_AreaSer.order = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tx")
				{
					ct_AreaSer.tx = CT_SerTx.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_AreaSer.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pictureOptions")
				{
					ct_AreaSer.pictureOptions = CT_PictureOptions.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLbls")
				{
					ct_AreaSer.dLbls = CT_DLbls.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cat")
				{
					ct_AreaSer.cat = CT_AxDataSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "val")
				{
					ct_AreaSer.val = CT_NumDataSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dPt")
				{
					ct_AreaSer.dPt.Add(CT_DPt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "trendline")
				{
					ct_AreaSer.trendline.Add(CT_Trendline.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "errBars")
				{
					ct_AreaSer.errBars.Add(CT_ErrBars.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_AreaSer.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_AreaSer;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00003028 File Offset: 0x00001228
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
			if (this.pictureOptions != null)
			{
				this.pictureOptions.Write(sw, "pictureOptions");
			}
			if (this.dLbls != null)
			{
				this.dLbls.Write(sw, "dLbls");
			}
			if (this.cat != null)
			{
				this.cat.Write(sw, "cat");
			}
			if (this.val != null)
			{
				this.val.Write(sw, "val");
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

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00003278 File Offset: 0x00001478
		// (set) Token: 0x06000094 RID: 148 RVA: 0x00003280 File Offset: 0x00001480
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

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00003289 File Offset: 0x00001489
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00003291 File Offset: 0x00001491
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

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000097 RID: 151 RVA: 0x0000329A File Offset: 0x0000149A
		// (set) Token: 0x06000098 RID: 152 RVA: 0x000032A2 File Offset: 0x000014A2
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

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000099 RID: 153 RVA: 0x000032AB File Offset: 0x000014AB
		// (set) Token: 0x0600009A RID: 154 RVA: 0x000032B3 File Offset: 0x000014B3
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

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600009B RID: 155 RVA: 0x000032BC File Offset: 0x000014BC
		// (set) Token: 0x0600009C RID: 156 RVA: 0x000032C4 File Offset: 0x000014C4
		[XmlElement(Order = 4)]
		public CT_PictureOptions pictureOptions
		{
			get
			{
				return this.pictureOptionsField;
			}
			set
			{
				this.pictureOptionsField = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600009D RID: 157 RVA: 0x000032CD File Offset: 0x000014CD
		// (set) Token: 0x0600009E RID: 158 RVA: 0x000032D5 File Offset: 0x000014D5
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

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600009F RID: 159 RVA: 0x000032DE File Offset: 0x000014DE
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x000032E6 File Offset: 0x000014E6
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

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x000032EF File Offset: 0x000014EF
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x000032F7 File Offset: 0x000014F7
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

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00003300 File Offset: 0x00001500
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00003308 File Offset: 0x00001508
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

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00003311 File Offset: 0x00001511
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00003319 File Offset: 0x00001519
		[XmlElement(Order = 9)]
		public CT_AxDataSource cat
		{
			get
			{
				return this.catField;
			}
			set
			{
				this.catField = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00003322 File Offset: 0x00001522
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x0000332A File Offset: 0x0000152A
		[XmlElement(Order = 10)]
		public CT_NumDataSource val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00003333 File Offset: 0x00001533
		// (set) Token: 0x060000AA RID: 170 RVA: 0x0000333B File Offset: 0x0000153B
		[XmlElement(Order = 11)]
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

		// Token: 0x0400003C RID: 60
		private CT_UnsignedInt idxField;

		// Token: 0x0400003D RID: 61
		private CT_UnsignedInt orderField;

		// Token: 0x0400003E RID: 62
		private CT_SerTx txField;

		// Token: 0x0400003F RID: 63
		private CT_ShapeProperties spPrField;

		// Token: 0x04000040 RID: 64
		private CT_PictureOptions pictureOptionsField;

		// Token: 0x04000041 RID: 65
		private List<CT_DPt> dPtField;

		// Token: 0x04000042 RID: 66
		private CT_DLbls dLblsField;

		// Token: 0x04000043 RID: 67
		private List<CT_Trendline> trendlineField;

		// Token: 0x04000044 RID: 68
		private List<CT_ErrBars> errBarsField;

		// Token: 0x04000045 RID: 69
		private CT_AxDataSource catField;

		// Token: 0x04000046 RID: 70
		private CT_NumDataSource valField;

		// Token: 0x04000047 RID: 71
		private List<CT_Extension> extLstField;
	}
}

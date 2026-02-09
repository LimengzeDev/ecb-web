using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x0200001F RID: 31
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_BarSer
	{
		// Token: 0x0600011C RID: 284 RVA: 0x00004934 File Offset: 0x00002B34
		public static CT_BarSer Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_BarSer ct_BarSer = new CT_BarSer();
			ct_BarSer.dPt = new List<CT_DPt>();
			ct_BarSer.trendline = new List<CT_Trendline>();
			ct_BarSer.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "idx")
				{
					ct_BarSer.idx = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "order")
				{
					ct_BarSer.order = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tx")
				{
					ct_BarSer.tx = CT_SerTx.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_BarSer.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "invertIfNegative")
				{
					ct_BarSer.invertIfNegative = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pictureOptions")
				{
					ct_BarSer.pictureOptions = CT_PictureOptions.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLbls")
				{
					ct_BarSer.dLbls = CT_DLbls.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "errBars")
				{
					ct_BarSer.errBars = CT_ErrBars.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cat")
				{
					ct_BarSer.cat = CT_AxDataSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "val")
				{
					ct_BarSer.val = CT_NumDataSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "shape")
				{
					ct_BarSer.shape = CT_Shape.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dPt")
				{
					ct_BarSer.dPt.Add(CT_DPt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "trendline")
				{
					ct_BarSer.trendline.Add(CT_Trendline.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_BarSer.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_BarSer;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00004BC0 File Offset: 0x00002DC0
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
			if (this.pictureOptions != null)
			{
				this.pictureOptions.Write(sw, "pictureOptions");
			}
			if (this.dLbls != null)
			{
				this.dLbls.Write(sw, "dLbls");
			}
			if (this.errBars != null)
			{
				this.errBars.Write(sw, "errBars");
			}
			if (this.cat != null)
			{
				this.cat.Write(sw, "cat");
			}
			if (this.val != null)
			{
				this.val.Write(sw, "val");
			}
			if (this.shape != null)
			{
				this.shape.Write(sw, "shape");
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
			if (this.extLst != null)
			{
				foreach (CT_Extension ct_Extension in this.extLst)
				{
					ct_Extension.Write(sw, "extLst");
				}
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00004E00 File Offset: 0x00003000
		// (set) Token: 0x0600011F RID: 287 RVA: 0x00004E08 File Offset: 0x00003008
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

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00004E11 File Offset: 0x00003011
		// (set) Token: 0x06000121 RID: 289 RVA: 0x00004E19 File Offset: 0x00003019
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

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00004E22 File Offset: 0x00003022
		// (set) Token: 0x06000123 RID: 291 RVA: 0x00004E2A File Offset: 0x0000302A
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

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00004E33 File Offset: 0x00003033
		// (set) Token: 0x06000125 RID: 293 RVA: 0x00004E3B File Offset: 0x0000303B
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

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00004E44 File Offset: 0x00003044
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00004E4C File Offset: 0x0000304C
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

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00004E55 File Offset: 0x00003055
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00004E5D File Offset: 0x0000305D
		[XmlElement(Order = 5)]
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

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00004E66 File Offset: 0x00003066
		// (set) Token: 0x0600012B RID: 299 RVA: 0x00004E6E File Offset: 0x0000306E
		[XmlElement("dPt", Order = 6)]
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

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00004E77 File Offset: 0x00003077
		// (set) Token: 0x0600012D RID: 301 RVA: 0x00004E7F File Offset: 0x0000307F
		[XmlElement(Order = 7)]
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

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00004E88 File Offset: 0x00003088
		// (set) Token: 0x0600012F RID: 303 RVA: 0x00004E90 File Offset: 0x00003090
		[XmlElement("trendline", Order = 8)]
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

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00004E99 File Offset: 0x00003099
		// (set) Token: 0x06000131 RID: 305 RVA: 0x00004EA1 File Offset: 0x000030A1
		[XmlElement(Order = 9)]
		public CT_ErrBars errBars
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

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00004EAA File Offset: 0x000030AA
		// (set) Token: 0x06000133 RID: 307 RVA: 0x00004EB2 File Offset: 0x000030B2
		[XmlElement(Order = 10)]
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

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00004EBB File Offset: 0x000030BB
		// (set) Token: 0x06000135 RID: 309 RVA: 0x00004EC3 File Offset: 0x000030C3
		[XmlElement(Order = 11)]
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

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00004ECC File Offset: 0x000030CC
		// (set) Token: 0x06000137 RID: 311 RVA: 0x00004ED4 File Offset: 0x000030D4
		[XmlElement(Order = 12)]
		public CT_Shape shape
		{
			get
			{
				return this.shapeField;
			}
			set
			{
				this.shapeField = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00004EDD File Offset: 0x000030DD
		// (set) Token: 0x06000139 RID: 313 RVA: 0x00004EE5 File Offset: 0x000030E5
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

		// Token: 0x0400007F RID: 127
		private CT_UnsignedInt idxField;

		// Token: 0x04000080 RID: 128
		private CT_UnsignedInt orderField;

		// Token: 0x04000081 RID: 129
		private CT_SerTx txField;

		// Token: 0x04000082 RID: 130
		private CT_ShapeProperties spPrField;

		// Token: 0x04000083 RID: 131
		private CT_Boolean invertIfNegativeField;

		// Token: 0x04000084 RID: 132
		private CT_PictureOptions pictureOptionsField;

		// Token: 0x04000085 RID: 133
		private List<CT_DPt> dPtField;

		// Token: 0x04000086 RID: 134
		private CT_DLbls dLblsField;

		// Token: 0x04000087 RID: 135
		private List<CT_Trendline> trendlineField;

		// Token: 0x04000088 RID: 136
		private CT_ErrBars errBarsField;

		// Token: 0x04000089 RID: 137
		private CT_AxDataSource catField;

		// Token: 0x0400008A RID: 138
		private CT_NumDataSource valField;

		// Token: 0x0400008B RID: 139
		private CT_Shape shapeField;

		// Token: 0x0400008C RID: 140
		private List<CT_Extension> extLstField;
	}
}

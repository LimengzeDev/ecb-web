using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000035 RID: 53
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_LineSer
	{
		// Token: 0x06000244 RID: 580 RVA: 0x00008318 File Offset: 0x00006518
		public static CT_LineSer Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LineSer ct_LineSer = new CT_LineSer();
			ct_LineSer.dPt = new List<CT_DPt>();
			ct_LineSer.trendline = new List<CT_Trendline>();
			ct_LineSer.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "idx")
				{
					ct_LineSer.idx = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "order")
				{
					ct_LineSer.order = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tx")
				{
					ct_LineSer.tx = CT_SerTx.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_LineSer.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "marker")
				{
					ct_LineSer.marker = CT_Marker.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLbls")
				{
					ct_LineSer.dLbls = CT_DLbls.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "errBars")
				{
					ct_LineSer.errBars = CT_ErrBars.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cat")
				{
					ct_LineSer.cat = CT_AxDataSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "val")
				{
					ct_LineSer.val = CT_NumDataSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "smooth")
				{
					ct_LineSer.smooth = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dPt")
				{
					ct_LineSer.dPt.Add(CT_DPt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "trendline")
				{
					ct_LineSer.trendline.Add(CT_Trendline.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_LineSer.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_LineSer;
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00008580 File Offset: 0x00006780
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
			if (this.marker != null)
			{
				this.marker.Write(sw, "marker");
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
			if (this.smooth != null)
			{
				this.smooth.Write(sw, "smooth");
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

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000246 RID: 582 RVA: 0x000087A8 File Offset: 0x000069A8
		// (set) Token: 0x06000247 RID: 583 RVA: 0x000087B0 File Offset: 0x000069B0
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

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000248 RID: 584 RVA: 0x000087B9 File Offset: 0x000069B9
		// (set) Token: 0x06000249 RID: 585 RVA: 0x000087C1 File Offset: 0x000069C1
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

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600024A RID: 586 RVA: 0x000087CA File Offset: 0x000069CA
		// (set) Token: 0x0600024B RID: 587 RVA: 0x000087D2 File Offset: 0x000069D2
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

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x0600024C RID: 588 RVA: 0x000087DB File Offset: 0x000069DB
		// (set) Token: 0x0600024D RID: 589 RVA: 0x000087E3 File Offset: 0x000069E3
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

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600024E RID: 590 RVA: 0x000087EC File Offset: 0x000069EC
		// (set) Token: 0x0600024F RID: 591 RVA: 0x000087F4 File Offset: 0x000069F4
		[XmlElement(Order = 4)]
		public CT_Marker marker
		{
			get
			{
				return this.markerField;
			}
			set
			{
				this.markerField = value;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000250 RID: 592 RVA: 0x000087FD File Offset: 0x000069FD
		// (set) Token: 0x06000251 RID: 593 RVA: 0x00008805 File Offset: 0x00006A05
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

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000252 RID: 594 RVA: 0x0000880E File Offset: 0x00006A0E
		// (set) Token: 0x06000253 RID: 595 RVA: 0x00008816 File Offset: 0x00006A16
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

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000254 RID: 596 RVA: 0x0000881F File Offset: 0x00006A1F
		// (set) Token: 0x06000255 RID: 597 RVA: 0x00008827 File Offset: 0x00006A27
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

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000256 RID: 598 RVA: 0x00008830 File Offset: 0x00006A30
		// (set) Token: 0x06000257 RID: 599 RVA: 0x00008838 File Offset: 0x00006A38
		[XmlElement(Order = 8)]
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

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000258 RID: 600 RVA: 0x00008841 File Offset: 0x00006A41
		// (set) Token: 0x06000259 RID: 601 RVA: 0x00008849 File Offset: 0x00006A49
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

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600025A RID: 602 RVA: 0x00008852 File Offset: 0x00006A52
		// (set) Token: 0x0600025B RID: 603 RVA: 0x0000885A File Offset: 0x00006A5A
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

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600025C RID: 604 RVA: 0x00008863 File Offset: 0x00006A63
		// (set) Token: 0x0600025D RID: 605 RVA: 0x0000886B File Offset: 0x00006A6B
		[XmlElement(Order = 11)]
		public CT_Boolean smooth
		{
			get
			{
				return this.smoothField;
			}
			set
			{
				this.smoothField = value;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600025E RID: 606 RVA: 0x00008874 File Offset: 0x00006A74
		// (set) Token: 0x0600025F RID: 607 RVA: 0x0000887C File Offset: 0x00006A7C
		[XmlElement(Order = 12)]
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

		// Token: 0x06000260 RID: 608 RVA: 0x00008885 File Offset: 0x00006A85
		public CT_UnsignedInt AddNewIdx()
		{
			this.idxField = new CT_UnsignedInt();
			return this.idxField;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00008898 File Offset: 0x00006A98
		public CT_UnsignedInt AddNewOrder()
		{
			this.orderField = new CT_UnsignedInt();
			return this.orderField;
		}

		// Token: 0x06000262 RID: 610 RVA: 0x000088AB File Offset: 0x00006AAB
		public CT_Marker AddNewMarker()
		{
			this.markerField = new CT_Marker();
			return this.markerField;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x000088BE File Offset: 0x00006ABE
		public CT_AxDataSource AddNewCat()
		{
			this.catField = new CT_AxDataSource();
			return this.catField;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x000088D1 File Offset: 0x00006AD1
		public CT_NumDataSource AddNewVal()
		{
			this.valField = new CT_NumDataSource();
			return this.valField;
		}

		// Token: 0x04000101 RID: 257
		private CT_UnsignedInt idxField;

		// Token: 0x04000102 RID: 258
		private CT_UnsignedInt orderField;

		// Token: 0x04000103 RID: 259
		private CT_SerTx txField;

		// Token: 0x04000104 RID: 260
		private CT_ShapeProperties spPrField;

		// Token: 0x04000105 RID: 261
		private CT_Marker markerField;

		// Token: 0x04000106 RID: 262
		private List<CT_DPt> dPtField;

		// Token: 0x04000107 RID: 263
		private CT_DLbls dLblsField;

		// Token: 0x04000108 RID: 264
		private List<CT_Trendline> trendlineField;

		// Token: 0x04000109 RID: 265
		private CT_ErrBars errBarsField;

		// Token: 0x0400010A RID: 266
		private CT_AxDataSource catField;

		// Token: 0x0400010B RID: 267
		private CT_NumDataSource valField;

		// Token: 0x0400010C RID: 268
		private CT_Boolean smoothField;

		// Token: 0x0400010D RID: 269
		private List<CT_Extension> extLstField;
	}
}

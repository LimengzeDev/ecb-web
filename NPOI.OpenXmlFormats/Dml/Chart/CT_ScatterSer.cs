using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x0200002E RID: 46
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_ScatterSer
	{
		// Token: 0x060001E3 RID: 483 RVA: 0x00007000 File Offset: 0x00005200
		public static CT_ScatterSer Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ScatterSer ct_ScatterSer = new CT_ScatterSer();
			ct_ScatterSer.dPt = new List<CT_DPt>();
			ct_ScatterSer.trendline = new List<CT_Trendline>();
			ct_ScatterSer.errBars = new List<CT_ErrBars>();
			ct_ScatterSer.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "idx")
				{
					ct_ScatterSer.idx = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "order")
				{
					ct_ScatterSer.order = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tx")
				{
					ct_ScatterSer.tx = CT_SerTx.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_ScatterSer.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "marker")
				{
					ct_ScatterSer.marker = CT_Marker.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLbls")
				{
					ct_ScatterSer.dLbls = CT_DLbls.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "xVal")
				{
					ct_ScatterSer.xVal = CT_AxDataSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "yVal")
				{
					ct_ScatterSer.yVal = CT_NumDataSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "smooth")
				{
					ct_ScatterSer.smooth = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dPt")
				{
					ct_ScatterSer.dPt.Add(CT_DPt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "trendline")
				{
					ct_ScatterSer.trendline.Add(CT_Trendline.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "errBars")
				{
					ct_ScatterSer.errBars.Add(CT_ErrBars.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_ScatterSer.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_ScatterSer;
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00007278 File Offset: 0x00005478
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
			if (this.xVal != null)
			{
				this.xVal.Write(sw, "xVal");
			}
			if (this.yVal != null)
			{
				this.yVal.Write(sw, "yVal");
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

		// Token: 0x060001E5 RID: 485 RVA: 0x000074D8 File Offset: 0x000056D8
		public CT_UnsignedInt AddNewIdx()
		{
			this.idxField = new CT_UnsignedInt();
			return this.idxField;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x000074EB File Offset: 0x000056EB
		public CT_UnsignedInt AddNewOrder()
		{
			this.orderField = new CT_UnsignedInt();
			return this.orderField;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x000074FE File Offset: 0x000056FE
		public CT_AxDataSource AddNewXVal()
		{
			this.xValField = new CT_AxDataSource();
			return this.xValField;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00007511 File Offset: 0x00005711
		public CT_NumDataSource AddNewYVal()
		{
			this.yValField = new CT_NumDataSource();
			return this.yValField;
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x00007524 File Offset: 0x00005724
		// (set) Token: 0x060001EA RID: 490 RVA: 0x0000752C File Offset: 0x0000572C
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

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060001EB RID: 491 RVA: 0x00007535 File Offset: 0x00005735
		// (set) Token: 0x060001EC RID: 492 RVA: 0x0000753D File Offset: 0x0000573D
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

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060001ED RID: 493 RVA: 0x00007546 File Offset: 0x00005746
		// (set) Token: 0x060001EE RID: 494 RVA: 0x0000754E File Offset: 0x0000574E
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

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060001EF RID: 495 RVA: 0x00007557 File Offset: 0x00005757
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000755F File Offset: 0x0000575F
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

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x00007568 File Offset: 0x00005768
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x00007570 File Offset: 0x00005770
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

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x00007579 File Offset: 0x00005779
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x00007581 File Offset: 0x00005781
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

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000758A File Offset: 0x0000578A
		// (set) Token: 0x060001F6 RID: 502 RVA: 0x00007592 File Offset: 0x00005792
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

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x0000759B File Offset: 0x0000579B
		// (set) Token: 0x060001F8 RID: 504 RVA: 0x000075A3 File Offset: 0x000057A3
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

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x000075AC File Offset: 0x000057AC
		// (set) Token: 0x060001FA RID: 506 RVA: 0x000075B4 File Offset: 0x000057B4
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

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060001FB RID: 507 RVA: 0x000075BD File Offset: 0x000057BD
		// (set) Token: 0x060001FC RID: 508 RVA: 0x000075C5 File Offset: 0x000057C5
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

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060001FD RID: 509 RVA: 0x000075CE File Offset: 0x000057CE
		// (set) Token: 0x060001FE RID: 510 RVA: 0x000075D6 File Offset: 0x000057D6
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

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060001FF RID: 511 RVA: 0x000075DF File Offset: 0x000057DF
		// (set) Token: 0x06000200 RID: 512 RVA: 0x000075E7 File Offset: 0x000057E7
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

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000201 RID: 513 RVA: 0x000075F0 File Offset: 0x000057F0
		// (set) Token: 0x06000202 RID: 514 RVA: 0x000075F8 File Offset: 0x000057F8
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

		// Token: 0x040000D6 RID: 214
		private CT_UnsignedInt idxField;

		// Token: 0x040000D7 RID: 215
		private CT_UnsignedInt orderField;

		// Token: 0x040000D8 RID: 216
		private CT_SerTx txField;

		// Token: 0x040000D9 RID: 217
		private CT_ShapeProperties spPrField;

		// Token: 0x040000DA RID: 218
		private CT_Marker markerField;

		// Token: 0x040000DB RID: 219
		private List<CT_DPt> dPtField;

		// Token: 0x040000DC RID: 220
		private CT_DLbls dLblsField;

		// Token: 0x040000DD RID: 221
		private List<CT_Trendline> trendlineField;

		// Token: 0x040000DE RID: 222
		private List<CT_ErrBars> errBarsField;

		// Token: 0x040000DF RID: 223
		private CT_AxDataSource xValField;

		// Token: 0x040000E0 RID: 224
		private CT_NumDataSource yValField;

		// Token: 0x040000E1 RID: 225
		private CT_Boolean smoothField;

		// Token: 0x040000E2 RID: 226
		private List<CT_Extension> extLstField;
	}
}

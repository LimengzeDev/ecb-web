using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000027 RID: 39
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_PieSer
	{
		// Token: 0x06000195 RID: 405 RVA: 0x00006174 File Offset: 0x00004374
		public static CT_PieSer Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PieSer ct_PieSer = new CT_PieSer();
			ct_PieSer.dPt = new List<CT_DPt>();
			ct_PieSer.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "idx")
				{
					ct_PieSer.idx = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "order")
				{
					ct_PieSer.order = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tx")
				{
					ct_PieSer.tx = CT_SerTx.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_PieSer.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "explosion")
				{
					ct_PieSer.explosion = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLbls")
				{
					ct_PieSer.dLbls = CT_DLbls.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cat")
				{
					ct_PieSer.cat = CT_AxDataSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "val")
				{
					ct_PieSer.val = CT_NumDataSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dPt")
				{
					ct_PieSer.dPt.Add(CT_DPt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_PieSer.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_PieSer;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00006360 File Offset: 0x00004560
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
			if (this.explosion != null)
			{
				this.explosion.Write(sw, "explosion");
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
			if (this.extLst != null)
			{
				foreach (CT_Extension ct_Extension in this.extLst)
				{
					ct_Extension.Write(sw, "extLst");
				}
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00006504 File Offset: 0x00004704
		// (set) Token: 0x06000198 RID: 408 RVA: 0x0000650C File Offset: 0x0000470C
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

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00006515 File Offset: 0x00004715
		// (set) Token: 0x0600019A RID: 410 RVA: 0x0000651D File Offset: 0x0000471D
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

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00006526 File Offset: 0x00004726
		// (set) Token: 0x0600019C RID: 412 RVA: 0x0000652E File Offset: 0x0000472E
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

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00006537 File Offset: 0x00004737
		// (set) Token: 0x0600019E RID: 414 RVA: 0x0000653F File Offset: 0x0000473F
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

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00006548 File Offset: 0x00004748
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x00006550 File Offset: 0x00004750
		[XmlElement(Order = 4)]
		public CT_UnsignedInt explosion
		{
			get
			{
				return this.explosionField;
			}
			set
			{
				this.explosionField = value;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00006559 File Offset: 0x00004759
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x00006561 File Offset: 0x00004761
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

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x0000656A File Offset: 0x0000476A
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x00006572 File Offset: 0x00004772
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

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x0000657B File Offset: 0x0000477B
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x00006583 File Offset: 0x00004783
		[XmlElement(Order = 7)]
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

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x0000658C File Offset: 0x0000478C
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x00006594 File Offset: 0x00004794
		[XmlElement(Order = 8)]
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

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x0000659D File Offset: 0x0000479D
		// (set) Token: 0x060001AA RID: 426 RVA: 0x000065A5 File Offset: 0x000047A5
		[XmlArrayItem("ext", IsNullable = false)]
		[XmlArray(Order = 9)]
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

		// Token: 0x040000B5 RID: 181
		private CT_UnsignedInt idxField;

		// Token: 0x040000B6 RID: 182
		private CT_UnsignedInt orderField;

		// Token: 0x040000B7 RID: 183
		private CT_SerTx txField;

		// Token: 0x040000B8 RID: 184
		private CT_ShapeProperties spPrField;

		// Token: 0x040000B9 RID: 185
		private CT_UnsignedInt explosionField;

		// Token: 0x040000BA RID: 186
		private List<CT_DPt> dPtField;

		// Token: 0x040000BB RID: 187
		private CT_DLbls dLblsField;

		// Token: 0x040000BC RID: 188
		private CT_AxDataSource catField;

		// Token: 0x040000BD RID: 189
		private CT_NumDataSource valField;

		// Token: 0x040000BE RID: 190
		private List<CT_Extension> extLstField;
	}
}

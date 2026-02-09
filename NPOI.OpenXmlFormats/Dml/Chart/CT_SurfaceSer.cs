using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000034 RID: 52
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_SurfaceSer
	{
		// Token: 0x06000233 RID: 563 RVA: 0x00008004 File Offset: 0x00006204
		public static CT_SurfaceSer Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SurfaceSer ct_SurfaceSer = new CT_SurfaceSer();
			ct_SurfaceSer.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "idx")
				{
					ct_SurfaceSer.idx = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "order")
				{
					ct_SurfaceSer.order = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tx")
				{
					ct_SurfaceSer.tx = CT_SerTx.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_SurfaceSer.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cat")
				{
					ct_SurfaceSer.cat = CT_AxDataSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "val")
				{
					ct_SurfaceSer.val = CT_NumDataSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_SurfaceSer.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_SurfaceSer;
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00008174 File Offset: 0x00006374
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
			if (this.cat != null)
			{
				this.cat.Write(sw, "cat");
			}
			if (this.val != null)
			{
				this.val.Write(sw, "val");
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

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000235 RID: 565 RVA: 0x00008298 File Offset: 0x00006498
		// (set) Token: 0x06000236 RID: 566 RVA: 0x000082A0 File Offset: 0x000064A0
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

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000237 RID: 567 RVA: 0x000082A9 File Offset: 0x000064A9
		// (set) Token: 0x06000238 RID: 568 RVA: 0x000082B1 File Offset: 0x000064B1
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

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000239 RID: 569 RVA: 0x000082BA File Offset: 0x000064BA
		// (set) Token: 0x0600023A RID: 570 RVA: 0x000082C2 File Offset: 0x000064C2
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

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600023B RID: 571 RVA: 0x000082CB File Offset: 0x000064CB
		// (set) Token: 0x0600023C RID: 572 RVA: 0x000082D3 File Offset: 0x000064D3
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

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600023D RID: 573 RVA: 0x000082DC File Offset: 0x000064DC
		// (set) Token: 0x0600023E RID: 574 RVA: 0x000082E4 File Offset: 0x000064E4
		[XmlElement(Order = 4)]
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

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600023F RID: 575 RVA: 0x000082ED File Offset: 0x000064ED
		// (set) Token: 0x06000240 RID: 576 RVA: 0x000082F5 File Offset: 0x000064F5
		[XmlElement(Order = 5)]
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

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000241 RID: 577 RVA: 0x000082FE File Offset: 0x000064FE
		// (set) Token: 0x06000242 RID: 578 RVA: 0x00008306 File Offset: 0x00006506
		[XmlElement(Order = 6)]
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

		// Token: 0x040000FA RID: 250
		private CT_UnsignedInt idxField;

		// Token: 0x040000FB RID: 251
		private CT_UnsignedInt orderField;

		// Token: 0x040000FC RID: 252
		private CT_SerTx txField;

		// Token: 0x040000FD RID: 253
		private CT_ShapeProperties spPrField;

		// Token: 0x040000FE RID: 254
		private CT_AxDataSource catField;

		// Token: 0x040000FF RID: 255
		private CT_NumDataSource valField;

		// Token: 0x04000100 RID: 256
		private List<CT_Extension> extLstField;
	}
}

using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001DB RID: 475
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_PhantPr
	{
		// Token: 0x06001187 RID: 4487 RVA: 0x000289A8 File Offset: 0x00026BA8
		public static CT_PhantPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PhantPr ct_PhantPr = new CT_PhantPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "show")
				{
					ct_PhantPr.show = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "zeroWid")
				{
					ct_PhantPr.zeroWid = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "zeroAsc")
				{
					ct_PhantPr.zeroAsc = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "zeroDesc")
				{
					ct_PhantPr.zeroDesc = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "transp")
				{
					ct_PhantPr.transp = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ctrlPr")
				{
					ct_PhantPr.ctrlPr = CT_CtrlPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_PhantPr;
		}

		// Token: 0x06001188 RID: 4488 RVA: 0x00028AD8 File Offset: 0x00026CD8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.show != null)
			{
				this.show.Write(sw, "show");
			}
			if (this.zeroWid != null)
			{
				this.zeroWid.Write(sw, "zeroWid");
			}
			if (this.zeroAsc != null)
			{
				this.zeroAsc.Write(sw, "zeroAsc");
			}
			if (this.zeroDesc != null)
			{
				this.zeroDesc.Write(sw, "zeroDesc");
			}
			if (this.transp != null)
			{
				this.transp.Write(sw, "transp");
			}
			if (this.ctrlPr != null)
			{
				this.ctrlPr.Write(sw, "ctrlPr");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06001189 RID: 4489 RVA: 0x00028BA8 File Offset: 0x00026DA8
		// (set) Token: 0x0600118A RID: 4490 RVA: 0x00028BB0 File Offset: 0x00026DB0
		[XmlElement(Order = 0)]
		public CT_OnOff show
		{
			get
			{
				return this.showField;
			}
			set
			{
				this.showField = value;
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x0600118B RID: 4491 RVA: 0x00028BB9 File Offset: 0x00026DB9
		// (set) Token: 0x0600118C RID: 4492 RVA: 0x00028BC1 File Offset: 0x00026DC1
		[XmlElement(Order = 1)]
		public CT_OnOff zeroWid
		{
			get
			{
				return this.zeroWidField;
			}
			set
			{
				this.zeroWidField = value;
			}
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x0600118D RID: 4493 RVA: 0x00028BCA File Offset: 0x00026DCA
		// (set) Token: 0x0600118E RID: 4494 RVA: 0x00028BD2 File Offset: 0x00026DD2
		[XmlElement(Order = 2)]
		public CT_OnOff zeroAsc
		{
			get
			{
				return this.zeroAscField;
			}
			set
			{
				this.zeroAscField = value;
			}
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x0600118F RID: 4495 RVA: 0x00028BDB File Offset: 0x00026DDB
		// (set) Token: 0x06001190 RID: 4496 RVA: 0x00028BE3 File Offset: 0x00026DE3
		[XmlElement(Order = 3)]
		public CT_OnOff zeroDesc
		{
			get
			{
				return this.zeroDescField;
			}
			set
			{
				this.zeroDescField = value;
			}
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06001191 RID: 4497 RVA: 0x00028BEC File Offset: 0x00026DEC
		// (set) Token: 0x06001192 RID: 4498 RVA: 0x00028BF4 File Offset: 0x00026DF4
		[XmlElement(Order = 4)]
		public CT_OnOff transp
		{
			get
			{
				return this.transpField;
			}
			set
			{
				this.transpField = value;
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06001193 RID: 4499 RVA: 0x00028BFD File Offset: 0x00026DFD
		// (set) Token: 0x06001194 RID: 4500 RVA: 0x00028C05 File Offset: 0x00026E05
		[XmlElement(Order = 5)]
		public CT_CtrlPr ctrlPr
		{
			get
			{
				return this.ctrlPrField;
			}
			set
			{
				this.ctrlPrField = value;
			}
		}

		// Token: 0x040009CD RID: 2509
		private CT_OnOff showField;

		// Token: 0x040009CE RID: 2510
		private CT_OnOff zeroWidField;

		// Token: 0x040009CF RID: 2511
		private CT_OnOff zeroAscField;

		// Token: 0x040009D0 RID: 2512
		private CT_OnOff zeroDescField;

		// Token: 0x040009D1 RID: 2513
		private CT_OnOff transpField;

		// Token: 0x040009D2 RID: 2514
		private CT_CtrlPr ctrlPrField;
	}
}

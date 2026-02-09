using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001E0 RID: 480
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_SPre
	{
		// Token: 0x060011B2 RID: 4530 RVA: 0x000290F4 File Offset: 0x000272F4
		public static CT_SPre Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SPre ct_SPre = new CT_SPre();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "sPrePr")
				{
					ct_SPre.sPrePr = CT_SPrePr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sub")
				{
					ct_SPre.sub = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sup")
				{
					ct_SPre.sup = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "e")
				{
					ct_SPre.e = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_SPre;
		}

		// Token: 0x060011B3 RID: 4531 RVA: 0x000291DC File Offset: 0x000273DC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.sPrePr != null)
			{
				this.sPrePr.Write(sw, "sPrePr");
			}
			if (this.sub != null)
			{
				this.sub.Write(sw, "sub");
			}
			if (this.sup != null)
			{
				this.sup.Write(sw, "sup");
			}
			if (this.e != null)
			{
				this.e.Write(sw, "e");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x060011B4 RID: 4532 RVA: 0x0002927A File Offset: 0x0002747A
		// (set) Token: 0x060011B5 RID: 4533 RVA: 0x00029282 File Offset: 0x00027482
		[XmlElement(Order = 0)]
		public CT_SPrePr sPrePr
		{
			get
			{
				return this.sPrePrField;
			}
			set
			{
				this.sPrePrField = value;
			}
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x060011B6 RID: 4534 RVA: 0x0002928B File Offset: 0x0002748B
		// (set) Token: 0x060011B7 RID: 4535 RVA: 0x00029293 File Offset: 0x00027493
		[XmlElement(Order = 1)]
		public CT_OMathArg sub
		{
			get
			{
				return this.subField;
			}
			set
			{
				this.subField = value;
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x060011B8 RID: 4536 RVA: 0x0002929C File Offset: 0x0002749C
		// (set) Token: 0x060011B9 RID: 4537 RVA: 0x000292A4 File Offset: 0x000274A4
		[XmlElement(Order = 2)]
		public CT_OMathArg sup
		{
			get
			{
				return this.supField;
			}
			set
			{
				this.supField = value;
			}
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x060011BA RID: 4538 RVA: 0x000292AD File Offset: 0x000274AD
		// (set) Token: 0x060011BB RID: 4539 RVA: 0x000292B5 File Offset: 0x000274B5
		[XmlElement(Order = 3)]
		public CT_OMathArg e
		{
			get
			{
				return this.eField;
			}
			set
			{
				this.eField = value;
			}
		}

		// Token: 0x040009DB RID: 2523
		private CT_SPrePr sPrePrField;

		// Token: 0x040009DC RID: 2524
		private CT_OMathArg subField;

		// Token: 0x040009DD RID: 2525
		private CT_OMathArg supField;

		// Token: 0x040009DE RID: 2526
		private CT_OMathArg eField;
	}
}

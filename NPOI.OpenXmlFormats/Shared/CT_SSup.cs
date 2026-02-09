using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001E6 RID: 486
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_SSup
	{
		// Token: 0x060011E2 RID: 4578 RVA: 0x0002992C File Offset: 0x00027B2C
		public static CT_SSup Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SSup ct_SSup = new CT_SSup();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "sSupPr")
				{
					ct_SSup.sSupPr = CT_SSupPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "e")
				{
					ct_SSup.e = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sup")
				{
					ct_SSup.sup = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_SSup;
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x000299EC File Offset: 0x00027BEC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.sSupPr != null)
			{
				this.sSupPr.Write(sw, "sSupPr");
			}
			if (this.e != null)
			{
				this.e.Write(sw, "e");
			}
			if (this.sup != null)
			{
				this.sup.Write(sw, "sup");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x060011E4 RID: 4580 RVA: 0x00029A71 File Offset: 0x00027C71
		// (set) Token: 0x060011E5 RID: 4581 RVA: 0x00029A79 File Offset: 0x00027C79
		[XmlElement(Order = 0)]
		public CT_SSupPr sSupPr
		{
			get
			{
				return this.sSupPrField;
			}
			set
			{
				this.sSupPrField = value;
			}
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x060011E6 RID: 4582 RVA: 0x00029A82 File Offset: 0x00027C82
		// (set) Token: 0x060011E7 RID: 4583 RVA: 0x00029A8A File Offset: 0x00027C8A
		[XmlElement(Order = 1)]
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

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x060011E8 RID: 4584 RVA: 0x00029A93 File Offset: 0x00027C93
		// (set) Token: 0x060011E9 RID: 4585 RVA: 0x00029A9B File Offset: 0x00027C9B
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

		// Token: 0x040009EA RID: 2538
		private CT_SSupPr sSupPrField;

		// Token: 0x040009EB RID: 2539
		private CT_OMathArg eField;

		// Token: 0x040009EC RID: 2540
		private CT_OMathArg supField;
	}
}

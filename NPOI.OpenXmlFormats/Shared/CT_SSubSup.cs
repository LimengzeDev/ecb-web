using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001E4 RID: 484
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_SSubSup
	{
		// Token: 0x060011D2 RID: 4562 RVA: 0x0002966C File Offset: 0x0002786C
		public static CT_SSubSup Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SSubSup ct_SSubSup = new CT_SSubSup();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "sSubSupPr")
				{
					ct_SSubSup.sSubSupPr = CT_SSubSupPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "e")
				{
					ct_SSubSup.e = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sub")
				{
					ct_SSubSup.sub = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sup")
				{
					ct_SSubSup.sup = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_SSubSup;
		}

		// Token: 0x060011D3 RID: 4563 RVA: 0x00029754 File Offset: 0x00027954
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.sSubSupPr != null)
			{
				this.sSubSupPr.Write(sw, "sSubSupPr");
			}
			if (this.e != null)
			{
				this.e.Write(sw, "e");
			}
			if (this.sub != null)
			{
				this.sub.Write(sw, "sub");
			}
			if (this.sup != null)
			{
				this.sup.Write(sw, "sup");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x060011D4 RID: 4564 RVA: 0x000297F2 File Offset: 0x000279F2
		// (set) Token: 0x060011D5 RID: 4565 RVA: 0x000297FA File Offset: 0x000279FA
		[XmlElement(Order = 0)]
		public CT_SSubSupPr sSubSupPr
		{
			get
			{
				return this.sSubSupPrField;
			}
			set
			{
				this.sSubSupPrField = value;
			}
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x060011D6 RID: 4566 RVA: 0x00029803 File Offset: 0x00027A03
		// (set) Token: 0x060011D7 RID: 4567 RVA: 0x0002980B File Offset: 0x00027A0B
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

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x060011D8 RID: 4568 RVA: 0x00029814 File Offset: 0x00027A14
		// (set) Token: 0x060011D9 RID: 4569 RVA: 0x0002981C File Offset: 0x00027A1C
		[XmlElement(Order = 2)]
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

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x060011DA RID: 4570 RVA: 0x00029825 File Offset: 0x00027A25
		// (set) Token: 0x060011DB RID: 4571 RVA: 0x0002982D File Offset: 0x00027A2D
		[XmlElement(Order = 3)]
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

		// Token: 0x040009E5 RID: 2533
		private CT_SSubSupPr sSubSupPrField;

		// Token: 0x040009E6 RID: 2534
		private CT_OMathArg eField;

		// Token: 0x040009E7 RID: 2535
		private CT_OMathArg subField;

		// Token: 0x040009E8 RID: 2536
		private CT_OMathArg supField;
	}
}

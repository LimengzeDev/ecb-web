using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001E2 RID: 482
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_SSub
	{
		// Token: 0x060011C2 RID: 4546 RVA: 0x000293B4 File Offset: 0x000275B4
		public static CT_SSub Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SSub ct_SSub = new CT_SSub();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "sSubPr")
				{
					ct_SSub.sSubPr = CT_SSubPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "e")
				{
					ct_SSub.e = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sub")
				{
					ct_SSub.sub = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_SSub;
		}

		// Token: 0x060011C3 RID: 4547 RVA: 0x00029474 File Offset: 0x00027674
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.sSubPr != null)
			{
				this.sSubPr.Write(sw, "sSubPr");
			}
			if (this.e != null)
			{
				this.e.Write(sw, "e");
			}
			if (this.sub != null)
			{
				this.sub.Write(sw, "sub");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x060011C4 RID: 4548 RVA: 0x000294F9 File Offset: 0x000276F9
		// (set) Token: 0x060011C5 RID: 4549 RVA: 0x00029501 File Offset: 0x00027701
		[XmlElement(Order = 0)]
		public CT_SSubPr sSubPr
		{
			get
			{
				return this.sSubPrField;
			}
			set
			{
				this.sSubPrField = value;
			}
		}

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x060011C6 RID: 4550 RVA: 0x0002950A File Offset: 0x0002770A
		// (set) Token: 0x060011C7 RID: 4551 RVA: 0x00029512 File Offset: 0x00027712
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

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x060011C8 RID: 4552 RVA: 0x0002951B File Offset: 0x0002771B
		// (set) Token: 0x060011C9 RID: 4553 RVA: 0x00029523 File Offset: 0x00027723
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

		// Token: 0x040009E0 RID: 2528
		private CT_SSubPr sSubPrField;

		// Token: 0x040009E1 RID: 2529
		private CT_OMathArg eField;

		// Token: 0x040009E2 RID: 2530
		private CT_OMathArg subField;
	}
}

using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001DA RID: 474
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_Nary
	{
		// Token: 0x0600117C RID: 4476 RVA: 0x000287D4 File Offset: 0x000269D4
		public static CT_Nary Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Nary ct_Nary = new CT_Nary();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "naryPr")
				{
					ct_Nary.naryPr = CT_NaryPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sub")
				{
					ct_Nary.sub = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sup")
				{
					ct_Nary.sup = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "e")
				{
					ct_Nary.e = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Nary;
		}

		// Token: 0x0600117D RID: 4477 RVA: 0x000288BC File Offset: 0x00026ABC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.naryPr != null)
			{
				this.naryPr.Write(sw, "naryPr");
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

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x0600117E RID: 4478 RVA: 0x0002895A File Offset: 0x00026B5A
		// (set) Token: 0x0600117F RID: 4479 RVA: 0x00028962 File Offset: 0x00026B62
		[XmlElement(Order = 0)]
		public CT_NaryPr naryPr
		{
			get
			{
				return this.naryPrField;
			}
			set
			{
				this.naryPrField = value;
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06001180 RID: 4480 RVA: 0x0002896B File Offset: 0x00026B6B
		// (set) Token: 0x06001181 RID: 4481 RVA: 0x00028973 File Offset: 0x00026B73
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

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06001182 RID: 4482 RVA: 0x0002897C File Offset: 0x00026B7C
		// (set) Token: 0x06001183 RID: 4483 RVA: 0x00028984 File Offset: 0x00026B84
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

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06001184 RID: 4484 RVA: 0x0002898D File Offset: 0x00026B8D
		// (set) Token: 0x06001185 RID: 4485 RVA: 0x00028995 File Offset: 0x00026B95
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

		// Token: 0x040009C9 RID: 2505
		private CT_NaryPr naryPrField;

		// Token: 0x040009CA RID: 2506
		private CT_OMathArg subField;

		// Token: 0x040009CB RID: 2507
		private CT_OMathArg supField;

		// Token: 0x040009CC RID: 2508
		private CT_OMathArg eField;
	}
}

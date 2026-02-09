using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001D2 RID: 466
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_LimUpp
	{
		// Token: 0x06001136 RID: 4406 RVA: 0x00027C40 File Offset: 0x00025E40
		public static CT_LimUpp Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LimUpp ct_LimUpp = new CT_LimUpp();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "limUppPr")
				{
					ct_LimUpp.limUppPr = CT_LimUppPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "e")
				{
					ct_LimUpp.e = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lim")
				{
					ct_LimUpp.lim = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_LimUpp;
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x00027D00 File Offset: 0x00025F00
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.limUppPr != null)
			{
				this.limUppPr.Write(sw, "limUppPr");
			}
			if (this.e != null)
			{
				this.e.Write(sw, "e");
			}
			if (this.lim != null)
			{
				this.lim.Write(sw, "lim");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06001138 RID: 4408 RVA: 0x00027D85 File Offset: 0x00025F85
		// (set) Token: 0x06001139 RID: 4409 RVA: 0x00027D8D File Offset: 0x00025F8D
		[XmlElement(Order = 0)]
		public CT_LimUppPr limUppPr
		{
			get
			{
				return this.limUppPrField;
			}
			set
			{
				this.limUppPrField = value;
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x0600113A RID: 4410 RVA: 0x00027D96 File Offset: 0x00025F96
		// (set) Token: 0x0600113B RID: 4411 RVA: 0x00027D9E File Offset: 0x00025F9E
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

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x0600113C RID: 4412 RVA: 0x00027DA7 File Offset: 0x00025FA7
		// (set) Token: 0x0600113D RID: 4413 RVA: 0x00027DAF File Offset: 0x00025FAF
		[XmlElement(Order = 2)]
		public CT_OMathArg lim
		{
			get
			{
				return this.limField;
			}
			set
			{
				this.limField = value;
			}
		}

		// Token: 0x040009B0 RID: 2480
		private CT_LimUppPr limUppPrField;

		// Token: 0x040009B1 RID: 2481
		private CT_OMathArg eField;

		// Token: 0x040009B2 RID: 2482
		private CT_OMathArg limField;
	}
}

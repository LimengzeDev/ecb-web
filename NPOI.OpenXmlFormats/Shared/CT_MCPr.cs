using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001D3 RID: 467
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_MCPr
	{
		// Token: 0x0600113F RID: 4415 RVA: 0x00027DC0 File Offset: 0x00025FC0
		public static CT_MCPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_MCPr ct_MCPr = new CT_MCPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "count")
				{
					ct_MCPr.count = CT_Integer255.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "mcJc")
				{
					ct_MCPr.mcJc = CT_XAlign.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_MCPr;
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x00027E60 File Offset: 0x00026060
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.count != null)
			{
				this.count.Write(sw, "count");
			}
			if (this.mcJc != null)
			{
				this.mcJc.Write(sw, "mcJc");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06001141 RID: 4417 RVA: 0x00027ECC File Offset: 0x000260CC
		// (set) Token: 0x06001142 RID: 4418 RVA: 0x00027ED4 File Offset: 0x000260D4
		[XmlElement(Order = 0)]
		public CT_Integer255 count
		{
			get
			{
				return this.countField;
			}
			set
			{
				this.countField = value;
			}
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06001143 RID: 4419 RVA: 0x00027EDD File Offset: 0x000260DD
		// (set) Token: 0x06001144 RID: 4420 RVA: 0x00027EE5 File Offset: 0x000260E5
		[XmlElement(Order = 1)]
		public CT_XAlign mcJc
		{
			get
			{
				return this.mcJcField;
			}
			set
			{
				this.mcJcField = value;
			}
		}

		// Token: 0x040009B3 RID: 2483
		private CT_Integer255 countField;

		// Token: 0x040009B4 RID: 2484
		private CT_XAlign mcJcField;
	}
}

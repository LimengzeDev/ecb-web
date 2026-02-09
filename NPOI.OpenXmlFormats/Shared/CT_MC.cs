using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001D4 RID: 468
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_MC
	{
		// Token: 0x06001146 RID: 4422 RVA: 0x00027EF8 File Offset: 0x000260F8
		public static CT_MC Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_MC ct_MC = new CT_MC();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "mcPr")
				{
					ct_MC.mcPr = CT_MCPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_MC;
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x00027F78 File Offset: 0x00026178
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.mcPr != null)
			{
				this.mcPr.Write(sw, "mcPr");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06001148 RID: 4424 RVA: 0x00027FCB File Offset: 0x000261CB
		// (set) Token: 0x06001149 RID: 4425 RVA: 0x00027FD3 File Offset: 0x000261D3
		[XmlElement(Order = 0)]
		public CT_MCPr mcPr
		{
			get
			{
				return this.mcPrField;
			}
			set
			{
				this.mcPrField = value;
			}
		}

		// Token: 0x040009B5 RID: 2485
		private CT_MCPr mcPrField;
	}
}

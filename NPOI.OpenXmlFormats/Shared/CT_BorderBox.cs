using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001C4 RID: 452
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_BorderBox
	{
		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x060010C0 RID: 4288 RVA: 0x0002679C File Offset: 0x0002499C
		// (set) Token: 0x060010C1 RID: 4289 RVA: 0x000267A4 File Offset: 0x000249A4
		[XmlElement(Order = 0)]
		public CT_BorderBoxPr borderBoxPr
		{
			get
			{
				return this.borderBoxPrField;
			}
			set
			{
				this.borderBoxPrField = value;
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x060010C2 RID: 4290 RVA: 0x000267AD File Offset: 0x000249AD
		// (set) Token: 0x060010C3 RID: 4291 RVA: 0x000267B5 File Offset: 0x000249B5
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

		// Token: 0x060010C4 RID: 4292 RVA: 0x000267C0 File Offset: 0x000249C0
		public static CT_BorderBox Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_BorderBox ct_BorderBox = new CT_BorderBox();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "borderBoxPr")
				{
					ct_BorderBox.borderBoxPr = CT_BorderBoxPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "e")
				{
					ct_BorderBox.e = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_BorderBox;
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x00026860 File Offset: 0x00024A60
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.borderBoxPr != null)
			{
				this.borderBoxPr.Write(sw, "borderBoxPr");
			}
			if (this.e != null)
			{
				this.e.Write(sw, "e");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x0400098A RID: 2442
		private CT_BorderBoxPr borderBoxPrField;

		// Token: 0x0400098B RID: 2443
		private CT_OMathArg eField;
	}
}

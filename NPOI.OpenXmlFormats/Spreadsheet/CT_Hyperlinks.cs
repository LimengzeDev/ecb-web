using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200052F RID: 1327
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Hyperlinks
	{
		// Token: 0x060034E9 RID: 13545 RVA: 0x000848DC File Offset: 0x00082ADC
		public static CT_Hyperlinks Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Hyperlinks ct_Hyperlinks = new CT_Hyperlinks();
			ct_Hyperlinks.hyperlink = new List<CT_Hyperlink>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "hyperlink")
				{
					ct_Hyperlinks.hyperlink.Add(CT_Hyperlink.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Hyperlinks;
		}

		// Token: 0x060034EA RID: 13546 RVA: 0x0008496C File Offset: 0x00082B6C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.hyperlink != null)
			{
				foreach (CT_Hyperlink ct_Hyperlink in this.hyperlink)
				{
					ct_Hyperlink.Write(sw, "hyperlink");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060034EB RID: 13547 RVA: 0x000849FC File Offset: 0x00082BFC
		public void SetHyperlinkArray(CT_Hyperlink[] array)
		{
			this.hyperlinkField = new List<CT_Hyperlink>(array);
		}

		// Token: 0x17001373 RID: 4979
		// (get) Token: 0x060034EC RID: 13548 RVA: 0x00084A0A File Offset: 0x00082C0A
		// (set) Token: 0x060034ED RID: 13549 RVA: 0x00084A12 File Offset: 0x00082C12
		[XmlElement("hyperlink", IsNullable = false)]
		public List<CT_Hyperlink> hyperlink
		{
			get
			{
				return this.hyperlinkField;
			}
			set
			{
				this.hyperlinkField = value;
			}
		}

		// Token: 0x0400219A RID: 8602
		private List<CT_Hyperlink> hyperlinkField = new List<CT_Hyperlink>();
	}
}

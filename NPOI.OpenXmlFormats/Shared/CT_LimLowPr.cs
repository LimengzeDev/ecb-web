using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001CF RID: 463
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_LimLowPr
	{
		// Token: 0x06001123 RID: 4387 RVA: 0x000278E8 File Offset: 0x00025AE8
		public static CT_LimLowPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LimLowPr ct_LimLowPr = new CT_LimLowPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "ctrlPr")
				{
					ct_LimLowPr.ctrlPr = CT_CtrlPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_LimLowPr;
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x00027968 File Offset: 0x00025B68
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.ctrlPr != null)
			{
				this.ctrlPr.Write(sw, "ctrlPr");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06001125 RID: 4389 RVA: 0x000279BB File Offset: 0x00025BBB
		// (set) Token: 0x06001126 RID: 4390 RVA: 0x000279C3 File Offset: 0x00025BC3
		[XmlElement(Order = 0)]
		public CT_CtrlPr ctrlPr
		{
			get
			{
				return this.ctrlPrField;
			}
			set
			{
				this.ctrlPrField = value;
			}
		}

		// Token: 0x040009AB RID: 2475
		private CT_CtrlPr ctrlPrField;
	}
}

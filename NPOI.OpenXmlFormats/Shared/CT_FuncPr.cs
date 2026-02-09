using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001CB RID: 459
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_FuncPr
	{
		// Token: 0x06001103 RID: 4355 RVA: 0x00027370 File Offset: 0x00025570
		public static CT_FuncPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FuncPr ct_FuncPr = new CT_FuncPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "ctrlPr")
				{
					ct_FuncPr.ctrlPr = CT_CtrlPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_FuncPr;
		}

		// Token: 0x06001104 RID: 4356 RVA: 0x000273F0 File Offset: 0x000255F0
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

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06001105 RID: 4357 RVA: 0x00027443 File Offset: 0x00025643
		// (set) Token: 0x06001106 RID: 4358 RVA: 0x0002744B File Offset: 0x0002564B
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

		// Token: 0x040009A1 RID: 2465
		private CT_CtrlPr ctrlPrField;
	}
}

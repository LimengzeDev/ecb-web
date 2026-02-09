using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001E5 RID: 485
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_SSupPr
	{
		// Token: 0x060011DD RID: 4573 RVA: 0x00029840 File Offset: 0x00027A40
		public static CT_SSupPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SSupPr ct_SSupPr = new CT_SSupPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "ctrlPr")
				{
					ct_SSupPr.ctrlPr = CT_CtrlPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_SSupPr;
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x000298C0 File Offset: 0x00027AC0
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

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x060011DF RID: 4575 RVA: 0x00029913 File Offset: 0x00027B13
		// (set) Token: 0x060011E0 RID: 4576 RVA: 0x0002991B File Offset: 0x00027B1B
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

		// Token: 0x040009E9 RID: 2537
		private CT_CtrlPr ctrlPrField;
	}
}

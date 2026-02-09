using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001DD RID: 477
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_RadPr
	{
		// Token: 0x0600119D RID: 4509 RVA: 0x00028D50 File Offset: 0x00026F50
		public static CT_RadPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_RadPr ct_RadPr = new CT_RadPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "degHide")
				{
					ct_RadPr.degHide = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ctrlPr")
				{
					ct_RadPr.ctrlPr = CT_CtrlPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_RadPr;
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x00028DF0 File Offset: 0x00026FF0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.degHide != null)
			{
				this.degHide.Write(sw, "degHide");
			}
			if (this.ctrlPr != null)
			{
				this.ctrlPr.Write(sw, "ctrlPr");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x0600119F RID: 4511 RVA: 0x00028E5C File Offset: 0x0002705C
		// (set) Token: 0x060011A0 RID: 4512 RVA: 0x00028E64 File Offset: 0x00027064
		[XmlElement(Order = 0)]
		public CT_OnOff degHide
		{
			get
			{
				return this.degHideField;
			}
			set
			{
				this.degHideField = value;
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x060011A1 RID: 4513 RVA: 0x00028E6D File Offset: 0x0002706D
		// (set) Token: 0x060011A2 RID: 4514 RVA: 0x00028E75 File Offset: 0x00027075
		[XmlElement(Order = 1)]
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

		// Token: 0x040009D5 RID: 2517
		private CT_OnOff degHideField;

		// Token: 0x040009D6 RID: 2518
		private CT_CtrlPr ctrlPrField;
	}
}

using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001E3 RID: 483
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_SSubSupPr
	{
		// Token: 0x060011CB RID: 4555 RVA: 0x00029534 File Offset: 0x00027734
		public static CT_SSubSupPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SSubSupPr ct_SSubSupPr = new CT_SSubSupPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "alnScr")
				{
					ct_SSubSupPr.alnScr = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ctrlPr")
				{
					ct_SSubSupPr.ctrlPr = CT_CtrlPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_SSubSupPr;
		}

		// Token: 0x060011CC RID: 4556 RVA: 0x000295D4 File Offset: 0x000277D4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.alnScr != null)
			{
				this.alnScr.Write(sw, "alnScr");
			}
			if (this.ctrlPr != null)
			{
				this.ctrlPr.Write(sw, "ctrlPr");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x060011CD RID: 4557 RVA: 0x00029640 File Offset: 0x00027840
		// (set) Token: 0x060011CE RID: 4558 RVA: 0x00029648 File Offset: 0x00027848
		[XmlElement(Order = 0)]
		public CT_OnOff alnScr
		{
			get
			{
				return this.alnScrField;
			}
			set
			{
				this.alnScrField = value;
			}
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x060011CF RID: 4559 RVA: 0x00029651 File Offset: 0x00027851
		// (set) Token: 0x060011D0 RID: 4560 RVA: 0x00029659 File Offset: 0x00027859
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

		// Token: 0x040009E3 RID: 2531
		private CT_OnOff alnScrField;

		// Token: 0x040009E4 RID: 2532
		private CT_CtrlPr ctrlPrField;
	}
}

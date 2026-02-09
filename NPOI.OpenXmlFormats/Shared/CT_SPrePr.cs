using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001DF RID: 479
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_SPrePr
	{
		// Token: 0x060011AD RID: 4525 RVA: 0x00029008 File Offset: 0x00027208
		public static CT_SPrePr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SPrePr ct_SPrePr = new CT_SPrePr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "ctrlPr")
				{
					ct_SPrePr.ctrlPr = CT_CtrlPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_SPrePr;
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x00029088 File Offset: 0x00027288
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

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x060011AF RID: 4527 RVA: 0x000290DB File Offset: 0x000272DB
		// (set) Token: 0x060011B0 RID: 4528 RVA: 0x000290E3 File Offset: 0x000272E3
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

		// Token: 0x040009DA RID: 2522
		private CT_CtrlPr ctrlPrField;
	}
}

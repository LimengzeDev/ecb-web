using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001E1 RID: 481
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_SSubPr
	{
		// Token: 0x060011BD RID: 4541 RVA: 0x000292C8 File Offset: 0x000274C8
		public static CT_SSubPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SSubPr ct_SSubPr = new CT_SSubPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "ctrlPr")
				{
					ct_SSubPr.ctrlPr = CT_CtrlPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_SSubPr;
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x00029348 File Offset: 0x00027548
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

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x060011BF RID: 4543 RVA: 0x0002939B File Offset: 0x0002759B
		// (set) Token: 0x060011C0 RID: 4544 RVA: 0x000293A3 File Offset: 0x000275A3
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

		// Token: 0x040009DF RID: 2527
		private CT_CtrlPr ctrlPrField;
	}
}

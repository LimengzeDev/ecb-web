using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001D1 RID: 465
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_LimUppPr
	{
		// Token: 0x06001131 RID: 4401 RVA: 0x00027B54 File Offset: 0x00025D54
		public static CT_LimUppPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LimUppPr ct_LimUppPr = new CT_LimUppPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "ctrlPr")
				{
					ct_LimUppPr.ctrlPr = CT_CtrlPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_LimUppPr;
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x00027BD4 File Offset: 0x00025DD4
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

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06001133 RID: 4403 RVA: 0x00027C27 File Offset: 0x00025E27
		// (set) Token: 0x06001134 RID: 4404 RVA: 0x00027C2F File Offset: 0x00025E2F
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

		// Token: 0x040009AF RID: 2479
		private CT_CtrlPr ctrlPrField;
	}
}

using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001BA RID: 442
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_AccPr
	{
		// Token: 0x06001069 RID: 4201 RVA: 0x00024A0C File Offset: 0x00022C0C
		public static CT_AccPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_AccPr ct_AccPr = new CT_AccPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "chr")
				{
					ct_AccPr.chr = CT_Char.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ctrlPr")
				{
					ct_AccPr.ctrlPr = CT_CtrlPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_AccPr;
		}

		// Token: 0x0600106A RID: 4202 RVA: 0x00024AAC File Offset: 0x00022CAC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.chr != null)
			{
				this.chr.Write(sw, "chr");
			}
			if (this.ctrlPr != null)
			{
				this.ctrlPr.Write(sw, "ctrlPr");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x0600106B RID: 4203 RVA: 0x00024B18 File Offset: 0x00022D18
		// (set) Token: 0x0600106C RID: 4204 RVA: 0x00024B20 File Offset: 0x00022D20
		[XmlElement(Order = 0)]
		public CT_Char chr
		{
			get
			{
				return this.chrField;
			}
			set
			{
				this.chrField = value;
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x0600106D RID: 4205 RVA: 0x00024B29 File Offset: 0x00022D29
		// (set) Token: 0x0600106E RID: 4206 RVA: 0x00024B31 File Offset: 0x00022D31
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

		// Token: 0x0400093E RID: 2366
		private CT_Char chrField;

		// Token: 0x0400093F RID: 2367
		private CT_CtrlPr ctrlPrField;
	}
}

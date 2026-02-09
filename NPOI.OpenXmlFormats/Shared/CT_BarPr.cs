using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001BF RID: 447
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_BarPr
	{
		// Token: 0x06001087 RID: 4231 RVA: 0x00025E0C File Offset: 0x0002400C
		public static CT_BarPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_BarPr ct_BarPr = new CT_BarPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pos")
				{
					ct_BarPr.pos = CT_TopBot.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ctrlPr")
				{
					ct_BarPr.ctrlPr = CT_CtrlPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_BarPr;
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x00025EAC File Offset: 0x000240AC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.pos != null)
			{
				this.pos.Write(sw, "pos");
			}
			if (this.ctrlPr != null)
			{
				this.ctrlPr.Write(sw, "ctrlPr");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06001089 RID: 4233 RVA: 0x00025F18 File Offset: 0x00024118
		// (set) Token: 0x0600108A RID: 4234 RVA: 0x00025F20 File Offset: 0x00024120
		[XmlElement(Order = 0)]
		public CT_TopBot pos
		{
			get
			{
				return this.posField;
			}
			set
			{
				this.posField = value;
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x0600108B RID: 4235 RVA: 0x00025F29 File Offset: 0x00024129
		// (set) Token: 0x0600108C RID: 4236 RVA: 0x00025F31 File Offset: 0x00024131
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

		// Token: 0x04000975 RID: 2421
		private CT_TopBot posField;

		// Token: 0x04000976 RID: 2422
		private CT_CtrlPr ctrlPrField;
	}
}

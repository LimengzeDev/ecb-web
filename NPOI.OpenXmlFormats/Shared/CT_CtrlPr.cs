using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001B9 RID: 441
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_CtrlPr
	{
		// Token: 0x0600105F RID: 4191 RVA: 0x00024884 File Offset: 0x00022A84
		public static CT_CtrlPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CtrlPr ct_CtrlPr = new CT_CtrlPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "rPr")
				{
					ct_CtrlPr.rPr = CT_RPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_CtrlPr.ins = CT_RPrChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_CtrlPr.del = CT_RPrChange.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_CtrlPr;
		}

		// Token: 0x06001060 RID: 4192 RVA: 0x00024944 File Offset: 0x00022B44
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.rPr != null)
			{
				this.rPr.Write(sw, "rPr");
			}
			if (this.ins != null)
			{
				this.ins.Write(sw, "ins");
			}
			if (this.del != null)
			{
				this.del.Write(sw, "del");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06001061 RID: 4193 RVA: 0x000249C9 File Offset: 0x00022BC9
		// (set) Token: 0x06001062 RID: 4194 RVA: 0x000249D1 File Offset: 0x00022BD1
		[XmlElement(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		public CT_RPr rPr
		{
			get
			{
				return this.rPrField;
			}
			set
			{
				this.rPrField = value;
			}
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06001063 RID: 4195 RVA: 0x000249DA File Offset: 0x00022BDA
		// (set) Token: 0x06001064 RID: 4196 RVA: 0x000249E2 File Offset: 0x00022BE2
		[XmlElement(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Type = typeof(CT_RPrChange), Order = 1)]
		public CT_RPrChange ins
		{
			get
			{
				return this.insField;
			}
			set
			{
				this.insField = value;
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06001065 RID: 4197 RVA: 0x000249EB File Offset: 0x00022BEB
		// (set) Token: 0x06001066 RID: 4198 RVA: 0x000249F3 File Offset: 0x00022BF3
		[XmlElement(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Type = typeof(CT_RPrChange), Order = 2)]
		public CT_RPrChange del
		{
			get
			{
				return this.delField;
			}
			set
			{
				this.delField = value;
			}
		}

		// Token: 0x0400093B RID: 2363
		private CT_RPr rPrField;

		// Token: 0x0400093C RID: 2364
		private CT_RPrChange insField;

		// Token: 0x0400093D RID: 2365
		private CT_RPrChange delField;
	}
}

using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001C9 RID: 457
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_FPr
	{
		// Token: 0x060010F3 RID: 4339 RVA: 0x000270B8 File Offset: 0x000252B8
		public static CT_FPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FPr ct_FPr = new CT_FPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "type")
				{
					ct_FPr.type = CT_FType.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ctrlPr")
				{
					ct_FPr.ctrlPr = CT_CtrlPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_FPr;
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x00027158 File Offset: 0x00025358
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.type != null)
			{
				this.type.Write(sw, "type");
			}
			if (this.ctrlPr != null)
			{
				this.ctrlPr.Write(sw, "ctrlPr");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x060010F5 RID: 4341 RVA: 0x000271C4 File Offset: 0x000253C4
		// (set) Token: 0x060010F6 RID: 4342 RVA: 0x000271CC File Offset: 0x000253CC
		[XmlElement(Order = 0)]
		public CT_FType type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x060010F7 RID: 4343 RVA: 0x000271D5 File Offset: 0x000253D5
		// (set) Token: 0x060010F8 RID: 4344 RVA: 0x000271DD File Offset: 0x000253DD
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

		// Token: 0x0400099C RID: 2460
		private CT_FType typeField;

		// Token: 0x0400099D RID: 2461
		private CT_CtrlPr ctrlPrField;
	}
}

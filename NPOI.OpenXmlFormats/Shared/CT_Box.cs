using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001C2 RID: 450
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_Box
	{
		// Token: 0x060010A3 RID: 4259 RVA: 0x000262E4 File Offset: 0x000244E4
		public static CT_Box Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Box ct_Box = new CT_Box();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "boxPr")
				{
					ct_Box.boxPr = CT_BoxPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "e")
				{
					ct_Box.e = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Box;
		}

		// Token: 0x060010A4 RID: 4260 RVA: 0x00026384 File Offset: 0x00024584
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.boxPr != null)
			{
				this.boxPr.Write(sw, "boxPr");
			}
			if (this.e != null)
			{
				this.e.Write(sw, "e");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x060010A5 RID: 4261 RVA: 0x000263F0 File Offset: 0x000245F0
		public CT_Box()
		{
			this.eField = new CT_OMathArg();
			this.boxPrField = new CT_BoxPr();
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x060010A6 RID: 4262 RVA: 0x0002640E File Offset: 0x0002460E
		// (set) Token: 0x060010A7 RID: 4263 RVA: 0x00026416 File Offset: 0x00024616
		[XmlElement(Order = 0)]
		public CT_BoxPr boxPr
		{
			get
			{
				return this.boxPrField;
			}
			set
			{
				this.boxPrField = value;
			}
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x060010A8 RID: 4264 RVA: 0x0002641F File Offset: 0x0002461F
		// (set) Token: 0x060010A9 RID: 4265 RVA: 0x00026427 File Offset: 0x00024627
		[XmlElement(Order = 1)]
		public CT_OMathArg e
		{
			get
			{
				return this.eField;
			}
			set
			{
				this.eField = value;
			}
		}

		// Token: 0x0400097F RID: 2431
		private CT_BoxPr boxPrField;

		// Token: 0x04000980 RID: 2432
		private CT_OMathArg eField;
	}
}

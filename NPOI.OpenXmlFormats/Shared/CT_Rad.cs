using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001DE RID: 478
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_Rad
	{
		// Token: 0x060011A4 RID: 4516 RVA: 0x00028E88 File Offset: 0x00027088
		public static CT_Rad Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Rad ct_Rad = new CT_Rad();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "radPr")
				{
					ct_Rad.radPr = CT_RadPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "deg")
				{
					ct_Rad.deg = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "e")
				{
					ct_Rad.e = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Rad;
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x00028F48 File Offset: 0x00027148
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.radPr != null)
			{
				this.radPr.Write(sw, "radPr");
			}
			if (this.deg != null)
			{
				this.deg.Write(sw, "deg");
			}
			if (this.e != null)
			{
				this.e.Write(sw, "e");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x060011A6 RID: 4518 RVA: 0x00028FCD File Offset: 0x000271CD
		// (set) Token: 0x060011A7 RID: 4519 RVA: 0x00028FD5 File Offset: 0x000271D5
		[XmlElement(Order = 0)]
		public CT_RadPr radPr
		{
			get
			{
				return this.radPrField;
			}
			set
			{
				this.radPrField = value;
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x060011A8 RID: 4520 RVA: 0x00028FDE File Offset: 0x000271DE
		// (set) Token: 0x060011A9 RID: 4521 RVA: 0x00028FE6 File Offset: 0x000271E6
		[XmlElement(Order = 1)]
		public CT_OMathArg deg
		{
			get
			{
				return this.degField;
			}
			set
			{
				this.degField = value;
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x060011AA RID: 4522 RVA: 0x00028FEF File Offset: 0x000271EF
		// (set) Token: 0x060011AB RID: 4523 RVA: 0x00028FF7 File Offset: 0x000271F7
		[XmlElement(Order = 2)]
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

		// Token: 0x040009D7 RID: 2519
		private CT_RadPr radPrField;

		// Token: 0x040009D8 RID: 2520
		private CT_OMathArg degField;

		// Token: 0x040009D9 RID: 2521
		private CT_OMathArg eField;
	}
}

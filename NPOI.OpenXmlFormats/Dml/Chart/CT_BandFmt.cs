using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000E7 RID: 231
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_BandFmt
	{
		// Token: 0x060008B7 RID: 2231 RVA: 0x00014C48 File Offset: 0x00012E48
		public static CT_BandFmt Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_BandFmt ct_BandFmt = new CT_BandFmt();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "idx")
				{
					ct_BandFmt.idx = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_BandFmt.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_BandFmt;
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x00014CE8 File Offset: 0x00012EE8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.idx != null)
			{
				this.idx.Write(sw, "idx");
			}
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "spPr");
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x060008B9 RID: 2233 RVA: 0x00014D54 File Offset: 0x00012F54
		// (set) Token: 0x060008BA RID: 2234 RVA: 0x00014D5C File Offset: 0x00012F5C
		[XmlElement(Order = 0)]
		public CT_UnsignedInt idx
		{
			get
			{
				return this.idxField;
			}
			set
			{
				this.idxField = value;
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x060008BB RID: 2235 RVA: 0x00014D65 File Offset: 0x00012F65
		// (set) Token: 0x060008BC RID: 2236 RVA: 0x00014D6D File Offset: 0x00012F6D
		[XmlElement(Order = 1)]
		public CT_ShapeProperties spPr
		{
			get
			{
				return this.spPrField;
			}
			set
			{
				this.spPrField = value;
			}
		}

		// Token: 0x040004C9 RID: 1225
		private CT_UnsignedInt idxField;

		// Token: 0x040004CA RID: 1226
		private CT_ShapeProperties spPrField;
	}
}

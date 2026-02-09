using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000CE RID: 206
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_PictureStackUnit
	{
		// Token: 0x060007C1 RID: 1985 RVA: 0x00012220 File Offset: 0x00010420
		public static CT_PictureStackUnit Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_PictureStackUnit
			{
				val = XmlHelper.ReadDouble(node.Attributes["val"])
			};
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x00012254 File Offset: 0x00010454
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x00012294 File Offset: 0x00010494
		// (set) Token: 0x060007C4 RID: 1988 RVA: 0x0001229C File Offset: 0x0001049C
		[XmlAttribute]
		public double val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x04000453 RID: 1107
		private double valField;
	}
}

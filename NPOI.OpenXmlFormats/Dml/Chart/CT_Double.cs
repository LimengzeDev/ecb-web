using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x0200009F RID: 159
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_Double
	{
		// Token: 0x060005F1 RID: 1521 RVA: 0x0000DA8C File Offset: 0x0000BC8C
		public static CT_Double Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Double
			{
				val = XmlHelper.ReadDouble(node.Attributes["val"])
			};
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0000DAC0 File Offset: 0x0000BCC0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x0000DB00 File Offset: 0x0000BD00
		// (set) Token: 0x060005F4 RID: 1524 RVA: 0x0000DB08 File Offset: 0x0000BD08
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

		// Token: 0x04000377 RID: 887
		private double valField;
	}
}

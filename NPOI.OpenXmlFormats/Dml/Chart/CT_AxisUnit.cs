using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000BA RID: 186
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_AxisUnit
	{
		// Token: 0x060006E1 RID: 1761 RVA: 0x00010170 File Offset: 0x0000E370
		public static CT_AxisUnit Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_AxisUnit ct_AxisUnit = new CT_AxisUnit();
			if (node.Attributes["val"] != null)
			{
				ct_AxisUnit.val = XmlHelper.ReadDouble(node.Attributes["val"]);
			}
			return ct_AxisUnit;
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x000101B6 File Offset: 0x0000E3B6
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x000101F6 File Offset: 0x0000E3F6
		// (set) Token: 0x060006E4 RID: 1764 RVA: 0x000101FE File Offset: 0x0000E3FE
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

		// Token: 0x040003E4 RID: 996
		private double valField;
	}
}

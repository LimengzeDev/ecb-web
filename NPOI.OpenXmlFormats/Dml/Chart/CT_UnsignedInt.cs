using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000094 RID: 148
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_UnsignedInt
	{
		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x0000CBB3 File Offset: 0x0000ADB3
		// (set) Token: 0x0600058A RID: 1418 RVA: 0x0000CBBB File Offset: 0x0000ADBB
		[XmlAttribute]
		public uint val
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

		// Token: 0x0600058B RID: 1419 RVA: 0x0000CBC4 File Offset: 0x0000ADC4
		public static CT_UnsignedInt Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_UnsignedInt
			{
				val = XmlHelper.ReadUInt(node.Attributes["val"])
			};
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x0000CBF8 File Offset: 0x0000ADF8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val, true);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x04000350 RID: 848
		private uint valField;
	}
}

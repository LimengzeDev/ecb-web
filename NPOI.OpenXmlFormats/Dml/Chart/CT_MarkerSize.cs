using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000CA RID: 202
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_MarkerSize
	{
		// Token: 0x060007AA RID: 1962 RVA: 0x00011E9D File Offset: 0x0001009D
		public CT_MarkerSize()
		{
			this.valField = 5;
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x060007AB RID: 1963 RVA: 0x00011EAC File Offset: 0x000100AC
		// (set) Token: 0x060007AC RID: 1964 RVA: 0x00011EB4 File Offset: 0x000100B4
		[XmlAttribute]
		[DefaultValue(typeof(byte), "5")]
		public byte val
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

		// Token: 0x060007AD RID: 1965 RVA: 0x00011EC0 File Offset: 0x000100C0
		public static CT_MarkerSize Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_MarkerSize
			{
				val = XmlHelper.ReadByte(node.Attributes["val"])
			};
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00011EF4 File Offset: 0x000100F4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", (int)this.val);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x04000448 RID: 1096
		private byte valField;
	}
}

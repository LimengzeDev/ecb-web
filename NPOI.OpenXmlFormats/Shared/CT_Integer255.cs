using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001A1 RID: 417
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_Integer255
	{
		// Token: 0x06000FFD RID: 4093 RVA: 0x00022FD4 File Offset: 0x000211D4
		public static CT_Integer255 Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Integer255
			{
				val = XmlHelper.ReadString(node.Attributes["m:val"])
			};
		}

		// Token: 0x06000FFE RID: 4094 RVA: 0x00023008 File Offset: 0x00021208
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "m:val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06000FFF RID: 4095 RVA: 0x00023048 File Offset: 0x00021248
		// (set) Token: 0x06001000 RID: 4096 RVA: 0x00023050 File Offset: 0x00021250
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string val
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

		// Token: 0x040008E0 RID: 2272
		private string valField;
	}
}

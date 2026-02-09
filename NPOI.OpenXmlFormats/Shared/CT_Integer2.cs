using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001A2 RID: 418
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_Integer2
	{
		// Token: 0x06001002 RID: 4098 RVA: 0x00023064 File Offset: 0x00021264
		public static CT_Integer2 Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Integer2
			{
				val = XmlHelper.ReadString(node.Attributes["m:val"])
			};
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x00023098 File Offset: 0x00021298
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "m:val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06001004 RID: 4100 RVA: 0x000230D8 File Offset: 0x000212D8
		// (set) Token: 0x06001005 RID: 4101 RVA: 0x000230E0 File Offset: 0x000212E0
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

		// Token: 0x040008E1 RID: 2273
		private string valField;
	}
}

using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x02000195 RID: 405
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_String
	{
		// Token: 0x06000FD2 RID: 4050 RVA: 0x00022A84 File Offset: 0x00020C84
		public static CT_String Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_String
			{
				val = XmlHelper.ReadString(node.Attributes["m:val"])
			};
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x00022AB8 File Offset: 0x00020CB8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "m:val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06000FD4 RID: 4052 RVA: 0x00022AF8 File Offset: 0x00020CF8
		// (set) Token: 0x06000FD5 RID: 4053 RVA: 0x00022B00 File Offset: 0x00020D00
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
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

		// Token: 0x040008BF RID: 2239
		private string valField;
	}
}

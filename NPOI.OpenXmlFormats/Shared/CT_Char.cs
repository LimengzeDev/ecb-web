using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001A5 RID: 421
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_Char
	{
		// Token: 0x06001011 RID: 4113 RVA: 0x00023214 File Offset: 0x00021414
		public static CT_Char Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Char
			{
				val = XmlHelper.ReadString(node.Attributes["m:val"])
			};
		}

		// Token: 0x06001012 RID: 4114 RVA: 0x00023248 File Offset: 0x00021448
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "m:val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06001013 RID: 4115 RVA: 0x00023288 File Offset: 0x00021488
		// (set) Token: 0x06001014 RID: 4116 RVA: 0x00023290 File Offset: 0x00021490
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

		// Token: 0x040008E4 RID: 2276
		private string valField;
	}
}

using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001B4 RID: 436
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_ManualBreak
	{
		// Token: 0x06001039 RID: 4153 RVA: 0x000237F8 File Offset: 0x000219F8
		public static CT_ManualBreak Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_ManualBreak
			{
				alnAt = XmlHelper.ReadString(node.Attributes["m:alnAt"])
			};
		}

		// Token: 0x0600103A RID: 4154 RVA: 0x0002382C File Offset: 0x00021A2C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "m:alnAt", this.alnAt);
			sw.Write(">");
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x0600103B RID: 4155 RVA: 0x0002386C File Offset: 0x00021A6C
		// (set) Token: 0x0600103C RID: 4156 RVA: 0x00023874 File Offset: 0x00021A74
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string alnAt
		{
			get
			{
				return this.alnAtField;
			}
			set
			{
				this.alnAtField = value;
			}
		}

		// Token: 0x0400090B RID: 2315
		private string alnAtField;
	}
}

using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020003AD RID: 941
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TextScale
	{
		// Token: 0x0600259E RID: 9630 RVA: 0x00065AB4 File Offset: 0x00063CB4
		public static CT_TextScale Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_TextScale
			{
				val = XmlHelper.ReadString(node.Attributes["w:val"])
			};
		}

		// Token: 0x0600259F RID: 9631 RVA: 0x00065AE8 File Offset: 0x00063CE8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x060025A0 RID: 9632 RVA: 0x00065B28 File Offset: 0x00063D28
		// (set) Token: 0x060025A1 RID: 9633 RVA: 0x00065B30 File Offset: 0x00063D30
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

		// Token: 0x04001679 RID: 5753
		private string valField;
	}
}

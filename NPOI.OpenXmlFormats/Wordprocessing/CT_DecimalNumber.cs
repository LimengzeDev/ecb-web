using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002A1 RID: 673
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_DecimalNumber
	{
		// Token: 0x06001E85 RID: 7813 RVA: 0x0004896C File Offset: 0x00046B6C
		public static CT_DecimalNumber Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_DecimalNumber
			{
				val = XmlHelper.ReadString(node.Attributes["w:val"])
			};
		}

		// Token: 0x06001E86 RID: 7814 RVA: 0x000489A0 File Offset: 0x00046BA0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val, true);
			sw.Write("/>");
		}

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x06001E87 RID: 7815 RVA: 0x000489D0 File Offset: 0x00046BD0
		// (set) Token: 0x06001E88 RID: 7816 RVA: 0x000489D8 File Offset: 0x00046BD8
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

		// Token: 0x04000F8F RID: 3983
		private string valField;
	}
}

using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002A6 RID: 678
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_SignedHpsMeasure
	{
		// Token: 0x06001E9C RID: 7836 RVA: 0x00048B94 File Offset: 0x00046D94
		public static CT_SignedHpsMeasure Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_SignedHpsMeasure
			{
				val = XmlHelper.ReadString(node.Attributes["w:val"])
			};
		}

		// Token: 0x06001E9D RID: 7837 RVA: 0x00048BC8 File Offset: 0x00046DC8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x06001E9E RID: 7838 RVA: 0x00048C08 File Offset: 0x00046E08
		// (set) Token: 0x06001E9F RID: 7839 RVA: 0x00048C10 File Offset: 0x00046E10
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

		// Token: 0x04000F94 RID: 3988
		private string valField;
	}
}

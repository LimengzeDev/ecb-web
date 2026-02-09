using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200036B RID: 875
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Text
	{
		// Token: 0x0600239B RID: 9115 RVA: 0x0005BE8C File Offset: 0x0005A08C
		public static CT_Text Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Text
			{
				space = XmlHelper.ReadString(node.Attributes["xml:space"]),
				Value = node.InnerText
			};
		}

		// Token: 0x0600239C RID: 9116 RVA: 0x0005BECC File Offset: 0x0005A0CC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			this.space = "preserve";
			XmlHelper.WriteAttribute(sw, "xml:space", this.space);
			sw.Write(">");
			sw.Write(XmlHelper.EncodeXml(this.valueField));
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x0600239D RID: 9117 RVA: 0x0005BF33 File Offset: 0x0005A133
		// (set) Token: 0x0600239E RID: 9118 RVA: 0x0005BF3B File Offset: 0x0005A13B
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://www.w3.org/XML/1998/namespace")]
		public string space
		{
			get
			{
				return this.spaceField;
			}
			set
			{
				this.spaceField = value;
			}
		}

		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x0600239F RID: 9119 RVA: 0x0005BF44 File Offset: 0x0005A144
		// (set) Token: 0x060023A0 RID: 9120 RVA: 0x0005BF4C File Offset: 0x0005A14C
		[XmlText]
		public string Value
		{
			get
			{
				return this.valueField;
			}
			set
			{
				this.valueField = value;
			}
		}

		// Token: 0x04001466 RID: 5222
		private string spaceField;

		// Token: 0x04001467 RID: 5223
		private string valueField;
	}
}

using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200033C RID: 828
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_SdtListItem
	{
		// Token: 0x0600229C RID: 8860 RVA: 0x000596C0 File Offset: 0x000578C0
		public static CT_SdtListItem Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_SdtListItem
			{
				displayText = XmlHelper.ReadString(node.Attributes["w:displayText"]),
				value = XmlHelper.ReadString(node.Attributes["w:value"])
			};
		}

		// Token: 0x0600229D RID: 8861 RVA: 0x00059710 File Offset: 0x00057910
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:displayText", this.displayText);
			XmlHelper.WriteAttribute(sw, "w:value", this.value);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x0600229E RID: 8862 RVA: 0x0005976C File Offset: 0x0005796C
		// (set) Token: 0x0600229F RID: 8863 RVA: 0x00059774 File Offset: 0x00057974
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string displayText
		{
			get
			{
				return this.displayTextField;
			}
			set
			{
				this.displayTextField = value;
			}
		}

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x060022A0 RID: 8864 RVA: 0x0005977D File Offset: 0x0005797D
		// (set) Token: 0x060022A1 RID: 8865 RVA: 0x00059785 File Offset: 0x00057985
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string value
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

		// Token: 0x04001372 RID: 4978
		private string displayTextField;

		// Token: 0x04001373 RID: 4979
		private string valueField;
	}
}

using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000358 RID: 856
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_FitText
	{
		// Token: 0x0600231F RID: 8991 RVA: 0x0005A7BC File Offset: 0x000589BC
		public static CT_FitText Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_FitText
			{
				val = XmlHelper.ReadULong(node.Attributes["w:val"]),
				id = XmlHelper.ReadString(node.Attributes["w:id"])
			};
		}

		// Token: 0x06002320 RID: 8992 RVA: 0x0005A80C File Offset: 0x00058A0C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val);
			XmlHelper.WriteAttribute(sw, "w:id", this.id);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000CCB RID: 3275
		// (get) Token: 0x06002321 RID: 8993 RVA: 0x0005A86A File Offset: 0x00058A6A
		// (set) Token: 0x06002322 RID: 8994 RVA: 0x0005A872 File Offset: 0x00058A72
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong val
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

		// Token: 0x17000CCC RID: 3276
		// (get) Token: 0x06002323 RID: 8995 RVA: 0x0005A87B File Offset: 0x00058A7B
		// (set) Token: 0x06002324 RID: 8996 RVA: 0x0005A883 File Offset: 0x00058A83
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x04001409 RID: 5129
		private ulong valField;

		// Token: 0x0400140A RID: 5130
		private string idField;
	}
}

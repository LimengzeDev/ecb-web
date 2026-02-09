using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000645 RID: 1605
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_DocVar
	{
		// Token: 0x060043AB RID: 17323 RVA: 0x000A14B0 File Offset: 0x0009F6B0
		public static CT_DocVar Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_DocVar
			{
				name = XmlHelper.ReadString(node.Attributes["w:name"]),
				val = XmlHelper.ReadString(node.Attributes["w:val"])
			};
		}

		// Token: 0x060043AC RID: 17324 RVA: 0x000A1500 File Offset: 0x0009F700
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:name", this.name);
			XmlHelper.WriteAttribute(sw, "w:val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x170019C6 RID: 6598
		// (get) Token: 0x060043AD RID: 17325 RVA: 0x000A155C File Offset: 0x0009F75C
		// (set) Token: 0x060043AE RID: 17326 RVA: 0x000A1564 File Offset: 0x0009F764
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x170019C7 RID: 6599
		// (get) Token: 0x060043AF RID: 17327 RVA: 0x000A156D File Offset: 0x0009F76D
		// (set) Token: 0x060043B0 RID: 17328 RVA: 0x000A1575 File Offset: 0x0009F775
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

		// Token: 0x04002AD5 RID: 10965
		private string nameField;

		// Token: 0x04002AD6 RID: 10966
		private string valField;
	}
}

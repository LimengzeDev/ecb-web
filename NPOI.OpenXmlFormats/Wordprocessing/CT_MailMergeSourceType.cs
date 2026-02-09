using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000638 RID: 1592
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_MailMergeSourceType
	{
		// Token: 0x060042B6 RID: 17078 RVA: 0x0009F134 File Offset: 0x0009D334
		public static CT_MailMergeSourceType Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_MailMergeSourceType ct_MailMergeSourceType = new CT_MailMergeSourceType();
			if (node.Attributes["w:val"] != null)
			{
				ct_MailMergeSourceType.val = (ST_MailMergeSourceType)Enum.Parse(typeof(ST_MailMergeSourceType), node.Attributes["w:val"].Value);
			}
			return ct_MailMergeSourceType;
		}

		// Token: 0x060042B7 RID: 17079 RVA: 0x0009F190 File Offset: 0x0009D390
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001959 RID: 6489
		// (get) Token: 0x060042B8 RID: 17080 RVA: 0x0009F1E5 File Offset: 0x0009D3E5
		// (set) Token: 0x060042B9 RID: 17081 RVA: 0x0009F1ED File Offset: 0x0009D3ED
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_MailMergeSourceType val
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

		// Token: 0x04002A51 RID: 10833
		private ST_MailMergeSourceType valField;
	}
}

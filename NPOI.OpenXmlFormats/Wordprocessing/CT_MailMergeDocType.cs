using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000631 RID: 1585
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_MailMergeDocType
	{
		// Token: 0x06004294 RID: 17044 RVA: 0x0009EB28 File Offset: 0x0009CD28
		public static CT_MailMergeDocType Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_MailMergeDocType ct_MailMergeDocType = new CT_MailMergeDocType();
			if (node.Attributes["w:val"] != null)
			{
				ct_MailMergeDocType.val = (ST_MailMergeDocType)Enum.Parse(typeof(ST_MailMergeDocType), node.Attributes["w:val"].Value);
			}
			return ct_MailMergeDocType;
		}

		// Token: 0x06004295 RID: 17045 RVA: 0x0009EB84 File Offset: 0x0009CD84
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x1700194E RID: 6478
		// (get) Token: 0x06004296 RID: 17046 RVA: 0x0009EBD9 File Offset: 0x0009CDD9
		// (set) Token: 0x06004297 RID: 17047 RVA: 0x0009EBE1 File Offset: 0x0009CDE1
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_MailMergeDocType val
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

		// Token: 0x04002A33 RID: 10803
		private ST_MailMergeDocType valField;
	}
}

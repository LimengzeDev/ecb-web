using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000633 RID: 1587
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_MailMergeDataType
	{
		// Token: 0x06004299 RID: 17049 RVA: 0x0009EBF4 File Offset: 0x0009CDF4
		public static CT_MailMergeDataType Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_MailMergeDataType ct_MailMergeDataType = new CT_MailMergeDataType();
			if (node.Attributes["w:val"] != null)
			{
				ct_MailMergeDataType.val = (ST_MailMergeDataType)Enum.Parse(typeof(ST_MailMergeDataType), node.Attributes["w:val"].Value);
			}
			return ct_MailMergeDataType;
		}

		// Token: 0x0600429A RID: 17050 RVA: 0x0009EC50 File Offset: 0x0009CE50
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x1700194F RID: 6479
		// (get) Token: 0x0600429B RID: 17051 RVA: 0x0009ECA5 File Offset: 0x0009CEA5
		// (set) Token: 0x0600429C RID: 17052 RVA: 0x0009ECAD File Offset: 0x0009CEAD
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_MailMergeDataType val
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

		// Token: 0x04002A3B RID: 10811
		private ST_MailMergeDataType valField;
	}
}

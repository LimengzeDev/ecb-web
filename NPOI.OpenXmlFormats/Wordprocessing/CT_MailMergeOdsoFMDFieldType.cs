using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200063B RID: 1595
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_MailMergeOdsoFMDFieldType
	{
		// Token: 0x060042CA RID: 17098 RVA: 0x0009F470 File Offset: 0x0009D670
		public static CT_MailMergeOdsoFMDFieldType Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_MailMergeOdsoFMDFieldType ct_MailMergeOdsoFMDFieldType = new CT_MailMergeOdsoFMDFieldType();
			if (node.Attributes["w:val"] != null)
			{
				ct_MailMergeOdsoFMDFieldType.val = (ST_MailMergeOdsoFMDFieldType)Enum.Parse(typeof(ST_MailMergeOdsoFMDFieldType), node.Attributes["w:val"].Value);
			}
			return ct_MailMergeOdsoFMDFieldType;
		}

		// Token: 0x060042CB RID: 17099 RVA: 0x0009F4CC File Offset: 0x0009D6CC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001960 RID: 6496
		// (get) Token: 0x060042CC RID: 17100 RVA: 0x0009F521 File Offset: 0x0009D721
		// (set) Token: 0x060042CD RID: 17101 RVA: 0x0009F529 File Offset: 0x0009D729
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_MailMergeOdsoFMDFieldType val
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

		// Token: 0x04002A62 RID: 10850
		private ST_MailMergeOdsoFMDFieldType valField;
	}
}

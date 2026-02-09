using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000635 RID: 1589
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_MailMergeDest
	{
		// Token: 0x0600429E RID: 17054 RVA: 0x0009ECC0 File Offset: 0x0009CEC0
		public static CT_MailMergeDest Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_MailMergeDest ct_MailMergeDest = new CT_MailMergeDest();
			if (node.Attributes["w:val"] != null)
			{
				ct_MailMergeDest.val = (ST_MailMergeDest)Enum.Parse(typeof(ST_MailMergeDest), node.Attributes["w:val"].Value);
			}
			return ct_MailMergeDest;
		}

		// Token: 0x0600429F RID: 17055 RVA: 0x0009ED1C File Offset: 0x0009CF1C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001950 RID: 6480
		// (get) Token: 0x060042A0 RID: 17056 RVA: 0x0009ED71 File Offset: 0x0009CF71
		// (set) Token: 0x060042A1 RID: 17057 RVA: 0x0009ED79 File Offset: 0x0009CF79
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_MailMergeDest val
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

		// Token: 0x04002A43 RID: 10819
		private ST_MailMergeDest valField;
	}
}

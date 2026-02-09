using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200062E RID: 1582
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_DocType
	{
		// Token: 0x0600426C RID: 17004 RVA: 0x0009E4D4 File Offset: 0x0009C6D4
		public static CT_DocType Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DocType ct_DocType = new CT_DocType();
			if (node.Attributes["w:val"] != null)
			{
				ct_DocType.val = (ST_DocType)Enum.Parse(typeof(ST_DocType), node.Attributes["w:val"].Value);
			}
			return ct_DocType;
		}

		// Token: 0x0600426D RID: 17005 RVA: 0x0009E530 File Offset: 0x0009C730
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x1700193D RID: 6461
		// (get) Token: 0x0600426E RID: 17006 RVA: 0x0009E585 File Offset: 0x0009C785
		// (set) Token: 0x0600426F RID: 17007 RVA: 0x0009E58D File Offset: 0x0009C78D
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_DocType val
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

		// Token: 0x04002A1E RID: 10782
		private ST_DocType valField;
	}
}

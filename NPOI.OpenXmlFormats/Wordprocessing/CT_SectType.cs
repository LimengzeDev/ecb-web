using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000328 RID: 808
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_SectType
	{
		// Token: 0x0600220B RID: 8715 RVA: 0x00054B08 File Offset: 0x00052D08
		public static CT_SectType Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SectType ct_SectType = new CT_SectType();
			if (node.Attributes["w:val"] != null)
			{
				ct_SectType.val = (ST_SectionMark)Enum.Parse(typeof(ST_SectionMark), node.Attributes["w:val"].Value);
			}
			return ct_SectType;
		}

		// Token: 0x0600220C RID: 8716 RVA: 0x00054B64 File Offset: 0x00052D64
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x0600220D RID: 8717 RVA: 0x00054BB9 File Offset: 0x00052DB9
		// (set) Token: 0x0600220E RID: 8718 RVA: 0x00054BC1 File Offset: 0x00052DC1
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_SectionMark val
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

		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x0600220F RID: 8719 RVA: 0x00054BCA File Offset: 0x00052DCA
		// (set) Token: 0x06002210 RID: 8720 RVA: 0x00054BD2 File Offset: 0x00052DD2
		[XmlIgnore]
		public bool valSpecified
		{
			get
			{
				return this.valFieldSpecified;
			}
			set
			{
				this.valFieldSpecified = value;
			}
		}

		// Token: 0x040012D3 RID: 4819
		private ST_SectionMark valField;

		// Token: 0x040012D4 RID: 4820
		private bool valFieldSpecified;
	}
}

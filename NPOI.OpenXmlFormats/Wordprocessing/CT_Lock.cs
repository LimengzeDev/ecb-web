using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000344 RID: 836
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Lock
	{
		// Token: 0x060022D0 RID: 8912 RVA: 0x00059E1C File Offset: 0x0005801C
		public static CT_Lock Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Lock ct_Lock = new CT_Lock();
			if (node.Attributes["w:val"] != null)
			{
				ct_Lock.val = (ST_Lock)Enum.Parse(typeof(ST_Lock), node.Attributes["w:val"].Value);
			}
			return ct_Lock;
		}

		// Token: 0x060022D1 RID: 8913 RVA: 0x00059E78 File Offset: 0x00058078
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x060022D2 RID: 8914 RVA: 0x00059ECD File Offset: 0x000580CD
		// (set) Token: 0x060022D3 RID: 8915 RVA: 0x00059ED5 File Offset: 0x000580D5
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_Lock val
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

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x060022D4 RID: 8916 RVA: 0x00059EDE File Offset: 0x000580DE
		// (set) Token: 0x060022D5 RID: 8917 RVA: 0x00059EE6 File Offset: 0x000580E6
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

		// Token: 0x04001392 RID: 5010
		private ST_Lock valField;

		// Token: 0x04001393 RID: 5011
		private bool valFieldSpecified;
	}
}

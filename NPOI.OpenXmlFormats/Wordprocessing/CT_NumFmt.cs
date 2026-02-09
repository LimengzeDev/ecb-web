using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200030B RID: 779
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_NumFmt
	{
		// Token: 0x06002112 RID: 8466 RVA: 0x0005279C File Offset: 0x0005099C
		public static CT_NumFmt Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_NumFmt ct_NumFmt = new CT_NumFmt();
			if (node.Attributes["w:val"] != null)
			{
				ct_NumFmt.val = (ST_NumberFormat)Enum.Parse(typeof(ST_NumberFormat), node.Attributes["w:val"].Value);
			}
			return ct_NumFmt;
		}

		// Token: 0x06002113 RID: 8467 RVA: 0x000527F6 File Offset: 0x000509F6
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write("/>");
		}

		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x06002114 RID: 8468 RVA: 0x0005282F File Offset: 0x00050A2F
		// (set) Token: 0x06002115 RID: 8469 RVA: 0x00052837 File Offset: 0x00050A37
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_NumberFormat val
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

		// Token: 0x04001213 RID: 4627
		private ST_NumberFormat valField;
	}
}

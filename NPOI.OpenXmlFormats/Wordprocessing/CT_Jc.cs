using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000394 RID: 916
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Jc
	{
		// Token: 0x060024D2 RID: 9426 RVA: 0x000629D8 File Offset: 0x00060BD8
		public static CT_Jc Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Jc ct_Jc = new CT_Jc();
			if (node.Attributes["w:val"] != null)
			{
				ct_Jc.val = (ST_Jc)Enum.Parse(typeof(ST_Jc), node.Attributes["w:val"].Value);
			}
			return ct_Jc;
		}

		// Token: 0x060024D3 RID: 9427 RVA: 0x00062A32 File Offset: 0x00060C32
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write("/>");
		}

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x060024D4 RID: 9428 RVA: 0x00062A6B File Offset: 0x00060C6B
		// (set) Token: 0x060024D5 RID: 9429 RVA: 0x00062A73 File Offset: 0x00060C73
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_Jc val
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

		// Token: 0x04001588 RID: 5512
		private ST_Jc valField;
	}
}

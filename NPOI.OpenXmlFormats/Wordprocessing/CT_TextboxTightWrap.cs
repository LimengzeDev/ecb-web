using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200039A RID: 922
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TextboxTightWrap
	{
		// Token: 0x060024E1 RID: 9441 RVA: 0x00062BFC File Offset: 0x00060DFC
		public static CT_TextboxTightWrap Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TextboxTightWrap ct_TextboxTightWrap = new CT_TextboxTightWrap();
			if (node.Attributes["w:val"] != null)
			{
				ct_TextboxTightWrap.val = (ST_TextboxTightWrap)Enum.Parse(typeof(ST_TextboxTightWrap), node.Attributes["w:val"].Value);
			}
			return ct_TextboxTightWrap;
		}

		// Token: 0x060024E2 RID: 9442 RVA: 0x00062C58 File Offset: 0x00060E58
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x060024E3 RID: 9443 RVA: 0x00062CAD File Offset: 0x00060EAD
		// (set) Token: 0x060024E4 RID: 9444 RVA: 0x00062CB5 File Offset: 0x00060EB5
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_TextboxTightWrap val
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

		// Token: 0x040015A3 RID: 5539
		private ST_TextboxTightWrap valField;
	}
}

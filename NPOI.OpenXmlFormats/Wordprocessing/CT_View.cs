using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000627 RID: 1575
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_View
	{
		// Token: 0x06004242 RID: 16962 RVA: 0x0009DF54 File Offset: 0x0009C154
		public static CT_View Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_View ct_View = new CT_View();
			if (node.Attributes["w:val"] != null)
			{
				ct_View.val = (ST_View)Enum.Parse(typeof(ST_View), node.Attributes["w:val"].Value);
			}
			return ct_View;
		}

		// Token: 0x06004243 RID: 16963 RVA: 0x0009DFB0 File Offset: 0x0009C1B0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x1700192E RID: 6446
		// (get) Token: 0x06004244 RID: 16964 RVA: 0x0009E005 File Offset: 0x0009C205
		// (set) Token: 0x06004245 RID: 16965 RVA: 0x0009E00D File Offset: 0x0009C20D
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_View val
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

		// Token: 0x04002A00 RID: 10752
		private ST_View valField;
	}
}

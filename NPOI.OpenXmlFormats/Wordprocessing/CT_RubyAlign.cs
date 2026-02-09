using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200038E RID: 910
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_RubyAlign
	{
		// Token: 0x060024AE RID: 9390 RVA: 0x00061A30 File Offset: 0x0005FC30
		public static CT_RubyAlign Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_RubyAlign ct_RubyAlign = new CT_RubyAlign();
			if (node.Attributes["w:val"] != null)
			{
				ct_RubyAlign.val = (ST_RubyAlign)Enum.Parse(typeof(ST_RubyAlign), node.Attributes["w:val"].Value);
			}
			return ct_RubyAlign;
		}

		// Token: 0x060024AF RID: 9391 RVA: 0x00061A8C File Offset: 0x0005FC8C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x060024B0 RID: 9392 RVA: 0x00061AE1 File Offset: 0x0005FCE1
		// (set) Token: 0x060024B1 RID: 9393 RVA: 0x00061AE9 File Offset: 0x0005FCE9
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_RubyAlign val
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

		// Token: 0x0400155A RID: 5466
		private ST_RubyAlign valField;
	}
}

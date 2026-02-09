using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000398 RID: 920
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TextAlignment
	{
		// Token: 0x060024DC RID: 9436 RVA: 0x00062B50 File Offset: 0x00060D50
		public static CT_TextAlignment Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TextAlignment ct_TextAlignment = new CT_TextAlignment();
			if (node.Attributes["w:val"] != null)
			{
				ct_TextAlignment.val = (ST_TextAlignment)Enum.Parse(typeof(ST_TextAlignment), node.Attributes["w:val"].Value);
			}
			return ct_TextAlignment;
		}

		// Token: 0x060024DD RID: 9437 RVA: 0x00062BAA File Offset: 0x00060DAA
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write("/>");
		}

		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x060024DE RID: 9438 RVA: 0x00062BE3 File Offset: 0x00060DE3
		// (set) Token: 0x060024DF RID: 9439 RVA: 0x00062BEB File Offset: 0x00060DEB
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_TextAlignment val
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

		// Token: 0x0400159C RID: 5532
		private ST_TextAlignment valField;
	}
}

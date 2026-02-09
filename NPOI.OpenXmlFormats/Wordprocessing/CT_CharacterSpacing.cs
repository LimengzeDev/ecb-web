using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000640 RID: 1600
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_CharacterSpacing
	{
		// Token: 0x06004313 RID: 17171 RVA: 0x0009FD84 File Offset: 0x0009DF84
		public static CT_CharacterSpacing Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CharacterSpacing ct_CharacterSpacing = new CT_CharacterSpacing();
			if (node.Attributes["w:val"] != null)
			{
				ct_CharacterSpacing.val = (ST_CharacterSpacing)Enum.Parse(typeof(ST_CharacterSpacing), node.Attributes["w:val"].Value);
			}
			return ct_CharacterSpacing;
		}

		// Token: 0x06004314 RID: 17172 RVA: 0x0009FDDE File Offset: 0x0009DFDE
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write("/>");
		}

		// Token: 0x17001980 RID: 6528
		// (get) Token: 0x06004315 RID: 17173 RVA: 0x0009FE17 File Offset: 0x0009E017
		// (set) Token: 0x06004316 RID: 17174 RVA: 0x0009FE1F File Offset: 0x0009E01F
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_CharacterSpacing val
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

		// Token: 0x04002A8B RID: 10891
		private ST_CharacterSpacing valField;
	}
}

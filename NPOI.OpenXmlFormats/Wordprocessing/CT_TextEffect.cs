using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020003B2 RID: 946
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TextEffect
	{
		// Token: 0x060025C6 RID: 9670 RVA: 0x00065FB0 File Offset: 0x000641B0
		public static CT_TextEffect Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TextEffect ct_TextEffect = new CT_TextEffect();
			if (node.Attributes["w:val"] != null)
			{
				ct_TextEffect.val = (ST_TextEffect)Enum.Parse(typeof(ST_TextEffect), node.Attributes["w:val"].Value);
			}
			return ct_TextEffect;
		}

		// Token: 0x060025C7 RID: 9671 RVA: 0x0006600A File Offset: 0x0006420A
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write("/>");
		}

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x060025C8 RID: 9672 RVA: 0x00066043 File Offset: 0x00064243
		// (set) Token: 0x060025C9 RID: 9673 RVA: 0x0006604B File Offset: 0x0006424B
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_TextEffect val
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

		// Token: 0x0400169A RID: 5786
		private ST_TextEffect valField;
	}
}

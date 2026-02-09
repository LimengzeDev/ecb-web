using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020003A8 RID: 936
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_VerticalJc
	{
		// Token: 0x06002580 RID: 9600 RVA: 0x000656C4 File Offset: 0x000638C4
		public static CT_VerticalJc Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_VerticalJc ct_VerticalJc = new CT_VerticalJc();
			if (node.Attributes["w:val"] != null)
			{
				ct_VerticalJc.val = (ST_VerticalJc)Enum.Parse(typeof(ST_VerticalJc), node.Attributes["w:val"].Value);
			}
			return ct_VerticalJc;
		}

		// Token: 0x06002581 RID: 9601 RVA: 0x0006571E File Offset: 0x0006391E
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write("/>");
		}

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x06002582 RID: 9602 RVA: 0x00065757 File Offset: 0x00063957
		// (set) Token: 0x06002583 RID: 9603 RVA: 0x0006575F File Offset: 0x0006395F
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_VerticalJc val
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

		// Token: 0x0400163B RID: 5691
		private ST_VerticalJc valField;
	}
}

using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000322 RID: 802
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_PaperSource
	{
		// Token: 0x060021DE RID: 8670 RVA: 0x0005450C File Offset: 0x0005270C
		public static CT_PaperSource Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_PaperSource
			{
				first = XmlHelper.ReadString(node.Attributes["w:first"]),
				other = XmlHelper.ReadString(node.Attributes["w:other"])
			};
		}

		// Token: 0x060021DF RID: 8671 RVA: 0x0005455C File Offset: 0x0005275C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:first", this.first);
			XmlHelper.WriteAttribute(sw, "w:other", this.other);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x060021E0 RID: 8672 RVA: 0x000545B8 File Offset: 0x000527B8
		// (set) Token: 0x060021E1 RID: 8673 RVA: 0x000545C0 File Offset: 0x000527C0
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string first
		{
			get
			{
				return this.firstField;
			}
			set
			{
				this.firstField = value;
			}
		}

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x060021E2 RID: 8674 RVA: 0x000545C9 File Offset: 0x000527C9
		// (set) Token: 0x060021E3 RID: 8675 RVA: 0x000545D1 File Offset: 0x000527D1
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string other
		{
			get
			{
				return this.otherField;
			}
			set
			{
				this.otherField = value;
			}
		}

		// Token: 0x040012B7 RID: 4791
		private string firstField;

		// Token: 0x040012B8 RID: 4792
		private string otherField;
	}
}

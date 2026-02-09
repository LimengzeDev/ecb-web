using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000642 RID: 1602
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Kinsoku
	{
		// Token: 0x06004318 RID: 17176 RVA: 0x0009FE30 File Offset: 0x0009E030
		public static CT_Kinsoku Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Kinsoku
			{
				lang = XmlHelper.ReadString(node.Attributes["w:lang"]),
				val = XmlHelper.ReadString(node.Attributes["w:val"])
			};
		}

		// Token: 0x06004319 RID: 17177 RVA: 0x0009FE80 File Offset: 0x0009E080
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:lang", this.lang);
			XmlHelper.WriteAttribute(sw, "w:val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001981 RID: 6529
		// (get) Token: 0x0600431A RID: 17178 RVA: 0x0009FEDC File Offset: 0x0009E0DC
		// (set) Token: 0x0600431B RID: 17179 RVA: 0x0009FEE4 File Offset: 0x0009E0E4
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string lang
		{
			get
			{
				return this.langField;
			}
			set
			{
				this.langField = value;
			}
		}

		// Token: 0x17001982 RID: 6530
		// (get) Token: 0x0600431C RID: 17180 RVA: 0x0009FEED File Offset: 0x0009E0ED
		// (set) Token: 0x0600431D RID: 17181 RVA: 0x0009FEF5 File Offset: 0x0009E0F5
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string val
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

		// Token: 0x04002A90 RID: 10896
		private string langField;

		// Token: 0x04002A91 RID: 10897
		private string valField;
	}
}

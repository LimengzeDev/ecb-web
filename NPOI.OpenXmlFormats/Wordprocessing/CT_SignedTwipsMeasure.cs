using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002A3 RID: 675
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_SignedTwipsMeasure
	{
		// Token: 0x06001E8F RID: 7823 RVA: 0x00048A6C File Offset: 0x00046C6C
		public static CT_SignedTwipsMeasure Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_SignedTwipsMeasure
			{
				val = XmlHelper.ReadString(node.Attributes["w:val"])
			};
		}

		// Token: 0x06001E90 RID: 7824 RVA: 0x00048AA0 File Offset: 0x00046CA0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x06001E91 RID: 7825 RVA: 0x00048AE0 File Offset: 0x00046CE0
		// (set) Token: 0x06001E92 RID: 7826 RVA: 0x00048AE8 File Offset: 0x00046CE8
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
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

		// Token: 0x04000F91 RID: 3985
		private string valField;
	}
}

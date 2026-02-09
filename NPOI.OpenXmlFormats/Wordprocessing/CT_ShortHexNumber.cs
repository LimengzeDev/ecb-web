using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200029F RID: 671
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_ShortHexNumber
	{
		// Token: 0x06001E7D RID: 7805 RVA: 0x000488C4 File Offset: 0x00046AC4
		public static CT_ShortHexNumber Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_ShortHexNumber
			{
				val = XmlHelper.ReadBytes(node.Attributes["w:val"])
			};
		}

		// Token: 0x06001E7E RID: 7806 RVA: 0x000488F8 File Offset: 0x00046AF8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x06001E7F RID: 7807 RVA: 0x00048938 File Offset: 0x00046B38
		// (set) Token: 0x06001E80 RID: 7808 RVA: 0x00048940 File Offset: 0x00046B40
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] val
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

		// Token: 0x04000F8D RID: 3981
		private byte[] valField;
	}
}

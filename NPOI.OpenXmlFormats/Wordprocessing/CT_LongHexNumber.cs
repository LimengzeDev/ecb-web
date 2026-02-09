using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200029E RID: 670
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_LongHexNumber
	{
		// Token: 0x06001E78 RID: 7800 RVA: 0x00048848 File Offset: 0x00046A48
		public static CT_LongHexNumber Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_LongHexNumber
			{
				val = XmlHelper.ReadBytes(node.Attributes["w:val"])
			};
		}

		// Token: 0x06001E79 RID: 7801 RVA: 0x0004887C File Offset: 0x00046A7C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val);
			sw.Write("/>");
		}

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x06001E7A RID: 7802 RVA: 0x000488AB File Offset: 0x00046AAB
		// (set) Token: 0x06001E7B RID: 7803 RVA: 0x000488B3 File Offset: 0x00046AB3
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

		// Token: 0x04000F8C RID: 3980
		private byte[] valField;
	}
}

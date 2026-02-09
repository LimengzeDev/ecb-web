using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002A2 RID: 674
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_TwipsMeasure
	{
		// Token: 0x06001E8A RID: 7818 RVA: 0x000489EC File Offset: 0x00046BEC
		public static CT_TwipsMeasure Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_TwipsMeasure
			{
				val = XmlHelper.ReadULong(node.Attributes["w:val"])
			};
		}

		// Token: 0x06001E8B RID: 7819 RVA: 0x00048A20 File Offset: 0x00046C20
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val);
			sw.Write("/>");
		}

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x06001E8C RID: 7820 RVA: 0x00048A51 File Offset: 0x00046C51
		// (set) Token: 0x06001E8D RID: 7821 RVA: 0x00048A59 File Offset: 0x00046C59
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong val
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

		// Token: 0x04000F90 RID: 3984
		private ulong valField;
	}
}

using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x0200019A RID: 410
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_TwipsMeasure
	{
		// Token: 0x06000FE3 RID: 4067 RVA: 0x00022CA0 File Offset: 0x00020EA0
		public static CT_TwipsMeasure Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_TwipsMeasure
			{
				val = XmlHelper.ReadUInt(node.Attributes["m:val"])
			};
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x00022CD4 File Offset: 0x00020ED4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "m:val", this.val, true);
			sw.Write("/>");
		}

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06000FE5 RID: 4069 RVA: 0x00022D06 File Offset: 0x00020F06
		// (set) Token: 0x06000FE6 RID: 4070 RVA: 0x00022D0E File Offset: 0x00020F0E
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public uint val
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

		// Token: 0x040008CB RID: 2251
		private uint valField;
	}
}

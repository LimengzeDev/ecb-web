using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200058C RID: 1420
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_FontName
	{
		// Token: 0x06003840 RID: 14400 RVA: 0x0008861C File Offset: 0x0008681C
		public static CT_FontName Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_FontName
			{
				val = XmlHelper.ReadString(node.Attributes["val"])
			};
		}

		// Token: 0x06003841 RID: 14401 RVA: 0x00088650 File Offset: 0x00086850
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val);
			sw.Write("/>");
		}

		// Token: 0x170014D9 RID: 5337
		// (get) Token: 0x06003842 RID: 14402 RVA: 0x0008867F File Offset: 0x0008687F
		// (set) Token: 0x06003843 RID: 14403 RVA: 0x00088687 File Offset: 0x00086887
		[XmlAttribute]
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

		// Token: 0x04002382 RID: 9090
		private string valField;
	}
}

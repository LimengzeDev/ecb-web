using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200058D RID: 1421
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_FontSize
	{
		// Token: 0x06003845 RID: 14405 RVA: 0x00088698 File Offset: 0x00086898
		public static CT_FontSize Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_FontSize
			{
				val = XmlHelper.ReadDouble(node.Attributes["val"])
			};
		}

		// Token: 0x06003846 RID: 14406 RVA: 0x000886CC File Offset: 0x000868CC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val);
			sw.Write("/>");
		}

		// Token: 0x170014DA RID: 5338
		// (get) Token: 0x06003847 RID: 14407 RVA: 0x000886FB File Offset: 0x000868FB
		// (set) Token: 0x06003848 RID: 14408 RVA: 0x00088703 File Offset: 0x00086903
		[XmlAttribute]
		public double val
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

		// Token: 0x04002383 RID: 9091
		private double valField;
	}
}

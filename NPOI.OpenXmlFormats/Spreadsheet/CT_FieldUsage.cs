using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000208 RID: 520
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_FieldUsage
	{
		// Token: 0x06001435 RID: 5173 RVA: 0x00030338 File Offset: 0x0002E538
		public static CT_FieldUsage Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FieldUsage ct_FieldUsage = new CT_FieldUsage();
			if (node.Attributes["x"] != null)
			{
				ct_FieldUsage.x = XmlHelper.ReadInt(node.Attributes["x"]);
			}
			return ct_FieldUsage;
		}

		// Token: 0x06001436 RID: 5174 RVA: 0x0003037E File Offset: 0x0002E57E
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "x", this.x);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06001437 RID: 5175 RVA: 0x000303BE File Offset: 0x0002E5BE
		// (set) Token: 0x06001438 RID: 5176 RVA: 0x000303C6 File Offset: 0x0002E5C6
		[XmlAttribute]
		public int x
		{
			get
			{
				return this.xField;
			}
			set
			{
				this.xField = value;
			}
		}

		// Token: 0x04000B1E RID: 2846
		private int xField;
	}
}

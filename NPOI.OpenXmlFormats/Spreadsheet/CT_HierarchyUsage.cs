using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200024F RID: 591
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_HierarchyUsage
	{
		// Token: 0x0600187E RID: 6270 RVA: 0x0003AF80 File Offset: 0x00039180
		public static CT_HierarchyUsage Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_HierarchyUsage ct_HierarchyUsage = new CT_HierarchyUsage();
			if (node.Attributes["hierarchyUsage"] != null)
			{
				ct_HierarchyUsage.hierarchyUsage = XmlHelper.ReadInt(node.Attributes["hierarchyUsage"]);
			}
			return ct_HierarchyUsage;
		}

		// Token: 0x0600187F RID: 6271 RVA: 0x0003AFC6 File Offset: 0x000391C6
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "hierarchyUsage", this.hierarchyUsage);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x06001880 RID: 6272 RVA: 0x0003B006 File Offset: 0x00039206
		// (set) Token: 0x06001881 RID: 6273 RVA: 0x0003B00E File Offset: 0x0003920E
		[XmlAttribute]
		public int hierarchyUsage
		{
			get
			{
				return this.hierarchyUsageField;
			}
			set
			{
				this.hierarchyUsageField = value;
			}
		}

		// Token: 0x04000D4E RID: 3406
		private int hierarchyUsageField;
	}
}

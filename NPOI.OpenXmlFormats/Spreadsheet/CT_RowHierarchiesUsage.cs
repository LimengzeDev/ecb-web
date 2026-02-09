using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200024E RID: 590
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_RowHierarchiesUsage
	{
		// Token: 0x06001875 RID: 6261 RVA: 0x0003ADDC File Offset: 0x00038FDC
		public static CT_RowHierarchiesUsage Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_RowHierarchiesUsage ct_RowHierarchiesUsage = new CT_RowHierarchiesUsage();
			if (node.Attributes["count"] != null)
			{
				ct_RowHierarchiesUsage.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_RowHierarchiesUsage.rowHierarchyUsage = new List<CT_HierarchyUsage>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "rowHierarchyUsage")
				{
					ct_RowHierarchiesUsage.rowHierarchyUsage.Add(CT_HierarchyUsage.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_RowHierarchiesUsage;
		}

		// Token: 0x06001876 RID: 6262 RVA: 0x0003AE98 File Offset: 0x00039098
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.rowHierarchyUsage != null)
			{
				foreach (CT_HierarchyUsage ct_HierarchyUsage in this.rowHierarchyUsage)
				{
					ct_HierarchyUsage.Write(sw, "rowHierarchyUsage");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001877 RID: 6263 RVA: 0x0003AF38 File Offset: 0x00039138
		public CT_RowHierarchiesUsage()
		{
			this.rowHierarchyUsageField = new List<CT_HierarchyUsage>();
		}

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x06001878 RID: 6264 RVA: 0x0003AF4B File Offset: 0x0003914B
		// (set) Token: 0x06001879 RID: 6265 RVA: 0x0003AF53 File Offset: 0x00039153
		[XmlElement("rowHierarchyUsage", Order = 0)]
		public List<CT_HierarchyUsage> rowHierarchyUsage
		{
			get
			{
				return this.rowHierarchyUsageField;
			}
			set
			{
				this.rowHierarchyUsageField = value;
			}
		}

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x0600187A RID: 6266 RVA: 0x0003AF5C File Offset: 0x0003915C
		// (set) Token: 0x0600187B RID: 6267 RVA: 0x0003AF64 File Offset: 0x00039164
		[XmlAttribute]
		public uint count
		{
			get
			{
				return this.countField;
			}
			set
			{
				this.countField = value;
			}
		}

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x0600187C RID: 6268 RVA: 0x0003AF6D File Offset: 0x0003916D
		// (set) Token: 0x0600187D RID: 6269 RVA: 0x0003AF75 File Offset: 0x00039175
		[XmlIgnore]
		public bool countSpecified
		{
			get
			{
				return this.countFieldSpecified;
			}
			set
			{
				this.countFieldSpecified = value;
			}
		}

		// Token: 0x04000D4B RID: 3403
		private List<CT_HierarchyUsage> rowHierarchyUsageField;

		// Token: 0x04000D4C RID: 3404
		private uint countField;

		// Token: 0x04000D4D RID: 3405
		private bool countFieldSpecified;
	}
}

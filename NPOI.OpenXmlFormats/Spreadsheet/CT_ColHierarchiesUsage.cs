using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000250 RID: 592
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_ColHierarchiesUsage
	{
		// Token: 0x06001883 RID: 6275 RVA: 0x0003B020 File Offset: 0x00039220
		public static CT_ColHierarchiesUsage Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ColHierarchiesUsage ct_ColHierarchiesUsage = new CT_ColHierarchiesUsage();
			if (node.Attributes["count"] != null)
			{
				ct_ColHierarchiesUsage.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_ColHierarchiesUsage.colHierarchyUsage = new List<CT_HierarchyUsage>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "colHierarchyUsage")
				{
					ct_ColHierarchiesUsage.colHierarchyUsage.Add(CT_HierarchyUsage.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_ColHierarchiesUsage;
		}

		// Token: 0x06001884 RID: 6276 RVA: 0x0003B0DC File Offset: 0x000392DC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.colHierarchyUsage != null)
			{
				foreach (CT_HierarchyUsage ct_HierarchyUsage in this.colHierarchyUsage)
				{
					ct_HierarchyUsage.Write(sw, "colHierarchyUsage");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001885 RID: 6277 RVA: 0x0003B17C File Offset: 0x0003937C
		public CT_ColHierarchiesUsage()
		{
			this.colHierarchyUsageField = new List<CT_HierarchyUsage>();
		}

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06001886 RID: 6278 RVA: 0x0003B18F File Offset: 0x0003938F
		// (set) Token: 0x06001887 RID: 6279 RVA: 0x0003B197 File Offset: 0x00039397
		[XmlElement("colHierarchyUsage", Order = 0)]
		public List<CT_HierarchyUsage> colHierarchyUsage
		{
			get
			{
				return this.colHierarchyUsageField;
			}
			set
			{
				this.colHierarchyUsageField = value;
			}
		}

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06001888 RID: 6280 RVA: 0x0003B1A0 File Offset: 0x000393A0
		// (set) Token: 0x06001889 RID: 6281 RVA: 0x0003B1A8 File Offset: 0x000393A8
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

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x0600188A RID: 6282 RVA: 0x0003B1B1 File Offset: 0x000393B1
		// (set) Token: 0x0600188B RID: 6283 RVA: 0x0003B1B9 File Offset: 0x000393B9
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

		// Token: 0x04000D4F RID: 3407
		private List<CT_HierarchyUsage> colHierarchyUsageField;

		// Token: 0x04000D50 RID: 3408
		private uint countField;

		// Token: 0x04000D51 RID: 3409
		private bool countFieldSpecified;
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000244 RID: 580
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_PivotHierarchies
	{
		// Token: 0x060017D2 RID: 6098 RVA: 0x00039630 File Offset: 0x00037830
		public static CT_PivotHierarchies Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PivotHierarchies ct_PivotHierarchies = new CT_PivotHierarchies();
			if (node.Attributes["count"] != null)
			{
				ct_PivotHierarchies.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_PivotHierarchies.pivotHierarchy = new List<CT_PivotHierarchy>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pivotHierarchy")
				{
					ct_PivotHierarchies.pivotHierarchy.Add(CT_PivotHierarchy.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_PivotHierarchies;
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x000396EC File Offset: 0x000378EC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.pivotHierarchy != null)
			{
				foreach (CT_PivotHierarchy ct_PivotHierarchy in this.pivotHierarchy)
				{
					ct_PivotHierarchy.Write(sw, "pivotHierarchy");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x0003978C File Offset: 0x0003798C
		public CT_PivotHierarchies()
		{
			this.pivotHierarchyField = new List<CT_PivotHierarchy>();
		}

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x060017D5 RID: 6101 RVA: 0x0003979F File Offset: 0x0003799F
		// (set) Token: 0x060017D6 RID: 6102 RVA: 0x000397A7 File Offset: 0x000379A7
		[XmlElement("pivotHierarchy", Order = 0)]
		public List<CT_PivotHierarchy> pivotHierarchy
		{
			get
			{
				return this.pivotHierarchyField;
			}
			set
			{
				this.pivotHierarchyField = value;
			}
		}

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x060017D7 RID: 6103 RVA: 0x000397B0 File Offset: 0x000379B0
		// (set) Token: 0x060017D8 RID: 6104 RVA: 0x000397B8 File Offset: 0x000379B8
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

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x060017D9 RID: 6105 RVA: 0x000397C1 File Offset: 0x000379C1
		// (set) Token: 0x060017DA RID: 6106 RVA: 0x000397C9 File Offset: 0x000379C9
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

		// Token: 0x04000CC4 RID: 3268
		private List<CT_PivotHierarchy> pivotHierarchyField;

		// Token: 0x04000CC5 RID: 3269
		private uint countField;

		// Token: 0x04000CC6 RID: 3270
		private bool countFieldSpecified;
	}
}

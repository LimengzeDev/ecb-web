using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020001F8 RID: 504
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_CacheHierarchies
	{
		// Token: 0x06001306 RID: 4870 RVA: 0x0002D608 File Offset: 0x0002B808
		public static CT_CacheHierarchies Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CacheHierarchies ct_CacheHierarchies = new CT_CacheHierarchies();
			if (node.Attributes["count"] != null)
			{
				ct_CacheHierarchies.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_CacheHierarchies.cacheHierarchy = new List<CT_CacheHierarchy>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "cacheHierarchy")
				{
					ct_CacheHierarchies.cacheHierarchy.Add(CT_CacheHierarchy.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_CacheHierarchies;
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x0002D6C4 File Offset: 0x0002B8C4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.cacheHierarchy != null)
			{
				foreach (CT_CacheHierarchy ct_CacheHierarchy in this.cacheHierarchy)
				{
					ct_CacheHierarchy.Write(sw, "cacheHierarchy");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x0002D764 File Offset: 0x0002B964
		public CT_CacheHierarchies()
		{
			this.cacheHierarchyField = new List<CT_CacheHierarchy>();
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x06001309 RID: 4873 RVA: 0x0002D777 File Offset: 0x0002B977
		// (set) Token: 0x0600130A RID: 4874 RVA: 0x0002D77F File Offset: 0x0002B97F
		[XmlElement("cacheHierarchy", Order = 0)]
		public List<CT_CacheHierarchy> cacheHierarchy
		{
			get
			{
				return this.cacheHierarchyField;
			}
			set
			{
				this.cacheHierarchyField = value;
			}
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x0600130B RID: 4875 RVA: 0x0002D788 File Offset: 0x0002B988
		// (set) Token: 0x0600130C RID: 4876 RVA: 0x0002D790 File Offset: 0x0002B990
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

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x0600130D RID: 4877 RVA: 0x0002D799 File Offset: 0x0002B999
		// (set) Token: 0x0600130E RID: 4878 RVA: 0x0002D7A1 File Offset: 0x0002B9A1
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

		// Token: 0x04000A94 RID: 2708
		private List<CT_CacheHierarchy> cacheHierarchyField;

		// Token: 0x04000A95 RID: 2709
		private uint countField;

		// Token: 0x04000A96 RID: 2710
		private bool countFieldSpecified;
	}
}

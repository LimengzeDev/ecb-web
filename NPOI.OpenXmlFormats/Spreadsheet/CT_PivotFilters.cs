using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200024B RID: 587
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_PivotFilters
	{
		// Token: 0x0600184B RID: 6219 RVA: 0x0003A780 File Offset: 0x00038980
		public static CT_PivotFilters Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PivotFilters ct_PivotFilters = new CT_PivotFilters();
			if (node.Attributes["count"] != null)
			{
				ct_PivotFilters.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_PivotFilters.filter = new List<CT_PivotFilter>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "filter")
				{
					ct_PivotFilters.filter.Add(CT_PivotFilter.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_PivotFilters;
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x0003A83C File Offset: 0x00038A3C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.filter != null)
			{
				foreach (CT_PivotFilter ct_PivotFilter in this.filter)
				{
					ct_PivotFilter.Write(sw, "filter");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x0003A8DC File Offset: 0x00038ADC
		public CT_PivotFilters()
		{
			this.filterField = new List<CT_PivotFilter>();
			this.countField = 0U;
		}

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x0600184E RID: 6222 RVA: 0x0003A8F6 File Offset: 0x00038AF6
		// (set) Token: 0x0600184F RID: 6223 RVA: 0x0003A8FE File Offset: 0x00038AFE
		[XmlElement("filter", Order = 0)]
		public List<CT_PivotFilter> filter
		{
			get
			{
				return this.filterField;
			}
			set
			{
				this.filterField = value;
			}
		}

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x06001850 RID: 6224 RVA: 0x0003A907 File Offset: 0x00038B07
		// (set) Token: 0x06001851 RID: 6225 RVA: 0x0003A90F File Offset: 0x00038B0F
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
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

		// Token: 0x04000CF6 RID: 3318
		private List<CT_PivotFilter> filterField;

		// Token: 0x04000CF7 RID: 3319
		private uint countField;
	}
}

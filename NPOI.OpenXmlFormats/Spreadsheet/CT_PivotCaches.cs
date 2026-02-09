using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000292 RID: 658
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_PivotCaches
	{
		// Token: 0x06001E1F RID: 7711 RVA: 0x00047B6C File Offset: 0x00045D6C
		public static CT_PivotCaches Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PivotCaches ct_PivotCaches = new CT_PivotCaches();
			ct_PivotCaches.pivotCache = new List<CT_PivotCache>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pivotCache")
				{
					ct_PivotCaches.pivotCache.Add(CT_PivotCache.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_PivotCaches;
		}

		// Token: 0x06001E20 RID: 7712 RVA: 0x00047BFC File Offset: 0x00045DFC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.pivotCache != null)
			{
				foreach (CT_PivotCache ct_PivotCache in this.pivotCache)
				{
					ct_PivotCache.Write(sw, "pivotCache");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x06001E21 RID: 7713 RVA: 0x00047C8C File Offset: 0x00045E8C
		// (set) Token: 0x06001E22 RID: 7714 RVA: 0x00047C94 File Offset: 0x00045E94
		[XmlElement]
		public List<CT_PivotCache> pivotCache
		{
			get
			{
				return this.pivotCacheField;
			}
			set
			{
				this.pivotCacheField = value;
			}
		}

		// Token: 0x06001E23 RID: 7715 RVA: 0x00047CA0 File Offset: 0x00045EA0
		public CT_PivotCache AddNewPivotCache()
		{
			if (this.pivotCacheField == null)
			{
				this.pivotCacheField = new List<CT_PivotCache>();
			}
			CT_PivotCache ct_PivotCache = new CT_PivotCache();
			this.pivotCacheField.Add(ct_PivotCache);
			return ct_PivotCache;
		}

		// Token: 0x06001E24 RID: 7716 RVA: 0x00047CD3 File Offset: 0x00045ED3
		public CT_PivotCache GetPivotCacheArray(int p)
		{
			if (this.pivotCacheField == null || p < 0 || p >= this.pivotCacheField.Count)
			{
				return null;
			}
			return this.pivotCacheField[p];
		}

		// Token: 0x04000F5E RID: 3934
		private List<CT_PivotCache> pivotCacheField;
	}
}

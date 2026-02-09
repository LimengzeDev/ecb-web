using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000217 RID: 535
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_QueryCache
	{
		// Token: 0x0600150D RID: 5389 RVA: 0x000324F8 File Offset: 0x000306F8
		public static CT_QueryCache Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_QueryCache ct_QueryCache = new CT_QueryCache();
			if (node.Attributes["count"] != null)
			{
				ct_QueryCache.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_QueryCache.query = new List<CT_Query>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "query")
				{
					ct_QueryCache.query.Add(CT_Query.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_QueryCache;
		}

		// Token: 0x0600150E RID: 5390 RVA: 0x000325B4 File Offset: 0x000307B4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.query != null)
			{
				foreach (CT_Query ct_Query in this.query)
				{
					ct_Query.Write(sw, "query");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0600150F RID: 5391 RVA: 0x00032654 File Offset: 0x00030854
		public CT_QueryCache()
		{
			this.queryField = new List<CT_Query>();
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06001510 RID: 5392 RVA: 0x00032667 File Offset: 0x00030867
		// (set) Token: 0x06001511 RID: 5393 RVA: 0x0003266F File Offset: 0x0003086F
		[XmlElement("query", Order = 0)]
		public List<CT_Query> query
		{
			get
			{
				return this.queryField;
			}
			set
			{
				this.queryField = value;
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06001512 RID: 5394 RVA: 0x00032678 File Offset: 0x00030878
		// (set) Token: 0x06001513 RID: 5395 RVA: 0x00032680 File Offset: 0x00030880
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

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06001514 RID: 5396 RVA: 0x00032689 File Offset: 0x00030889
		// (set) Token: 0x06001515 RID: 5397 RVA: 0x00032691 File Offset: 0x00030891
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

		// Token: 0x04000B7D RID: 2941
		private List<CT_Query> queryField;

		// Token: 0x04000B7E RID: 2942
		private uint countField;

		// Token: 0x04000B7F RID: 2943
		private bool countFieldSpecified;
	}
}

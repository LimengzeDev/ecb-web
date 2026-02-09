using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000212 RID: 530
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_TupleCache
	{
		// Token: 0x060014DB RID: 5339 RVA: 0x00031B84 File Offset: 0x0002FD84
		public static CT_TupleCache Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TupleCache ct_TupleCache = new CT_TupleCache();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "entries")
				{
					ct_TupleCache.entries = CT_PCDSDTCEntries.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sets")
				{
					ct_TupleCache.sets = CT_Sets.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "queryCache")
				{
					ct_TupleCache.queryCache = CT_QueryCache.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "serverFormats")
				{
					ct_TupleCache.serverFormats = CT_ServerFormats.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_TupleCache.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TupleCache;
		}

		// Token: 0x060014DC RID: 5340 RVA: 0x00031C90 File Offset: 0x0002FE90
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.entries != null)
			{
				this.entries.Write(sw, "entries");
			}
			if (this.sets != null)
			{
				this.sets.Write(sw, "sets");
			}
			if (this.queryCache != null)
			{
				this.queryCache.Write(sw, "queryCache");
			}
			if (this.serverFormats != null)
			{
				this.serverFormats.Write(sw, "serverFormats");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060014DD RID: 5341 RVA: 0x00031D47 File Offset: 0x0002FF47
		public CT_TupleCache()
		{
			this.extLstField = new CT_ExtensionList();
			this.serverFormatsField = new CT_ServerFormats();
			this.queryCacheField = new CT_QueryCache();
			this.setsField = new CT_Sets();
			this.entriesField = new CT_PCDSDTCEntries();
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x060014DE RID: 5342 RVA: 0x00031D86 File Offset: 0x0002FF86
		// (set) Token: 0x060014DF RID: 5343 RVA: 0x00031D8E File Offset: 0x0002FF8E
		[XmlElement(Order = 0)]
		public CT_PCDSDTCEntries entries
		{
			get
			{
				return this.entriesField;
			}
			set
			{
				this.entriesField = value;
			}
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x060014E0 RID: 5344 RVA: 0x00031D97 File Offset: 0x0002FF97
		// (set) Token: 0x060014E1 RID: 5345 RVA: 0x00031D9F File Offset: 0x0002FF9F
		[XmlElement(Order = 1)]
		public CT_Sets sets
		{
			get
			{
				return this.setsField;
			}
			set
			{
				this.setsField = value;
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x060014E2 RID: 5346 RVA: 0x00031DA8 File Offset: 0x0002FFA8
		// (set) Token: 0x060014E3 RID: 5347 RVA: 0x00031DB0 File Offset: 0x0002FFB0
		[XmlElement(Order = 2)]
		public CT_QueryCache queryCache
		{
			get
			{
				return this.queryCacheField;
			}
			set
			{
				this.queryCacheField = value;
			}
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x060014E4 RID: 5348 RVA: 0x00031DB9 File Offset: 0x0002FFB9
		// (set) Token: 0x060014E5 RID: 5349 RVA: 0x00031DC1 File Offset: 0x0002FFC1
		[XmlElement(Order = 3)]
		public CT_ServerFormats serverFormats
		{
			get
			{
				return this.serverFormatsField;
			}
			set
			{
				this.serverFormatsField = value;
			}
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x060014E6 RID: 5350 RVA: 0x00031DCA File Offset: 0x0002FFCA
		// (set) Token: 0x060014E7 RID: 5351 RVA: 0x00031DD2 File Offset: 0x0002FFD2
		[XmlElement(Order = 4)]
		public CT_ExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x04000B62 RID: 2914
		private CT_PCDSDTCEntries entriesField;

		// Token: 0x04000B63 RID: 2915
		private CT_Sets setsField;

		// Token: 0x04000B64 RID: 2916
		private CT_QueryCache queryCacheField;

		// Token: 0x04000B65 RID: 2917
		private CT_ServerFormats serverFormatsField;

		// Token: 0x04000B66 RID: 2918
		private CT_ExtensionList extLstField;
	}
}

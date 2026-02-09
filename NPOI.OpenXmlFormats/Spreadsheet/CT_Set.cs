using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000215 RID: 533
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_Set
	{
		// Token: 0x060014FA RID: 5370 RVA: 0x000321A8 File Offset: 0x000303A8
		public static CT_Set Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Set ct_Set = new CT_Set();
			if (node.Attributes["count"] != null)
			{
				ct_Set.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			if (node.Attributes["maxRank"] != null)
			{
				ct_Set.maxRank = XmlHelper.ReadInt(node.Attributes["maxRank"]);
			}
			ct_Set.setDefinition = XmlHelper.ReadString(node.Attributes["setDefinition"]);
			if (node.Attributes["sortType"] != null)
			{
				ct_Set.sortType = (ST_SortType)Enum.Parse(typeof(ST_SortType), node.Attributes["sortType"].Value);
			}
			if (node.Attributes["queryFailed"] != null)
			{
				ct_Set.queryFailed = XmlHelper.ReadBool(node.Attributes["queryFailed"]);
			}
			ct_Set.tpls = new List<CT_Tuples>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "sortByTuple")
				{
					ct_Set.sortByTuple = CT_Tuples.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tpls")
				{
					ct_Set.tpls.Add(CT_Tuples.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Set;
		}

		// Token: 0x060014FB RID: 5371 RVA: 0x0003233C File Offset: 0x0003053C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			XmlHelper.WriteAttribute(sw, "maxRank", this.maxRank);
			XmlHelper.WriteAttribute(sw, "setDefinition", this.setDefinition);
			XmlHelper.WriteAttribute(sw, "sortType", this.sortType.ToString());
			XmlHelper.WriteAttribute(sw, "queryFailed", this.queryFailed);
			sw.Write(">");
			if (this.sortByTuple != null)
			{
				this.sortByTuple.Write(sw, "sortByTuple");
			}
			if (this.tpls != null)
			{
				foreach (CT_Tuples ct_Tuples in this.tpls)
				{
					ct_Tuples.Write(sw, "tpls");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060014FC RID: 5372 RVA: 0x00032444 File Offset: 0x00030644
		public CT_Set()
		{
			this.sortByTupleField = new CT_Tuples();
			this.tplsField = new List<CT_Tuples>();
			this.sortTypeField = ST_SortType.none;
			this.queryFailedField = false;
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x060014FD RID: 5373 RVA: 0x00032470 File Offset: 0x00030670
		// (set) Token: 0x060014FE RID: 5374 RVA: 0x00032478 File Offset: 0x00030678
		[XmlElement("tpls", Order = 0)]
		public List<CT_Tuples> tpls
		{
			get
			{
				return this.tplsField;
			}
			set
			{
				this.tplsField = value;
			}
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x060014FF RID: 5375 RVA: 0x00032481 File Offset: 0x00030681
		// (set) Token: 0x06001500 RID: 5376 RVA: 0x00032489 File Offset: 0x00030689
		[XmlElement(Order = 1)]
		public CT_Tuples sortByTuple
		{
			get
			{
				return this.sortByTupleField;
			}
			set
			{
				this.sortByTupleField = value;
			}
		}

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06001501 RID: 5377 RVA: 0x00032492 File Offset: 0x00030692
		// (set) Token: 0x06001502 RID: 5378 RVA: 0x0003249A File Offset: 0x0003069A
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

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06001503 RID: 5379 RVA: 0x000324A3 File Offset: 0x000306A3
		// (set) Token: 0x06001504 RID: 5380 RVA: 0x000324AB File Offset: 0x000306AB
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

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06001505 RID: 5381 RVA: 0x000324B4 File Offset: 0x000306B4
		// (set) Token: 0x06001506 RID: 5382 RVA: 0x000324BC File Offset: 0x000306BC
		[XmlAttribute]
		public int maxRank
		{
			get
			{
				return this.maxRankField;
			}
			set
			{
				this.maxRankField = value;
			}
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06001507 RID: 5383 RVA: 0x000324C5 File Offset: 0x000306C5
		// (set) Token: 0x06001508 RID: 5384 RVA: 0x000324CD File Offset: 0x000306CD
		[XmlAttribute]
		public string setDefinition
		{
			get
			{
				return this.setDefinitionField;
			}
			set
			{
				this.setDefinitionField = value;
			}
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x06001509 RID: 5385 RVA: 0x000324D6 File Offset: 0x000306D6
		// (set) Token: 0x0600150A RID: 5386 RVA: 0x000324DE File Offset: 0x000306DE
		[DefaultValue(ST_SortType.none)]
		[XmlAttribute]
		public ST_SortType sortType
		{
			get
			{
				return this.sortTypeField;
			}
			set
			{
				this.sortTypeField = value;
			}
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x0600150B RID: 5387 RVA: 0x000324E7 File Offset: 0x000306E7
		// (set) Token: 0x0600150C RID: 5388 RVA: 0x000324EF File Offset: 0x000306EF
		[XmlAttribute]
		[DefaultValue(false)]
		public bool queryFailed
		{
			get
			{
				return this.queryFailedField;
			}
			set
			{
				this.queryFailedField = value;
			}
		}

		// Token: 0x04000B6D RID: 2925
		private List<CT_Tuples> tplsField;

		// Token: 0x04000B6E RID: 2926
		private CT_Tuples sortByTupleField;

		// Token: 0x04000B6F RID: 2927
		private uint countField;

		// Token: 0x04000B70 RID: 2928
		private bool countFieldSpecified;

		// Token: 0x04000B71 RID: 2929
		private int maxRankField;

		// Token: 0x04000B72 RID: 2930
		private string setDefinitionField;

		// Token: 0x04000B73 RID: 2931
		private ST_SortType sortTypeField;

		// Token: 0x04000B74 RID: 2932
		private bool queryFailedField;
	}
}

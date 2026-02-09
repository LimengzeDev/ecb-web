using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020001EB RID: 491
	[XmlRoot("pivotCacheDefinition", Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_PivotCacheDefinition
	{
		// Token: 0x060011FD RID: 4605 RVA: 0x0002AD20 File Offset: 0x00028F20
		public static CT_PivotCacheDefinition Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PivotCacheDefinition ct_PivotCacheDefinition = new CT_PivotCacheDefinition();
			ct_PivotCacheDefinition.id = XmlHelper.ReadString(node.Attributes["r:id"]);
			if (node.Attributes["invalid"] != null)
			{
				ct_PivotCacheDefinition.invalid = XmlHelper.ReadBool(node.Attributes["invalid"]);
			}
			if (node.Attributes["saveData"] != null)
			{
				ct_PivotCacheDefinition.saveData = XmlHelper.ReadBool(node.Attributes["saveData"]);
			}
			if (node.Attributes["refreshOnLoad"] != null)
			{
				ct_PivotCacheDefinition.refreshOnLoad = XmlHelper.ReadBool(node.Attributes["refreshOnLoad"]);
			}
			if (node.Attributes["optimizeMemory"] != null)
			{
				ct_PivotCacheDefinition.optimizeMemory = XmlHelper.ReadBool(node.Attributes["optimizeMemory"]);
			}
			if (node.Attributes["enableRefresh"] != null)
			{
				ct_PivotCacheDefinition.enableRefresh = XmlHelper.ReadBool(node.Attributes["enableRefresh"]);
			}
			ct_PivotCacheDefinition.refreshedBy = XmlHelper.ReadString(node.Attributes["refreshedBy"]);
			if (node.Attributes["refreshedDate"] != null)
			{
				ct_PivotCacheDefinition.refreshedDate = XmlHelper.ReadDouble(node.Attributes["refreshedDate"]);
			}
			if (node.Attributes["refreshedDateIso"] != null && node.Attributes["backgroundQuery"] != null)
			{
				ct_PivotCacheDefinition.backgroundQuery = XmlHelper.ReadBool(node.Attributes["backgroundQuery"]);
			}
			if (node.Attributes["missingItemsLimit"] != null)
			{
				ct_PivotCacheDefinition.missingItemsLimit = XmlHelper.ReadUInt(node.Attributes["missingItemsLimit"]);
			}
			if (node.Attributes["createdVersion"] != null)
			{
				ct_PivotCacheDefinition.createdVersion = XmlHelper.ReadByte(node.Attributes["createdVersion"]);
			}
			if (node.Attributes["refreshedVersion"] != null)
			{
				ct_PivotCacheDefinition.refreshedVersion = XmlHelper.ReadByte(node.Attributes["refreshedVersion"]);
			}
			if (node.Attributes["minRefreshableVersion"] != null)
			{
				ct_PivotCacheDefinition.minRefreshableVersion = XmlHelper.ReadByte(node.Attributes["minRefreshableVersion"]);
			}
			if (node.Attributes["recordCount"] != null)
			{
				ct_PivotCacheDefinition.recordCount = XmlHelper.ReadUInt(node.Attributes["recordCount"]);
			}
			if (node.Attributes["upgradeOnRefresh"] != null)
			{
				ct_PivotCacheDefinition.upgradeOnRefresh = XmlHelper.ReadBool(node.Attributes["upgradeOnRefresh"]);
			}
			if (node.Attributes["tupleCache1"] != null)
			{
				ct_PivotCacheDefinition.tupleCache1 = XmlHelper.ReadBool(node.Attributes["tupleCache1"]);
			}
			if (node.Attributes["supportSubquery"] != null)
			{
				ct_PivotCacheDefinition.supportSubquery = XmlHelper.ReadBool(node.Attributes["supportSubquery"]);
			}
			if (node.Attributes["supportAdvancedDrill"] != null)
			{
				ct_PivotCacheDefinition.supportAdvancedDrill = XmlHelper.ReadBool(node.Attributes["supportAdvancedDrill"]);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "cacheSource")
				{
					ct_PivotCacheDefinition.cacheSource = CT_CacheSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cacheFields")
				{
					ct_PivotCacheDefinition.cacheFields = CT_CacheFields.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cacheHierarchies")
				{
					ct_PivotCacheDefinition.cacheHierarchies = CT_CacheHierarchies.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "kpis")
				{
					ct_PivotCacheDefinition.kpis = CT_PCDKPIs.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tupleCache")
				{
					ct_PivotCacheDefinition.tupleCache = CT_TupleCache.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "calculatedItems")
				{
					ct_PivotCacheDefinition.calculatedItems = CT_CalculatedItems.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "calculatedMembers")
				{
					ct_PivotCacheDefinition.calculatedMembers = CT_CalculatedMembers.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dimensions")
				{
					ct_PivotCacheDefinition.dimensions = CT_Dimensions.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "measureGroups")
				{
					ct_PivotCacheDefinition.measureGroups = CT_MeasureGroups.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "maps")
				{
					ct_PivotCacheDefinition.maps = CT_MeasureDimensionMaps.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_PivotCacheDefinition.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_PivotCacheDefinition;
		}

		// Token: 0x060011FE RID: 4606 RVA: 0x0002B228 File Offset: 0x00029428
		internal void Write(StreamWriter sw)
		{
			sw.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
			sw.Write("<pivotCacheDefinition xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" ");
			sw.Write("xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" ");
			sw.Write("xmlns:s=\"http://schemas.openxmlformats.org/officeDocument/2006/sharedTypes\" ");
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			XmlHelper.WriteAttribute(sw, "invalid", this.invalid);
			XmlHelper.WriteAttribute(sw, "saveData", this.saveData);
			XmlHelper.WriteAttribute(sw, "refreshOnLoad", this.refreshOnLoad);
			XmlHelper.WriteAttribute(sw, "optimizeMemory", this.optimizeMemory);
			XmlHelper.WriteAttribute(sw, "enableRefresh", this.enableRefresh);
			XmlHelper.WriteAttribute(sw, "refreshedBy", this.refreshedBy);
			XmlHelper.WriteAttribute(sw, "refreshedDate", this.refreshedDate);
			XmlHelper.WriteAttribute(sw, "refreshedDateIso", this.refreshedDateIso);
			XmlHelper.WriteAttribute(sw, "backgroundQuery", this.backgroundQuery);
			XmlHelper.WriteAttribute(sw, "missingItemsLimit", this.missingItemsLimit);
			XmlHelper.WriteAttribute(sw, "createdVersion", (int)this.createdVersion);
			XmlHelper.WriteAttribute(sw, "refreshedVersion", (int)this.refreshedVersion);
			XmlHelper.WriteAttribute(sw, "minRefreshableVersion", (int)this.minRefreshableVersion);
			XmlHelper.WriteAttribute(sw, "recordCount", this.recordCount);
			XmlHelper.WriteAttribute(sw, "upgradeOnRefresh", this.upgradeOnRefresh);
			XmlHelper.WriteAttribute(sw, "tupleCache1", this.tupleCache1);
			XmlHelper.WriteAttribute(sw, "supportSubquery", this.supportSubquery);
			XmlHelper.WriteAttribute(sw, "supportAdvancedDrill", this.supportAdvancedDrill);
			sw.Write(">");
			if (this.cacheSource != null)
			{
				this.cacheSource.Write(sw, "cacheSource");
			}
			if (this.cacheFields != null)
			{
				this.cacheFields.Write(sw, "cacheFields");
			}
			if (this.cacheHierarchies != null)
			{
				this.cacheHierarchies.Write(sw, "cacheHierarchies");
			}
			if (this.kpis != null)
			{
				this.kpis.Write(sw, "kpis");
			}
			if (this.tupleCache != null)
			{
				this.tupleCache.Write(sw, "tupleCache");
			}
			if (this.calculatedItems != null)
			{
				this.calculatedItems.Write(sw, "calculatedItems");
			}
			if (this.calculatedMembers != null)
			{
				this.calculatedMembers.Write(sw, "calculatedMembers");
			}
			if (this.dimensions != null)
			{
				this.dimensions.Write(sw, "dimensions");
			}
			if (this.measureGroups != null)
			{
				this.measureGroups.Write(sw, "measureGroups");
			}
			if (this.maps != null)
			{
				this.maps.Write(sw, "maps");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</pivotCacheDefinition>", new object[0]));
		}

		// Token: 0x060011FF RID: 4607 RVA: 0x0002B4D8 File Offset: 0x000296D8
		public void Save(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				this.Write(streamWriter);
			}
		}

		// Token: 0x06001200 RID: 4608 RVA: 0x0002B510 File Offset: 0x00029710
		public CT_PivotCacheDefinition()
		{
			this.extLstField = new CT_ExtensionList();
			this.mapsField = new CT_MeasureDimensionMaps();
			this.measureGroupsField = new CT_MeasureGroups();
			this.dimensionsField = new CT_Dimensions();
			this.calculatedMembersField = new CT_CalculatedMembers();
			this.calculatedItemsField = new CT_CalculatedItems();
			this.tupleCacheField = new CT_TupleCache();
			this.kpisField = new CT_PCDKPIs();
			this.cacheHierarchiesField = new CT_CacheHierarchies();
			this.cacheFieldsField = new CT_CacheFields();
			this.cacheSourceField = new CT_CacheSource();
			this.invalidField = false;
			this.saveDataField = true;
			this.refreshOnLoadField = false;
			this.optimizeMemoryField = false;
			this.enableRefreshField = true;
			this.backgroundQueryField = false;
			this.createdVersionField = 0;
			this.refreshedVersionField = 0;
			this.minRefreshableVersionField = 0;
			this.upgradeOnRefreshField = false;
			this.tupleCache1Field = false;
			this.supportSubqueryField = false;
			this.supportAdvancedDrillField = false;
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06001201 RID: 4609 RVA: 0x0002B5F7 File Offset: 0x000297F7
		// (set) Token: 0x06001202 RID: 4610 RVA: 0x0002B5FF File Offset: 0x000297FF
		[XmlElement(Order = 0)]
		public CT_CacheSource cacheSource
		{
			get
			{
				return this.cacheSourceField;
			}
			set
			{
				this.cacheSourceField = value;
			}
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06001203 RID: 4611 RVA: 0x0002B608 File Offset: 0x00029808
		// (set) Token: 0x06001204 RID: 4612 RVA: 0x0002B610 File Offset: 0x00029810
		[XmlElement(Order = 1)]
		public CT_CacheFields cacheFields
		{
			get
			{
				return this.cacheFieldsField;
			}
			set
			{
				this.cacheFieldsField = value;
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06001205 RID: 4613 RVA: 0x0002B619 File Offset: 0x00029819
		// (set) Token: 0x06001206 RID: 4614 RVA: 0x0002B621 File Offset: 0x00029821
		[XmlElement(Order = 2)]
		public CT_CacheHierarchies cacheHierarchies
		{
			get
			{
				return this.cacheHierarchiesField;
			}
			set
			{
				this.cacheHierarchiesField = value;
			}
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06001207 RID: 4615 RVA: 0x0002B62A File Offset: 0x0002982A
		// (set) Token: 0x06001208 RID: 4616 RVA: 0x0002B632 File Offset: 0x00029832
		[XmlElement(Order = 3)]
		public CT_PCDKPIs kpis
		{
			get
			{
				return this.kpisField;
			}
			set
			{
				this.kpisField = value;
			}
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06001209 RID: 4617 RVA: 0x0002B63B File Offset: 0x0002983B
		// (set) Token: 0x0600120A RID: 4618 RVA: 0x0002B643 File Offset: 0x00029843
		[XmlElement(Order = 4)]
		public CT_TupleCache tupleCache
		{
			get
			{
				return this.tupleCacheField;
			}
			set
			{
				this.tupleCacheField = value;
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x0600120B RID: 4619 RVA: 0x0002B64C File Offset: 0x0002984C
		// (set) Token: 0x0600120C RID: 4620 RVA: 0x0002B654 File Offset: 0x00029854
		[XmlElement(Order = 5)]
		public CT_CalculatedItems calculatedItems
		{
			get
			{
				return this.calculatedItemsField;
			}
			set
			{
				this.calculatedItemsField = value;
			}
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x0600120D RID: 4621 RVA: 0x0002B65D File Offset: 0x0002985D
		// (set) Token: 0x0600120E RID: 4622 RVA: 0x0002B665 File Offset: 0x00029865
		[XmlElement(Order = 6)]
		public CT_CalculatedMembers calculatedMembers
		{
			get
			{
				return this.calculatedMembersField;
			}
			set
			{
				this.calculatedMembersField = value;
			}
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x0600120F RID: 4623 RVA: 0x0002B66E File Offset: 0x0002986E
		// (set) Token: 0x06001210 RID: 4624 RVA: 0x0002B676 File Offset: 0x00029876
		[XmlElement(Order = 7)]
		public CT_Dimensions dimensions
		{
			get
			{
				return this.dimensionsField;
			}
			set
			{
				this.dimensionsField = value;
			}
		}

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06001211 RID: 4625 RVA: 0x0002B67F File Offset: 0x0002987F
		// (set) Token: 0x06001212 RID: 4626 RVA: 0x0002B687 File Offset: 0x00029887
		[XmlElement(Order = 8)]
		public CT_MeasureGroups measureGroups
		{
			get
			{
				return this.measureGroupsField;
			}
			set
			{
				this.measureGroupsField = value;
			}
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06001213 RID: 4627 RVA: 0x0002B690 File Offset: 0x00029890
		// (set) Token: 0x06001214 RID: 4628 RVA: 0x0002B698 File Offset: 0x00029898
		[XmlElement(Order = 9)]
		public CT_MeasureDimensionMaps maps
		{
			get
			{
				return this.mapsField;
			}
			set
			{
				this.mapsField = value;
			}
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06001215 RID: 4629 RVA: 0x0002B6A1 File Offset: 0x000298A1
		// (set) Token: 0x06001216 RID: 4630 RVA: 0x0002B6A9 File Offset: 0x000298A9
		[XmlElement(Order = 10)]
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

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06001217 RID: 4631 RVA: 0x0002B6B2 File Offset: 0x000298B2
		// (set) Token: 0x06001218 RID: 4632 RVA: 0x0002B6BA File Offset: 0x000298BA
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06001219 RID: 4633 RVA: 0x0002B6C3 File Offset: 0x000298C3
		// (set) Token: 0x0600121A RID: 4634 RVA: 0x0002B6CB File Offset: 0x000298CB
		[DefaultValue(false)]
		[XmlAttribute]
		public bool invalid
		{
			get
			{
				return this.invalidField;
			}
			set
			{
				this.invalidField = value;
			}
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x0600121B RID: 4635 RVA: 0x0002B6D4 File Offset: 0x000298D4
		// (set) Token: 0x0600121C RID: 4636 RVA: 0x0002B6DC File Offset: 0x000298DC
		[DefaultValue(true)]
		[XmlAttribute]
		public bool saveData
		{
			get
			{
				return this.saveDataField;
			}
			set
			{
				this.saveDataField = value;
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x0600121D RID: 4637 RVA: 0x0002B6E5 File Offset: 0x000298E5
		// (set) Token: 0x0600121E RID: 4638 RVA: 0x0002B6ED File Offset: 0x000298ED
		[XmlAttribute]
		[DefaultValue(false)]
		public bool refreshOnLoad
		{
			get
			{
				return this.refreshOnLoadField;
			}
			set
			{
				this.refreshOnLoadField = value;
			}
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x0600121F RID: 4639 RVA: 0x0002B6F6 File Offset: 0x000298F6
		// (set) Token: 0x06001220 RID: 4640 RVA: 0x0002B6FE File Offset: 0x000298FE
		[XmlAttribute]
		[DefaultValue(false)]
		public bool optimizeMemory
		{
			get
			{
				return this.optimizeMemoryField;
			}
			set
			{
				this.optimizeMemoryField = value;
			}
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06001221 RID: 4641 RVA: 0x0002B707 File Offset: 0x00029907
		// (set) Token: 0x06001222 RID: 4642 RVA: 0x0002B70F File Offset: 0x0002990F
		[DefaultValue(true)]
		[XmlAttribute]
		public bool enableRefresh
		{
			get
			{
				return this.enableRefreshField;
			}
			set
			{
				this.enableRefreshField = value;
			}
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06001223 RID: 4643 RVA: 0x0002B718 File Offset: 0x00029918
		// (set) Token: 0x06001224 RID: 4644 RVA: 0x0002B720 File Offset: 0x00029920
		[XmlAttribute]
		public string refreshedBy
		{
			get
			{
				return this.refreshedByField;
			}
			set
			{
				this.refreshedByField = value;
			}
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06001225 RID: 4645 RVA: 0x0002B729 File Offset: 0x00029929
		// (set) Token: 0x06001226 RID: 4646 RVA: 0x0002B731 File Offset: 0x00029931
		[XmlAttribute]
		public double refreshedDate
		{
			get
			{
				return this.refreshedDateField;
			}
			set
			{
				this.refreshedDateField = value;
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06001227 RID: 4647 RVA: 0x0002B73A File Offset: 0x0002993A
		// (set) Token: 0x06001228 RID: 4648 RVA: 0x0002B742 File Offset: 0x00029942
		[XmlIgnore]
		public bool refreshedDateSpecified
		{
			get
			{
				return this.refreshedDateFieldSpecified;
			}
			set
			{
				this.refreshedDateFieldSpecified = value;
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06001229 RID: 4649 RVA: 0x0002B74B File Offset: 0x0002994B
		// (set) Token: 0x0600122A RID: 4650 RVA: 0x0002B753 File Offset: 0x00029953
		[XmlAttribute]
		public DateTime? refreshedDateIso
		{
			get
			{
				return this.refreshedDateIsoField;
			}
			set
			{
				this.refreshedDateIsoField = value;
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x0600122B RID: 4651 RVA: 0x0002B75C File Offset: 0x0002995C
		// (set) Token: 0x0600122C RID: 4652 RVA: 0x0002B764 File Offset: 0x00029964
		[XmlIgnore]
		public bool refreshedDateIsoSpecified
		{
			get
			{
				return this.refreshedDateIsoFieldSpecified;
			}
			set
			{
				this.refreshedDateIsoFieldSpecified = value;
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x0600122D RID: 4653 RVA: 0x0002B76D File Offset: 0x0002996D
		// (set) Token: 0x0600122E RID: 4654 RVA: 0x0002B775 File Offset: 0x00029975
		[DefaultValue(false)]
		[XmlAttribute]
		public bool backgroundQuery
		{
			get
			{
				return this.backgroundQueryField;
			}
			set
			{
				this.backgroundQueryField = value;
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x0600122F RID: 4655 RVA: 0x0002B77E File Offset: 0x0002997E
		// (set) Token: 0x06001230 RID: 4656 RVA: 0x0002B786 File Offset: 0x00029986
		[XmlAttribute]
		public uint missingItemsLimit
		{
			get
			{
				return this.missingItemsLimitField;
			}
			set
			{
				this.missingItemsLimitField = value;
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06001231 RID: 4657 RVA: 0x0002B78F File Offset: 0x0002998F
		// (set) Token: 0x06001232 RID: 4658 RVA: 0x0002B797 File Offset: 0x00029997
		[XmlIgnore]
		public bool missingItemsLimitSpecified
		{
			get
			{
				return this.missingItemsLimitFieldSpecified;
			}
			set
			{
				this.missingItemsLimitFieldSpecified = value;
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06001233 RID: 4659 RVA: 0x0002B7A0 File Offset: 0x000299A0
		// (set) Token: 0x06001234 RID: 4660 RVA: 0x0002B7A8 File Offset: 0x000299A8
		[DefaultValue(typeof(byte), "0")]
		[XmlAttribute]
		public byte createdVersion
		{
			get
			{
				return this.createdVersionField;
			}
			set
			{
				this.createdVersionField = value;
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06001235 RID: 4661 RVA: 0x0002B7B1 File Offset: 0x000299B1
		// (set) Token: 0x06001236 RID: 4662 RVA: 0x0002B7B9 File Offset: 0x000299B9
		[XmlAttribute]
		[DefaultValue(typeof(byte), "0")]
		public byte refreshedVersion
		{
			get
			{
				return this.refreshedVersionField;
			}
			set
			{
				this.refreshedVersionField = value;
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06001237 RID: 4663 RVA: 0x0002B7C2 File Offset: 0x000299C2
		// (set) Token: 0x06001238 RID: 4664 RVA: 0x0002B7CA File Offset: 0x000299CA
		[DefaultValue(typeof(byte), "0")]
		[XmlAttribute]
		public byte minRefreshableVersion
		{
			get
			{
				return this.minRefreshableVersionField;
			}
			set
			{
				this.minRefreshableVersionField = value;
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06001239 RID: 4665 RVA: 0x0002B7D3 File Offset: 0x000299D3
		// (set) Token: 0x0600123A RID: 4666 RVA: 0x0002B7DB File Offset: 0x000299DB
		[XmlAttribute]
		public uint recordCount
		{
			get
			{
				return this.recordCountField;
			}
			set
			{
				this.recordCountField = value;
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x0600123B RID: 4667 RVA: 0x0002B7E4 File Offset: 0x000299E4
		// (set) Token: 0x0600123C RID: 4668 RVA: 0x0002B7EC File Offset: 0x000299EC
		[XmlIgnore]
		public bool recordCountSpecified
		{
			get
			{
				return this.recordCountFieldSpecified;
			}
			set
			{
				this.recordCountFieldSpecified = value;
			}
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x0600123D RID: 4669 RVA: 0x0002B7F5 File Offset: 0x000299F5
		// (set) Token: 0x0600123E RID: 4670 RVA: 0x0002B7FD File Offset: 0x000299FD
		[DefaultValue(false)]
		[XmlAttribute]
		public bool upgradeOnRefresh
		{
			get
			{
				return this.upgradeOnRefreshField;
			}
			set
			{
				this.upgradeOnRefreshField = value;
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x0600123F RID: 4671 RVA: 0x0002B806 File Offset: 0x00029A06
		// (set) Token: 0x06001240 RID: 4672 RVA: 0x0002B80E File Offset: 0x00029A0E
		[XmlAttribute("tupleCache")]
		[DefaultValue(false)]
		public bool tupleCache1
		{
			get
			{
				return this.tupleCache1Field;
			}
			set
			{
				this.tupleCache1Field = value;
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06001241 RID: 4673 RVA: 0x0002B817 File Offset: 0x00029A17
		// (set) Token: 0x06001242 RID: 4674 RVA: 0x0002B81F File Offset: 0x00029A1F
		[DefaultValue(false)]
		[XmlAttribute]
		public bool supportSubquery
		{
			get
			{
				return this.supportSubqueryField;
			}
			set
			{
				this.supportSubqueryField = value;
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06001243 RID: 4675 RVA: 0x0002B828 File Offset: 0x00029A28
		// (set) Token: 0x06001244 RID: 4676 RVA: 0x0002B830 File Offset: 0x00029A30
		[DefaultValue(false)]
		[XmlAttribute]
		public bool supportAdvancedDrill
		{
			get
			{
				return this.supportAdvancedDrillField;
			}
			set
			{
				this.supportAdvancedDrillField = value;
			}
		}

		// Token: 0x06001245 RID: 4677 RVA: 0x0002B839 File Offset: 0x00029A39
		public CT_CacheFields AddNewCacheFields()
		{
			this.cacheFieldsField = new CT_CacheFields();
			return this.cacheFieldsField;
		}

		// Token: 0x06001246 RID: 4678 RVA: 0x0002B84C File Offset: 0x00029A4C
		public CT_CacheSource AddNewCacheSource()
		{
			this.cacheSourceField = new CT_CacheSource();
			return this.cacheSourceField;
		}

		// Token: 0x04000A20 RID: 2592
		private CT_CacheSource cacheSourceField;

		// Token: 0x04000A21 RID: 2593
		private CT_CacheFields cacheFieldsField;

		// Token: 0x04000A22 RID: 2594
		private CT_CacheHierarchies cacheHierarchiesField;

		// Token: 0x04000A23 RID: 2595
		private CT_PCDKPIs kpisField;

		// Token: 0x04000A24 RID: 2596
		private CT_TupleCache tupleCacheField;

		// Token: 0x04000A25 RID: 2597
		private CT_CalculatedItems calculatedItemsField;

		// Token: 0x04000A26 RID: 2598
		private CT_CalculatedMembers calculatedMembersField;

		// Token: 0x04000A27 RID: 2599
		private CT_Dimensions dimensionsField;

		// Token: 0x04000A28 RID: 2600
		private CT_MeasureGroups measureGroupsField;

		// Token: 0x04000A29 RID: 2601
		private CT_MeasureDimensionMaps mapsField;

		// Token: 0x04000A2A RID: 2602
		private CT_ExtensionList extLstField;

		// Token: 0x04000A2B RID: 2603
		private string idField;

		// Token: 0x04000A2C RID: 2604
		private bool invalidField;

		// Token: 0x04000A2D RID: 2605
		private bool saveDataField;

		// Token: 0x04000A2E RID: 2606
		private bool refreshOnLoadField;

		// Token: 0x04000A2F RID: 2607
		private bool optimizeMemoryField;

		// Token: 0x04000A30 RID: 2608
		private bool enableRefreshField;

		// Token: 0x04000A31 RID: 2609
		private string refreshedByField;

		// Token: 0x04000A32 RID: 2610
		private double refreshedDateField;

		// Token: 0x04000A33 RID: 2611
		private bool refreshedDateFieldSpecified;

		// Token: 0x04000A34 RID: 2612
		private DateTime? refreshedDateIsoField;

		// Token: 0x04000A35 RID: 2613
		private bool refreshedDateIsoFieldSpecified;

		// Token: 0x04000A36 RID: 2614
		private bool backgroundQueryField;

		// Token: 0x04000A37 RID: 2615
		private uint missingItemsLimitField;

		// Token: 0x04000A38 RID: 2616
		private bool missingItemsLimitFieldSpecified;

		// Token: 0x04000A39 RID: 2617
		private byte createdVersionField;

		// Token: 0x04000A3A RID: 2618
		private byte refreshedVersionField;

		// Token: 0x04000A3B RID: 2619
		private byte minRefreshableVersionField;

		// Token: 0x04000A3C RID: 2620
		private uint recordCountField;

		// Token: 0x04000A3D RID: 2621
		private bool recordCountFieldSpecified;

		// Token: 0x04000A3E RID: 2622
		private bool upgradeOnRefreshField;

		// Token: 0x04000A3F RID: 2623
		private bool tupleCache1Field;

		// Token: 0x04000A40 RID: 2624
		private bool supportSubqueryField;

		// Token: 0x04000A41 RID: 2625
		private bool supportAdvancedDrillField;
	}
}

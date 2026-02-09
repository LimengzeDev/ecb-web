using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200020F RID: 527
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_CacheHierarchy
	{
		// Token: 0x0600147C RID: 5244 RVA: 0x00030E78 File Offset: 0x0002F078
		public static CT_CacheHierarchy Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CacheHierarchy ct_CacheHierarchy = new CT_CacheHierarchy();
			ct_CacheHierarchy.uniqueName = XmlHelper.ReadString(node.Attributes["uniqueName"]);
			ct_CacheHierarchy.caption = XmlHelper.ReadString(node.Attributes["caption"]);
			if (node.Attributes["measure"] != null)
			{
				ct_CacheHierarchy.measure = XmlHelper.ReadBool(node.Attributes["measure"]);
			}
			if (node.Attributes["set"] != null)
			{
				ct_CacheHierarchy.set = XmlHelper.ReadBool(node.Attributes["set"]);
			}
			if (node.Attributes["parentSet"] != null)
			{
				ct_CacheHierarchy.parentSet = XmlHelper.ReadUInt(node.Attributes["parentSet"]);
			}
			if (node.Attributes["iconSet"] != null)
			{
				ct_CacheHierarchy.iconSet = XmlHelper.ReadInt(node.Attributes["iconSet"]);
			}
			if (node.Attributes["attribute"] != null)
			{
				ct_CacheHierarchy.attribute = XmlHelper.ReadBool(node.Attributes["attribute"]);
			}
			if (node.Attributes["time"] != null)
			{
				ct_CacheHierarchy.time = XmlHelper.ReadBool(node.Attributes["time"]);
			}
			if (node.Attributes["keyAttribute"] != null)
			{
				ct_CacheHierarchy.keyAttribute = XmlHelper.ReadBool(node.Attributes["keyAttribute"]);
			}
			ct_CacheHierarchy.defaultMemberUniqueName = XmlHelper.ReadString(node.Attributes["defaultMemberUniqueName"]);
			ct_CacheHierarchy.allUniqueName = XmlHelper.ReadString(node.Attributes["allUniqueName"]);
			ct_CacheHierarchy.allCaption = XmlHelper.ReadString(node.Attributes["allCaption"]);
			ct_CacheHierarchy.dimensionUniqueName = XmlHelper.ReadString(node.Attributes["dimensionUniqueName"]);
			ct_CacheHierarchy.displayFolder = XmlHelper.ReadString(node.Attributes["displayFolder"]);
			ct_CacheHierarchy.measureGroup = XmlHelper.ReadString(node.Attributes["measureGroup"]);
			if (node.Attributes["measures"] != null)
			{
				ct_CacheHierarchy.measures = XmlHelper.ReadBool(node.Attributes["measures"]);
			}
			if (node.Attributes["count"] != null)
			{
				ct_CacheHierarchy.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			if (node.Attributes["oneField"] != null)
			{
				ct_CacheHierarchy.oneField = XmlHelper.ReadBool(node.Attributes["oneField"]);
			}
			if (node.Attributes["memberValueDatatype"] != null)
			{
				ct_CacheHierarchy.memberValueDatatype = XmlHelper.ReadUShort(node.Attributes["memberValueDatatype"]);
			}
			if (node.Attributes["unbalanced"] != null)
			{
				ct_CacheHierarchy.unbalanced = XmlHelper.ReadBool(node.Attributes["unbalanced"]);
			}
			if (node.Attributes["unbalancedGroup"] != null)
			{
				ct_CacheHierarchy.unbalancedGroup = XmlHelper.ReadBool(node.Attributes["unbalancedGroup"]);
			}
			if (node.Attributes["hidden"] != null)
			{
				ct_CacheHierarchy.hidden = XmlHelper.ReadBool(node.Attributes["hidden"]);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "fieldsUsage")
				{
					ct_CacheHierarchy.fieldsUsage = CT_FieldsUsage.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "groupLevels")
				{
					ct_CacheHierarchy.groupLevels = CT_GroupLevels.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_CacheHierarchy.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_CacheHierarchy;
		}

		// Token: 0x0600147D RID: 5245 RVA: 0x00031288 File Offset: 0x0002F488
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "uniqueName", this.uniqueName);
			XmlHelper.WriteAttribute(sw, "caption", this.caption);
			XmlHelper.WriteAttribute(sw, "measure", this.measure);
			XmlHelper.WriteAttribute(sw, "set", this.set);
			XmlHelper.WriteAttribute(sw, "parentSet", this.parentSet);
			XmlHelper.WriteAttribute(sw, "iconSet", this.iconSet);
			XmlHelper.WriteAttribute(sw, "attribute", this.attribute);
			XmlHelper.WriteAttribute(sw, "time", this.time);
			XmlHelper.WriteAttribute(sw, "keyAttribute", this.keyAttribute);
			XmlHelper.WriteAttribute(sw, "defaultMemberUniqueName", this.defaultMemberUniqueName);
			XmlHelper.WriteAttribute(sw, "allUniqueName", this.allUniqueName);
			XmlHelper.WriteAttribute(sw, "allCaption", this.allCaption);
			XmlHelper.WriteAttribute(sw, "dimensionUniqueName", this.dimensionUniqueName);
			XmlHelper.WriteAttribute(sw, "displayFolder", this.displayFolder);
			XmlHelper.WriteAttribute(sw, "measureGroup", this.measureGroup);
			XmlHelper.WriteAttribute(sw, "measures", this.measures);
			XmlHelper.WriteAttribute(sw, "count", this.count);
			XmlHelper.WriteAttribute(sw, "oneField", this.oneField);
			XmlHelper.WriteAttribute(sw, "memberValueDatatype", (int)this.memberValueDatatype);
			XmlHelper.WriteAttribute(sw, "unbalanced", this.unbalanced);
			XmlHelper.WriteAttribute(sw, "unbalancedGroup", this.unbalancedGroup);
			XmlHelper.WriteAttribute(sw, "hidden", this.hidden);
			sw.Write(">");
			if (this.fieldsUsage != null)
			{
				this.fieldsUsage.Write(sw, "fieldsUsage");
			}
			if (this.groupLevels != null)
			{
				this.groupLevels.Write(sw, "groupLevels");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0600147E RID: 5246 RVA: 0x00031484 File Offset: 0x0002F684
		public CT_CacheHierarchy()
		{
			this.extLstField = new CT_ExtensionList();
			this.groupLevelsField = new CT_GroupLevels();
			this.fieldsUsageField = new CT_FieldsUsage();
			this.measureField = false;
			this.setField = false;
			this.iconSetField = 0;
			this.attributeField = false;
			this.timeField = false;
			this.keyAttributeField = false;
			this.measuresField = false;
			this.oneFieldField = false;
			this.hiddenField = false;
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x0600147F RID: 5247 RVA: 0x000314F7 File Offset: 0x0002F6F7
		// (set) Token: 0x06001480 RID: 5248 RVA: 0x000314FF File Offset: 0x0002F6FF
		[XmlElement(Order = 0)]
		public CT_FieldsUsage fieldsUsage
		{
			get
			{
				return this.fieldsUsageField;
			}
			set
			{
				this.fieldsUsageField = value;
			}
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06001481 RID: 5249 RVA: 0x00031508 File Offset: 0x0002F708
		// (set) Token: 0x06001482 RID: 5250 RVA: 0x00031510 File Offset: 0x0002F710
		[XmlElement(Order = 1)]
		public CT_GroupLevels groupLevels
		{
			get
			{
				return this.groupLevelsField;
			}
			set
			{
				this.groupLevelsField = value;
			}
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06001483 RID: 5251 RVA: 0x00031519 File Offset: 0x0002F719
		// (set) Token: 0x06001484 RID: 5252 RVA: 0x00031521 File Offset: 0x0002F721
		[XmlElement(Order = 2)]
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

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06001485 RID: 5253 RVA: 0x0003152A File Offset: 0x0002F72A
		// (set) Token: 0x06001486 RID: 5254 RVA: 0x00031532 File Offset: 0x0002F732
		[XmlAttribute]
		public string uniqueName
		{
			get
			{
				return this.uniqueNameField;
			}
			set
			{
				this.uniqueNameField = value;
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06001487 RID: 5255 RVA: 0x0003153B File Offset: 0x0002F73B
		// (set) Token: 0x06001488 RID: 5256 RVA: 0x00031543 File Offset: 0x0002F743
		[XmlAttribute]
		public string caption
		{
			get
			{
				return this.captionField;
			}
			set
			{
				this.captionField = value;
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06001489 RID: 5257 RVA: 0x0003154C File Offset: 0x0002F74C
		// (set) Token: 0x0600148A RID: 5258 RVA: 0x00031554 File Offset: 0x0002F754
		[XmlAttribute]
		[DefaultValue(false)]
		public bool measure
		{
			get
			{
				return this.measureField;
			}
			set
			{
				this.measureField = value;
			}
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x0600148B RID: 5259 RVA: 0x0003155D File Offset: 0x0002F75D
		// (set) Token: 0x0600148C RID: 5260 RVA: 0x00031565 File Offset: 0x0002F765
		[XmlAttribute]
		[DefaultValue(false)]
		public bool set
		{
			get
			{
				return this.setField;
			}
			set
			{
				this.setField = value;
			}
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x0600148D RID: 5261 RVA: 0x0003156E File Offset: 0x0002F76E
		// (set) Token: 0x0600148E RID: 5262 RVA: 0x00031576 File Offset: 0x0002F776
		[XmlAttribute]
		public uint parentSet
		{
			get
			{
				return this.parentSetField;
			}
			set
			{
				this.parentSetField = value;
			}
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x0600148F RID: 5263 RVA: 0x0003157F File Offset: 0x0002F77F
		// (set) Token: 0x06001490 RID: 5264 RVA: 0x00031587 File Offset: 0x0002F787
		[XmlIgnore]
		public bool parentSetSpecified
		{
			get
			{
				return this.parentSetFieldSpecified;
			}
			set
			{
				this.parentSetFieldSpecified = value;
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06001491 RID: 5265 RVA: 0x00031590 File Offset: 0x0002F790
		// (set) Token: 0x06001492 RID: 5266 RVA: 0x00031598 File Offset: 0x0002F798
		[XmlAttribute]
		[DefaultValue(0)]
		public int iconSet
		{
			get
			{
				return this.iconSetField;
			}
			set
			{
				this.iconSetField = value;
			}
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06001493 RID: 5267 RVA: 0x000315A1 File Offset: 0x0002F7A1
		// (set) Token: 0x06001494 RID: 5268 RVA: 0x000315A9 File Offset: 0x0002F7A9
		[DefaultValue(false)]
		[XmlAttribute]
		public bool attribute
		{
			get
			{
				return this.attributeField;
			}
			set
			{
				this.attributeField = value;
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06001495 RID: 5269 RVA: 0x000315B2 File Offset: 0x0002F7B2
		// (set) Token: 0x06001496 RID: 5270 RVA: 0x000315BA File Offset: 0x0002F7BA
		[XmlAttribute]
		[DefaultValue(false)]
		public bool time
		{
			get
			{
				return this.timeField;
			}
			set
			{
				this.timeField = value;
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06001497 RID: 5271 RVA: 0x000315C3 File Offset: 0x0002F7C3
		// (set) Token: 0x06001498 RID: 5272 RVA: 0x000315CB File Offset: 0x0002F7CB
		[XmlAttribute]
		[DefaultValue(false)]
		public bool keyAttribute
		{
			get
			{
				return this.keyAttributeField;
			}
			set
			{
				this.keyAttributeField = value;
			}
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06001499 RID: 5273 RVA: 0x000315D4 File Offset: 0x0002F7D4
		// (set) Token: 0x0600149A RID: 5274 RVA: 0x000315DC File Offset: 0x0002F7DC
		[XmlAttribute]
		public string defaultMemberUniqueName
		{
			get
			{
				return this.defaultMemberUniqueNameField;
			}
			set
			{
				this.defaultMemberUniqueNameField = value;
			}
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x0600149B RID: 5275 RVA: 0x000315E5 File Offset: 0x0002F7E5
		// (set) Token: 0x0600149C RID: 5276 RVA: 0x000315ED File Offset: 0x0002F7ED
		[XmlAttribute]
		public string allUniqueName
		{
			get
			{
				return this.allUniqueNameField;
			}
			set
			{
				this.allUniqueNameField = value;
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x0600149D RID: 5277 RVA: 0x000315F6 File Offset: 0x0002F7F6
		// (set) Token: 0x0600149E RID: 5278 RVA: 0x000315FE File Offset: 0x0002F7FE
		[XmlAttribute]
		public string allCaption
		{
			get
			{
				return this.allCaptionField;
			}
			set
			{
				this.allCaptionField = value;
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x0600149F RID: 5279 RVA: 0x00031607 File Offset: 0x0002F807
		// (set) Token: 0x060014A0 RID: 5280 RVA: 0x0003160F File Offset: 0x0002F80F
		[XmlAttribute]
		public string dimensionUniqueName
		{
			get
			{
				return this.dimensionUniqueNameField;
			}
			set
			{
				this.dimensionUniqueNameField = value;
			}
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x060014A1 RID: 5281 RVA: 0x00031618 File Offset: 0x0002F818
		// (set) Token: 0x060014A2 RID: 5282 RVA: 0x00031620 File Offset: 0x0002F820
		[XmlAttribute]
		public string displayFolder
		{
			get
			{
				return this.displayFolderField;
			}
			set
			{
				this.displayFolderField = value;
			}
		}

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x060014A3 RID: 5283 RVA: 0x00031629 File Offset: 0x0002F829
		// (set) Token: 0x060014A4 RID: 5284 RVA: 0x00031631 File Offset: 0x0002F831
		[XmlAttribute]
		public string measureGroup
		{
			get
			{
				return this.measureGroupField;
			}
			set
			{
				this.measureGroupField = value;
			}
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x060014A5 RID: 5285 RVA: 0x0003163A File Offset: 0x0002F83A
		// (set) Token: 0x060014A6 RID: 5286 RVA: 0x00031642 File Offset: 0x0002F842
		[DefaultValue(false)]
		[XmlAttribute]
		public bool measures
		{
			get
			{
				return this.measuresField;
			}
			set
			{
				this.measuresField = value;
			}
		}

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x060014A7 RID: 5287 RVA: 0x0003164B File Offset: 0x0002F84B
		// (set) Token: 0x060014A8 RID: 5288 RVA: 0x00031653 File Offset: 0x0002F853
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

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x060014A9 RID: 5289 RVA: 0x0003165C File Offset: 0x0002F85C
		// (set) Token: 0x060014AA RID: 5290 RVA: 0x00031664 File Offset: 0x0002F864
		[DefaultValue(false)]
		[XmlAttribute]
		public bool oneField
		{
			get
			{
				return this.oneFieldField;
			}
			set
			{
				this.oneFieldField = value;
			}
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x060014AB RID: 5291 RVA: 0x0003166D File Offset: 0x0002F86D
		// (set) Token: 0x060014AC RID: 5292 RVA: 0x00031675 File Offset: 0x0002F875
		[XmlAttribute]
		public ushort memberValueDatatype
		{
			get
			{
				return this.memberValueDatatypeField;
			}
			set
			{
				this.memberValueDatatypeField = value;
			}
		}

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x060014AD RID: 5293 RVA: 0x0003167E File Offset: 0x0002F87E
		// (set) Token: 0x060014AE RID: 5294 RVA: 0x00031686 File Offset: 0x0002F886
		[XmlIgnore]
		public bool memberValueDatatypeSpecified
		{
			get
			{
				return this.memberValueDatatypeFieldSpecified;
			}
			set
			{
				this.memberValueDatatypeFieldSpecified = value;
			}
		}

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x060014AF RID: 5295 RVA: 0x0003168F File Offset: 0x0002F88F
		// (set) Token: 0x060014B0 RID: 5296 RVA: 0x00031697 File Offset: 0x0002F897
		[XmlAttribute]
		public bool unbalanced
		{
			get
			{
				return this.unbalancedField;
			}
			set
			{
				this.unbalancedField = value;
			}
		}

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x060014B1 RID: 5297 RVA: 0x000316A0 File Offset: 0x0002F8A0
		// (set) Token: 0x060014B2 RID: 5298 RVA: 0x000316A8 File Offset: 0x0002F8A8
		[XmlIgnore]
		public bool unbalancedSpecified
		{
			get
			{
				return this.unbalancedFieldSpecified;
			}
			set
			{
				this.unbalancedFieldSpecified = value;
			}
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x060014B3 RID: 5299 RVA: 0x000316B1 File Offset: 0x0002F8B1
		// (set) Token: 0x060014B4 RID: 5300 RVA: 0x000316B9 File Offset: 0x0002F8B9
		[XmlAttribute]
		public bool unbalancedGroup
		{
			get
			{
				return this.unbalancedGroupField;
			}
			set
			{
				this.unbalancedGroupField = value;
			}
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x060014B5 RID: 5301 RVA: 0x000316C2 File Offset: 0x0002F8C2
		// (set) Token: 0x060014B6 RID: 5302 RVA: 0x000316CA File Offset: 0x0002F8CA
		[XmlIgnore]
		public bool unbalancedGroupSpecified
		{
			get
			{
				return this.unbalancedGroupFieldSpecified;
			}
			set
			{
				this.unbalancedGroupFieldSpecified = value;
			}
		}

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x060014B7 RID: 5303 RVA: 0x000316D3 File Offset: 0x0002F8D3
		// (set) Token: 0x060014B8 RID: 5304 RVA: 0x000316DB File Offset: 0x0002F8DB
		[DefaultValue(false)]
		[XmlAttribute]
		public bool hidden
		{
			get
			{
				return this.hiddenField;
			}
			set
			{
				this.hiddenField = value;
			}
		}

		// Token: 0x04000B37 RID: 2871
		private CT_FieldsUsage fieldsUsageField;

		// Token: 0x04000B38 RID: 2872
		private CT_GroupLevels groupLevelsField;

		// Token: 0x04000B39 RID: 2873
		private CT_ExtensionList extLstField;

		// Token: 0x04000B3A RID: 2874
		private string uniqueNameField;

		// Token: 0x04000B3B RID: 2875
		private string captionField;

		// Token: 0x04000B3C RID: 2876
		private bool measureField;

		// Token: 0x04000B3D RID: 2877
		private bool setField;

		// Token: 0x04000B3E RID: 2878
		private uint parentSetField;

		// Token: 0x04000B3F RID: 2879
		private bool parentSetFieldSpecified;

		// Token: 0x04000B40 RID: 2880
		private int iconSetField;

		// Token: 0x04000B41 RID: 2881
		private bool attributeField;

		// Token: 0x04000B42 RID: 2882
		private bool timeField;

		// Token: 0x04000B43 RID: 2883
		private bool keyAttributeField;

		// Token: 0x04000B44 RID: 2884
		private string defaultMemberUniqueNameField;

		// Token: 0x04000B45 RID: 2885
		private string allUniqueNameField;

		// Token: 0x04000B46 RID: 2886
		private string allCaptionField;

		// Token: 0x04000B47 RID: 2887
		private string dimensionUniqueNameField;

		// Token: 0x04000B48 RID: 2888
		private string displayFolderField;

		// Token: 0x04000B49 RID: 2889
		private string measureGroupField;

		// Token: 0x04000B4A RID: 2890
		private bool measuresField;

		// Token: 0x04000B4B RID: 2891
		private uint countField;

		// Token: 0x04000B4C RID: 2892
		private bool oneFieldField;

		// Token: 0x04000B4D RID: 2893
		private ushort memberValueDatatypeField;

		// Token: 0x04000B4E RID: 2894
		private bool memberValueDatatypeFieldSpecified;

		// Token: 0x04000B4F RID: 2895
		private bool unbalancedField;

		// Token: 0x04000B50 RID: 2896
		private bool unbalancedFieldSpecified;

		// Token: 0x04000B51 RID: 2897
		private bool unbalancedGroupField;

		// Token: 0x04000B52 RID: 2898
		private bool unbalancedGroupFieldSpecified;

		// Token: 0x04000B53 RID: 2899
		private bool hiddenField;
	}
}

using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004A4 RID: 1188
	public class CT_SortCondition
	{
		// Token: 0x06002E6D RID: 11885 RVA: 0x00077D7E File Offset: 0x00075F7E
		public CT_SortCondition()
		{
			this.descendingField = false;
			this.sortByField = ST_SortBy.value;
			this.iconSetField = ST_IconSetType.Item3Arrows;
		}

		// Token: 0x06002E6E RID: 11886 RVA: 0x00077D9C File Offset: 0x00075F9C
		public static CT_SortCondition Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SortCondition ct_SortCondition = new CT_SortCondition();
			if (node.Attributes["descending"] != null)
			{
				ct_SortCondition.descending = XmlHelper.ReadBool(node.Attributes["descending"]);
			}
			if (node.Attributes["sortBy"] != null)
			{
				ct_SortCondition.sortBy = (ST_SortBy)Enum.Parse(typeof(ST_SortBy), node.Attributes["sortBy"].Value);
			}
			ct_SortCondition.@ref = XmlHelper.ReadString(node.Attributes["ref"]);
			ct_SortCondition.customList = XmlHelper.ReadString(node.Attributes["customList"]);
			if (node.Attributes["dxfId"] != null)
			{
				ct_SortCondition.dxfId = XmlHelper.ReadUInt(node.Attributes["dxfId"]);
			}
			if (node.Attributes["iconSet"] != null)
			{
				ct_SortCondition.iconSet = XmlHelper.GetEnumValueFromString<ST_IconSetType>(node.Attributes["iconSet"].Value);
			}
			if (node.Attributes["iconId"] != null)
			{
				ct_SortCondition.iconId = XmlHelper.ReadUInt(node.Attributes["iconId"]);
			}
			return ct_SortCondition;
		}

		// Token: 0x06002E6F RID: 11887 RVA: 0x00077EE8 File Offset: 0x000760E8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "descending", this.descending);
			XmlHelper.WriteAttribute(sw, "sortBy", this.sortBy.ToString());
			XmlHelper.WriteAttribute(sw, "ref", this.@ref);
			XmlHelper.WriteAttribute(sw, "customList", this.customList);
			XmlHelper.WriteAttribute(sw, "dxfId", this.dxfId);
			XmlHelper.WriteAttribute(sw, "iconSet", XmlHelper.GetEnumValue(this.iconSet));
			XmlHelper.WriteAttribute(sw, "iconId", this.iconId);
			sw.Write("/>");
		}

		// Token: 0x170010D2 RID: 4306
		// (get) Token: 0x06002E70 RID: 11888 RVA: 0x00077F9C File Offset: 0x0007619C
		// (set) Token: 0x06002E71 RID: 11889 RVA: 0x00077FA4 File Offset: 0x000761A4
		[DefaultValue(false)]
		public bool descending
		{
			get
			{
				return this.descendingField;
			}
			set
			{
				this.descendingField = value;
			}
		}

		// Token: 0x170010D3 RID: 4307
		// (get) Token: 0x06002E72 RID: 11890 RVA: 0x00077FAD File Offset: 0x000761AD
		// (set) Token: 0x06002E73 RID: 11891 RVA: 0x00077FB5 File Offset: 0x000761B5
		[DefaultValue(ST_SortBy.value)]
		public ST_SortBy sortBy
		{
			get
			{
				return this.sortByField;
			}
			set
			{
				this.sortByField = value;
			}
		}

		// Token: 0x170010D4 RID: 4308
		// (get) Token: 0x06002E74 RID: 11892 RVA: 0x00077FBE File Offset: 0x000761BE
		// (set) Token: 0x06002E75 RID: 11893 RVA: 0x00077FC6 File Offset: 0x000761C6
		public string @ref
		{
			get
			{
				return this.refField;
			}
			set
			{
				this.refField = value;
			}
		}

		// Token: 0x170010D5 RID: 4309
		// (get) Token: 0x06002E76 RID: 11894 RVA: 0x00077FCF File Offset: 0x000761CF
		// (set) Token: 0x06002E77 RID: 11895 RVA: 0x00077FD7 File Offset: 0x000761D7
		public string customList
		{
			get
			{
				return this.customListField;
			}
			set
			{
				this.customListField = value;
			}
		}

		// Token: 0x170010D6 RID: 4310
		// (get) Token: 0x06002E78 RID: 11896 RVA: 0x00077FE0 File Offset: 0x000761E0
		// (set) Token: 0x06002E79 RID: 11897 RVA: 0x00077FE8 File Offset: 0x000761E8
		public uint dxfId
		{
			get
			{
				return this.dxfIdField;
			}
			set
			{
				this.dxfIdField = value;
			}
		}

		// Token: 0x170010D7 RID: 4311
		// (get) Token: 0x06002E7A RID: 11898 RVA: 0x00077FF1 File Offset: 0x000761F1
		// (set) Token: 0x06002E7B RID: 11899 RVA: 0x00077FF9 File Offset: 0x000761F9
		[XmlIgnore]
		public bool dxfIdSpecified
		{
			get
			{
				return this.dxfIdFieldSpecified;
			}
			set
			{
				this.dxfIdFieldSpecified = value;
			}
		}

		// Token: 0x170010D8 RID: 4312
		// (get) Token: 0x06002E7C RID: 11900 RVA: 0x00078002 File Offset: 0x00076202
		// (set) Token: 0x06002E7D RID: 11901 RVA: 0x0007800A File Offset: 0x0007620A
		[DefaultValue(ST_IconSetType.Item3Arrows)]
		public ST_IconSetType iconSet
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

		// Token: 0x170010D9 RID: 4313
		// (get) Token: 0x06002E7E RID: 11902 RVA: 0x00078013 File Offset: 0x00076213
		// (set) Token: 0x06002E7F RID: 11903 RVA: 0x0007801B File Offset: 0x0007621B
		public uint iconId
		{
			get
			{
				return this.iconIdField;
			}
			set
			{
				this.iconIdField = value;
			}
		}

		// Token: 0x170010DA RID: 4314
		// (get) Token: 0x06002E80 RID: 11904 RVA: 0x00078024 File Offset: 0x00076224
		// (set) Token: 0x06002E81 RID: 11905 RVA: 0x0007802C File Offset: 0x0007622C
		[XmlIgnore]
		public bool iconIdSpecified
		{
			get
			{
				return this.iconIdFieldSpecified;
			}
			set
			{
				this.iconIdFieldSpecified = value;
			}
		}

		// Token: 0x04001DFD RID: 7677
		private bool descendingField;

		// Token: 0x04001DFE RID: 7678
		private ST_SortBy sortByField;

		// Token: 0x04001DFF RID: 7679
		private string refField;

		// Token: 0x04001E00 RID: 7680
		private string customListField;

		// Token: 0x04001E01 RID: 7681
		private uint dxfIdField;

		// Token: 0x04001E02 RID: 7682
		private bool dxfIdFieldSpecified;

		// Token: 0x04001E03 RID: 7683
		private ST_IconSetType iconSetField;

		// Token: 0x04001E04 RID: 7684
		private uint iconIdField;

		// Token: 0x04001E05 RID: 7685
		private bool iconIdFieldSpecified;
	}
}

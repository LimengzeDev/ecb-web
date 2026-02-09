using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000229 RID: 553
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_PivotField
	{
		// Token: 0x0600167E RID: 5758 RVA: 0x00035C34 File Offset: 0x00033E34
		public static CT_PivotField Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PivotField ct_PivotField = new CT_PivotField();
			ct_PivotField.name = XmlHelper.ReadString(node.Attributes["name"]);
			if (node.Attributes["axis"] != null)
			{
				ct_PivotField.axis = (ST_Axis)Enum.Parse(typeof(ST_Axis), node.Attributes["axis"].Value);
			}
			if (node.Attributes["dataField"] != null)
			{
				ct_PivotField.dataField = XmlHelper.ReadBool(node.Attributes["dataField"]);
			}
			ct_PivotField.subtotalCaption = XmlHelper.ReadString(node.Attributes["subtotalCaption"]);
			if (node.Attributes["showDropDowns"] != null)
			{
				ct_PivotField.showDropDowns = XmlHelper.ReadBool(node.Attributes["showDropDowns"]);
			}
			if (node.Attributes["hiddenLevel"] != null)
			{
				ct_PivotField.hiddenLevel = XmlHelper.ReadBool(node.Attributes["hiddenLevel"]);
			}
			ct_PivotField.uniqueMemberProperty = XmlHelper.ReadString(node.Attributes["uniqueMemberProperty"]);
			if (node.Attributes["compact"] != null)
			{
				ct_PivotField.compact = XmlHelper.ReadBool(node.Attributes["compact"]);
			}
			if (node.Attributes["allDrilled"] != null)
			{
				ct_PivotField.allDrilled = XmlHelper.ReadBool(node.Attributes["allDrilled"]);
			}
			if (node.Attributes["numFmtId"] != null)
			{
				ct_PivotField.numFmtId = XmlHelper.ReadUInt(node.Attributes["numFmtId"]);
			}
			if (node.Attributes["outline"] != null)
			{
				ct_PivotField.outline = XmlHelper.ReadBool(node.Attributes["outline"]);
			}
			if (node.Attributes["subtotalTop"] != null)
			{
				ct_PivotField.subtotalTop = XmlHelper.ReadBool(node.Attributes["subtotalTop"]);
			}
			if (node.Attributes["dragToRow"] != null)
			{
				ct_PivotField.dragToRow = XmlHelper.ReadBool(node.Attributes["dragToRow"]);
			}
			if (node.Attributes["dragToCol"] != null)
			{
				ct_PivotField.dragToCol = XmlHelper.ReadBool(node.Attributes["dragToCol"]);
			}
			if (node.Attributes["multipleItemSelectionAllowed"] != null)
			{
				ct_PivotField.multipleItemSelectionAllowed = XmlHelper.ReadBool(node.Attributes["multipleItemSelectionAllowed"]);
			}
			if (node.Attributes["dragToPage"] != null)
			{
				ct_PivotField.dragToPage = XmlHelper.ReadBool(node.Attributes["dragToPage"]);
			}
			if (node.Attributes["dragToData"] != null)
			{
				ct_PivotField.dragToData = XmlHelper.ReadBool(node.Attributes["dragToData"]);
			}
			if (node.Attributes["dragOff"] != null)
			{
				ct_PivotField.dragOff = XmlHelper.ReadBool(node.Attributes["dragOff"]);
			}
			if (node.Attributes["showAll"] != null)
			{
				ct_PivotField.showAll = XmlHelper.ReadBool(node.Attributes["showAll"]);
			}
			if (node.Attributes["insertBlankRow"] != null)
			{
				ct_PivotField.insertBlankRow = XmlHelper.ReadBool(node.Attributes["insertBlankRow"]);
			}
			if (node.Attributes["serverField"] != null)
			{
				ct_PivotField.serverField = XmlHelper.ReadBool(node.Attributes["serverField"]);
			}
			if (node.Attributes["insertPageBreak"] != null)
			{
				ct_PivotField.insertPageBreak = XmlHelper.ReadBool(node.Attributes["insertPageBreak"]);
			}
			if (node.Attributes["autoShow"] != null)
			{
				ct_PivotField.autoShow = XmlHelper.ReadBool(node.Attributes["autoShow"]);
			}
			if (node.Attributes["topAutoShow"] != null)
			{
				ct_PivotField.topAutoShow = XmlHelper.ReadBool(node.Attributes["topAutoShow"]);
			}
			if (node.Attributes["hideNewItems"] != null)
			{
				ct_PivotField.hideNewItems = XmlHelper.ReadBool(node.Attributes["hideNewItems"]);
			}
			if (node.Attributes["measureFilter"] != null)
			{
				ct_PivotField.measureFilter = XmlHelper.ReadBool(node.Attributes["measureFilter"]);
			}
			if (node.Attributes["includeNewItemsInFilter"] != null)
			{
				ct_PivotField.includeNewItemsInFilter = XmlHelper.ReadBool(node.Attributes["includeNewItemsInFilter"]);
			}
			if (node.Attributes["itemPageCount"] != null)
			{
				ct_PivotField.itemPageCount = XmlHelper.ReadUInt(node.Attributes["itemPageCount"]);
			}
			if (node.Attributes["sortType"] != null)
			{
				ct_PivotField.sortType = (ST_FieldSortType)Enum.Parse(typeof(ST_FieldSortType), node.Attributes["sortType"].Value);
			}
			if (node.Attributes["dataSourceSort"] != null)
			{
				ct_PivotField.dataSourceSort = XmlHelper.ReadBool(node.Attributes["dataSourceSort"]);
			}
			if (node.Attributes["nonAutoSortDefault"] != null)
			{
				ct_PivotField.nonAutoSortDefault = XmlHelper.ReadBool(node.Attributes["nonAutoSortDefault"]);
			}
			if (node.Attributes["rankBy"] != null)
			{
				ct_PivotField.rankBy = XmlHelper.ReadUInt(node.Attributes["rankBy"]);
			}
			if (node.Attributes["defaultSubtotal"] != null)
			{
				ct_PivotField.defaultSubtotal = XmlHelper.ReadBool(node.Attributes["defaultSubtotal"]);
			}
			if (node.Attributes["sumSubtotal"] != null)
			{
				ct_PivotField.sumSubtotal = XmlHelper.ReadBool(node.Attributes["sumSubtotal"]);
			}
			if (node.Attributes["countASubtotal"] != null)
			{
				ct_PivotField.countASubtotal = XmlHelper.ReadBool(node.Attributes["countASubtotal"]);
			}
			if (node.Attributes["avgSubtotal"] != null)
			{
				ct_PivotField.avgSubtotal = XmlHelper.ReadBool(node.Attributes["avgSubtotal"]);
			}
			if (node.Attributes["maxSubtotal"] != null)
			{
				ct_PivotField.maxSubtotal = XmlHelper.ReadBool(node.Attributes["maxSubtotal"]);
			}
			if (node.Attributes["minSubtotal"] != null)
			{
				ct_PivotField.minSubtotal = XmlHelper.ReadBool(node.Attributes["minSubtotal"]);
			}
			if (node.Attributes["productSubtotal"] != null)
			{
				ct_PivotField.productSubtotal = XmlHelper.ReadBool(node.Attributes["productSubtotal"]);
			}
			if (node.Attributes["countSubtotal"] != null)
			{
				ct_PivotField.countSubtotal = XmlHelper.ReadBool(node.Attributes["countSubtotal"]);
			}
			if (node.Attributes["stdDevSubtotal"] != null)
			{
				ct_PivotField.stdDevSubtotal = XmlHelper.ReadBool(node.Attributes["stdDevSubtotal"]);
			}
			if (node.Attributes["stdDevPSubtotal"] != null)
			{
				ct_PivotField.stdDevPSubtotal = XmlHelper.ReadBool(node.Attributes["stdDevPSubtotal"]);
			}
			if (node.Attributes["varSubtotal"] != null)
			{
				ct_PivotField.varSubtotal = XmlHelper.ReadBool(node.Attributes["varSubtotal"]);
			}
			if (node.Attributes["varPSubtotal"] != null)
			{
				ct_PivotField.varPSubtotal = XmlHelper.ReadBool(node.Attributes["varPSubtotal"]);
			}
			if (node.Attributes["showPropCell"] != null)
			{
				ct_PivotField.showPropCell = XmlHelper.ReadBool(node.Attributes["showPropCell"]);
			}
			if (node.Attributes["showPropTip"] != null)
			{
				ct_PivotField.showPropTip = XmlHelper.ReadBool(node.Attributes["showPropTip"]);
			}
			if (node.Attributes["showPropAsCaption"] != null)
			{
				ct_PivotField.showPropAsCaption = XmlHelper.ReadBool(node.Attributes["showPropAsCaption"]);
			}
			if (node.Attributes["defaultAttributeDrillState"] != null)
			{
				ct_PivotField.defaultAttributeDrillState = XmlHelper.ReadBool(node.Attributes["defaultAttributeDrillState"]);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "items")
				{
					ct_PivotField.items = CT_Items.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "autoSortScope")
				{
					ct_PivotField.autoSortScope = CT_AutoSortScope.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_PivotField.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_PivotField;
		}

		// Token: 0x0600167F RID: 5759 RVA: 0x00036558 File Offset: 0x00034758
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "axis", this.axis.ToString());
			XmlHelper.WriteAttribute(sw, "dataField", this.dataField);
			XmlHelper.WriteAttribute(sw, "subtotalCaption", this.subtotalCaption);
			XmlHelper.WriteAttribute(sw, "showDropDowns", this.showDropDowns);
			XmlHelper.WriteAttribute(sw, "hiddenLevel", this.hiddenLevel);
			XmlHelper.WriteAttribute(sw, "uniqueMemberProperty", this.uniqueMemberProperty);
			XmlHelper.WriteAttribute(sw, "compact", this.compact);
			XmlHelper.WriteAttribute(sw, "allDrilled", this.allDrilled);
			XmlHelper.WriteAttribute(sw, "numFmtId", this.numFmtId);
			XmlHelper.WriteAttribute(sw, "outline", this.outline);
			XmlHelper.WriteAttribute(sw, "subtotalTop", this.subtotalTop);
			XmlHelper.WriteAttribute(sw, "dragToRow", this.dragToRow);
			XmlHelper.WriteAttribute(sw, "dragToCol", this.dragToCol);
			XmlHelper.WriteAttribute(sw, "multipleItemSelectionAllowed", this.multipleItemSelectionAllowed);
			XmlHelper.WriteAttribute(sw, "dragToPage", this.dragToPage);
			XmlHelper.WriteAttribute(sw, "dragToData", this.dragToData);
			XmlHelper.WriteAttribute(sw, "dragOff", this.dragOff);
			XmlHelper.WriteAttribute(sw, "showAll", this.showAll);
			XmlHelper.WriteAttribute(sw, "insertBlankRow", this.insertBlankRow);
			XmlHelper.WriteAttribute(sw, "serverField", this.serverField);
			XmlHelper.WriteAttribute(sw, "insertPageBreak", this.insertPageBreak);
			XmlHelper.WriteAttribute(sw, "autoShow", this.autoShow);
			XmlHelper.WriteAttribute(sw, "topAutoShow", this.topAutoShow);
			XmlHelper.WriteAttribute(sw, "hideNewItems", this.hideNewItems);
			XmlHelper.WriteAttribute(sw, "measureFilter", this.measureFilter);
			XmlHelper.WriteAttribute(sw, "includeNewItemsInFilter", this.includeNewItemsInFilter);
			XmlHelper.WriteAttribute(sw, "itemPageCount", this.itemPageCount);
			XmlHelper.WriteAttribute(sw, "sortType", this.sortType.ToString());
			XmlHelper.WriteAttribute(sw, "dataSourceSort", this.dataSourceSort);
			XmlHelper.WriteAttribute(sw, "nonAutoSortDefault", this.nonAutoSortDefault);
			XmlHelper.WriteAttribute(sw, "rankBy", this.rankBy);
			XmlHelper.WriteAttribute(sw, "defaultSubtotal", this.defaultSubtotal);
			XmlHelper.WriteAttribute(sw, "sumSubtotal", this.sumSubtotal);
			XmlHelper.WriteAttribute(sw, "countASubtotal", this.countASubtotal);
			XmlHelper.WriteAttribute(sw, "avgSubtotal", this.avgSubtotal);
			XmlHelper.WriteAttribute(sw, "maxSubtotal", this.maxSubtotal);
			XmlHelper.WriteAttribute(sw, "minSubtotal", this.minSubtotal);
			XmlHelper.WriteAttribute(sw, "productSubtotal", this.productSubtotal);
			XmlHelper.WriteAttribute(sw, "countSubtotal", this.countSubtotal);
			XmlHelper.WriteAttribute(sw, "stdDevSubtotal", this.stdDevSubtotal);
			XmlHelper.WriteAttribute(sw, "stdDevPSubtotal", this.stdDevPSubtotal);
			XmlHelper.WriteAttribute(sw, "varSubtotal", this.varSubtotal);
			XmlHelper.WriteAttribute(sw, "varPSubtotal", this.varPSubtotal);
			XmlHelper.WriteAttribute(sw, "showPropCell", this.showPropCell);
			XmlHelper.WriteAttribute(sw, "showPropTip", this.showPropTip);
			XmlHelper.WriteAttribute(sw, "showPropAsCaption", this.showPropAsCaption);
			XmlHelper.WriteAttribute(sw, "defaultAttributeDrillState", this.defaultAttributeDrillState);
			sw.Write(">");
			if (this.items != null)
			{
				this.items.Write(sw, "items");
			}
			if (this.autoSortScope != null)
			{
				this.autoSortScope.Write(sw, "autoSortScope");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001680 RID: 5760 RVA: 0x00036924 File Offset: 0x00034B24
		public CT_PivotField()
		{
			this.extLstField = new CT_ExtensionList();
			this.autoSortScopeField = new CT_AutoSortScope();
			this.itemsField = new CT_Items();
			this.dataFieldField = false;
			this.showDropDownsField = true;
			this.hiddenLevelField = false;
			this.compactField = true;
			this.allDrilledField = false;
			this.outlineField = true;
			this.subtotalTopField = true;
			this.dragToRowField = true;
			this.dragToColField = true;
			this.multipleItemSelectionAllowedField = false;
			this.dragToPageField = true;
			this.dragToDataField = true;
			this.dragOffField = true;
			this.showAllField = true;
			this.insertBlankRowField = false;
			this.serverFieldField = false;
			this.insertPageBreakField = false;
			this.autoShowField = false;
			this.topAutoShowField = true;
			this.hideNewItemsField = false;
			this.measureFilterField = false;
			this.includeNewItemsInFilterField = false;
			this.itemPageCountField = 10U;
			this.sortTypeField = ST_FieldSortType.manual;
			this.nonAutoSortDefaultField = false;
			this.defaultSubtotalField = true;
			this.sumSubtotalField = false;
			this.countASubtotalField = false;
			this.avgSubtotalField = false;
			this.maxSubtotalField = false;
			this.minSubtotalField = false;
			this.productSubtotalField = false;
			this.countSubtotalField = false;
			this.stdDevSubtotalField = false;
			this.stdDevPSubtotalField = false;
			this.varSubtotalField = false;
			this.varPSubtotalField = false;
			this.showPropCellField = false;
			this.showPropTipField = false;
			this.showPropAsCaptionField = false;
			this.defaultAttributeDrillStateField = false;
		}

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06001681 RID: 5761 RVA: 0x00036A78 File Offset: 0x00034C78
		// (set) Token: 0x06001682 RID: 5762 RVA: 0x00036A80 File Offset: 0x00034C80
		[XmlElement(Order = 0)]
		public CT_Items items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06001683 RID: 5763 RVA: 0x00036A89 File Offset: 0x00034C89
		// (set) Token: 0x06001684 RID: 5764 RVA: 0x00036A91 File Offset: 0x00034C91
		[XmlElement(Order = 1)]
		public CT_AutoSortScope autoSortScope
		{
			get
			{
				return this.autoSortScopeField;
			}
			set
			{
				this.autoSortScopeField = value;
			}
		}

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x06001685 RID: 5765 RVA: 0x00036A9A File Offset: 0x00034C9A
		// (set) Token: 0x06001686 RID: 5766 RVA: 0x00036AA2 File Offset: 0x00034CA2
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

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x06001687 RID: 5767 RVA: 0x00036AAB File Offset: 0x00034CAB
		// (set) Token: 0x06001688 RID: 5768 RVA: 0x00036AB3 File Offset: 0x00034CB3
		[XmlAttribute]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06001689 RID: 5769 RVA: 0x00036ABC File Offset: 0x00034CBC
		// (set) Token: 0x0600168A RID: 5770 RVA: 0x00036AC4 File Offset: 0x00034CC4
		[XmlAttribute]
		public ST_Axis axis
		{
			get
			{
				return this.axisField;
			}
			set
			{
				this.axisField = value;
			}
		}

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x0600168B RID: 5771 RVA: 0x00036ACD File Offset: 0x00034CCD
		// (set) Token: 0x0600168C RID: 5772 RVA: 0x00036AD5 File Offset: 0x00034CD5
		[XmlIgnore]
		public bool axisSpecified
		{
			get
			{
				return this.axisFieldSpecified;
			}
			set
			{
				this.axisFieldSpecified = value;
			}
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x0600168D RID: 5773 RVA: 0x00036ADE File Offset: 0x00034CDE
		// (set) Token: 0x0600168E RID: 5774 RVA: 0x00036AE6 File Offset: 0x00034CE6
		[XmlAttribute]
		[DefaultValue(false)]
		public bool dataField
		{
			get
			{
				return this.dataFieldField;
			}
			set
			{
				this.dataFieldField = value;
			}
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x0600168F RID: 5775 RVA: 0x00036AEF File Offset: 0x00034CEF
		// (set) Token: 0x06001690 RID: 5776 RVA: 0x00036AF7 File Offset: 0x00034CF7
		[XmlAttribute]
		public string subtotalCaption
		{
			get
			{
				return this.subtotalCaptionField;
			}
			set
			{
				this.subtotalCaptionField = value;
			}
		}

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06001691 RID: 5777 RVA: 0x00036B00 File Offset: 0x00034D00
		// (set) Token: 0x06001692 RID: 5778 RVA: 0x00036B08 File Offset: 0x00034D08
		[XmlAttribute]
		[DefaultValue(true)]
		public bool showDropDowns
		{
			get
			{
				return this.showDropDownsField;
			}
			set
			{
				this.showDropDownsField = value;
			}
		}

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06001693 RID: 5779 RVA: 0x00036B11 File Offset: 0x00034D11
		// (set) Token: 0x06001694 RID: 5780 RVA: 0x00036B19 File Offset: 0x00034D19
		[XmlAttribute]
		[DefaultValue(false)]
		public bool hiddenLevel
		{
			get
			{
				return this.hiddenLevelField;
			}
			set
			{
				this.hiddenLevelField = value;
			}
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06001695 RID: 5781 RVA: 0x00036B22 File Offset: 0x00034D22
		// (set) Token: 0x06001696 RID: 5782 RVA: 0x00036B2A File Offset: 0x00034D2A
		[XmlAttribute]
		public string uniqueMemberProperty
		{
			get
			{
				return this.uniqueMemberPropertyField;
			}
			set
			{
				this.uniqueMemberPropertyField = value;
			}
		}

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06001697 RID: 5783 RVA: 0x00036B33 File Offset: 0x00034D33
		// (set) Token: 0x06001698 RID: 5784 RVA: 0x00036B3B File Offset: 0x00034D3B
		[DefaultValue(true)]
		[XmlAttribute]
		public bool compact
		{
			get
			{
				return this.compactField;
			}
			set
			{
				this.compactField = value;
			}
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06001699 RID: 5785 RVA: 0x00036B44 File Offset: 0x00034D44
		// (set) Token: 0x0600169A RID: 5786 RVA: 0x00036B4C File Offset: 0x00034D4C
		[XmlAttribute]
		[DefaultValue(false)]
		public bool allDrilled
		{
			get
			{
				return this.allDrilledField;
			}
			set
			{
				this.allDrilledField = value;
			}
		}

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x0600169B RID: 5787 RVA: 0x00036B55 File Offset: 0x00034D55
		// (set) Token: 0x0600169C RID: 5788 RVA: 0x00036B5D File Offset: 0x00034D5D
		[XmlAttribute]
		public uint numFmtId
		{
			get
			{
				return this.numFmtIdField;
			}
			set
			{
				this.numFmtIdField = value;
			}
		}

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x0600169D RID: 5789 RVA: 0x00036B66 File Offset: 0x00034D66
		// (set) Token: 0x0600169E RID: 5790 RVA: 0x00036B6E File Offset: 0x00034D6E
		[XmlIgnore]
		public bool numFmtIdSpecified
		{
			get
			{
				return this.numFmtIdFieldSpecified;
			}
			set
			{
				this.numFmtIdFieldSpecified = value;
			}
		}

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x0600169F RID: 5791 RVA: 0x00036B77 File Offset: 0x00034D77
		// (set) Token: 0x060016A0 RID: 5792 RVA: 0x00036B7F File Offset: 0x00034D7F
		[XmlAttribute]
		[DefaultValue(true)]
		public bool outline
		{
			get
			{
				return this.outlineField;
			}
			set
			{
				this.outlineField = value;
			}
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x060016A1 RID: 5793 RVA: 0x00036B88 File Offset: 0x00034D88
		// (set) Token: 0x060016A2 RID: 5794 RVA: 0x00036B90 File Offset: 0x00034D90
		[XmlAttribute]
		[DefaultValue(true)]
		public bool subtotalTop
		{
			get
			{
				return this.subtotalTopField;
			}
			set
			{
				this.subtotalTopField = value;
			}
		}

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x060016A3 RID: 5795 RVA: 0x00036B99 File Offset: 0x00034D99
		// (set) Token: 0x060016A4 RID: 5796 RVA: 0x00036BA1 File Offset: 0x00034DA1
		[XmlAttribute]
		[DefaultValue(true)]
		public bool dragToRow
		{
			get
			{
				return this.dragToRowField;
			}
			set
			{
				this.dragToRowField = value;
			}
		}

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x060016A5 RID: 5797 RVA: 0x00036BAA File Offset: 0x00034DAA
		// (set) Token: 0x060016A6 RID: 5798 RVA: 0x00036BB2 File Offset: 0x00034DB2
		[DefaultValue(true)]
		[XmlAttribute]
		public bool dragToCol
		{
			get
			{
				return this.dragToColField;
			}
			set
			{
				this.dragToColField = value;
			}
		}

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x060016A7 RID: 5799 RVA: 0x00036BBB File Offset: 0x00034DBB
		// (set) Token: 0x060016A8 RID: 5800 RVA: 0x00036BC3 File Offset: 0x00034DC3
		[DefaultValue(false)]
		[XmlAttribute]
		public bool multipleItemSelectionAllowed
		{
			get
			{
				return this.multipleItemSelectionAllowedField;
			}
			set
			{
				this.multipleItemSelectionAllowedField = value;
			}
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x060016A9 RID: 5801 RVA: 0x00036BCC File Offset: 0x00034DCC
		// (set) Token: 0x060016AA RID: 5802 RVA: 0x00036BD4 File Offset: 0x00034DD4
		[DefaultValue(true)]
		[XmlAttribute]
		public bool dragToPage
		{
			get
			{
				return this.dragToPageField;
			}
			set
			{
				this.dragToPageField = value;
			}
		}

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x060016AB RID: 5803 RVA: 0x00036BDD File Offset: 0x00034DDD
		// (set) Token: 0x060016AC RID: 5804 RVA: 0x00036BE5 File Offset: 0x00034DE5
		[XmlAttribute]
		[DefaultValue(true)]
		public bool dragToData
		{
			get
			{
				return this.dragToDataField;
			}
			set
			{
				this.dragToDataField = value;
			}
		}

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x060016AD RID: 5805 RVA: 0x00036BEE File Offset: 0x00034DEE
		// (set) Token: 0x060016AE RID: 5806 RVA: 0x00036BF6 File Offset: 0x00034DF6
		[DefaultValue(true)]
		[XmlAttribute]
		public bool dragOff
		{
			get
			{
				return this.dragOffField;
			}
			set
			{
				this.dragOffField = value;
			}
		}

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x060016AF RID: 5807 RVA: 0x00036BFF File Offset: 0x00034DFF
		// (set) Token: 0x060016B0 RID: 5808 RVA: 0x00036C07 File Offset: 0x00034E07
		[DefaultValue(true)]
		[XmlAttribute]
		public bool showAll
		{
			get
			{
				return this.showAllField;
			}
			set
			{
				this.showAllField = value;
			}
		}

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x060016B1 RID: 5809 RVA: 0x00036C10 File Offset: 0x00034E10
		// (set) Token: 0x060016B2 RID: 5810 RVA: 0x00036C18 File Offset: 0x00034E18
		[DefaultValue(false)]
		[XmlAttribute]
		public bool insertBlankRow
		{
			get
			{
				return this.insertBlankRowField;
			}
			set
			{
				this.insertBlankRowField = value;
			}
		}

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x060016B3 RID: 5811 RVA: 0x00036C21 File Offset: 0x00034E21
		// (set) Token: 0x060016B4 RID: 5812 RVA: 0x00036C29 File Offset: 0x00034E29
		[XmlAttribute]
		[DefaultValue(false)]
		public bool serverField
		{
			get
			{
				return this.serverFieldField;
			}
			set
			{
				this.serverFieldField = value;
			}
		}

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x060016B5 RID: 5813 RVA: 0x00036C32 File Offset: 0x00034E32
		// (set) Token: 0x060016B6 RID: 5814 RVA: 0x00036C3A File Offset: 0x00034E3A
		[DefaultValue(false)]
		[XmlAttribute]
		public bool insertPageBreak
		{
			get
			{
				return this.insertPageBreakField;
			}
			set
			{
				this.insertPageBreakField = value;
			}
		}

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x060016B7 RID: 5815 RVA: 0x00036C43 File Offset: 0x00034E43
		// (set) Token: 0x060016B8 RID: 5816 RVA: 0x00036C4B File Offset: 0x00034E4B
		[DefaultValue(false)]
		[XmlAttribute]
		public bool autoShow
		{
			get
			{
				return this.autoShowField;
			}
			set
			{
				this.autoShowField = value;
			}
		}

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x060016B9 RID: 5817 RVA: 0x00036C54 File Offset: 0x00034E54
		// (set) Token: 0x060016BA RID: 5818 RVA: 0x00036C5C File Offset: 0x00034E5C
		[XmlAttribute]
		[DefaultValue(true)]
		public bool topAutoShow
		{
			get
			{
				return this.topAutoShowField;
			}
			set
			{
				this.topAutoShowField = value;
			}
		}

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x060016BB RID: 5819 RVA: 0x00036C65 File Offset: 0x00034E65
		// (set) Token: 0x060016BC RID: 5820 RVA: 0x00036C6D File Offset: 0x00034E6D
		[DefaultValue(false)]
		[XmlAttribute]
		public bool hideNewItems
		{
			get
			{
				return this.hideNewItemsField;
			}
			set
			{
				this.hideNewItemsField = value;
			}
		}

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x060016BD RID: 5821 RVA: 0x00036C76 File Offset: 0x00034E76
		// (set) Token: 0x060016BE RID: 5822 RVA: 0x00036C7E File Offset: 0x00034E7E
		[XmlAttribute]
		[DefaultValue(false)]
		public bool measureFilter
		{
			get
			{
				return this.measureFilterField;
			}
			set
			{
				this.measureFilterField = value;
			}
		}

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x060016BF RID: 5823 RVA: 0x00036C87 File Offset: 0x00034E87
		// (set) Token: 0x060016C0 RID: 5824 RVA: 0x00036C8F File Offset: 0x00034E8F
		[XmlAttribute]
		[DefaultValue(false)]
		public bool includeNewItemsInFilter
		{
			get
			{
				return this.includeNewItemsInFilterField;
			}
			set
			{
				this.includeNewItemsInFilterField = value;
			}
		}

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x060016C1 RID: 5825 RVA: 0x00036C98 File Offset: 0x00034E98
		// (set) Token: 0x060016C2 RID: 5826 RVA: 0x00036CA0 File Offset: 0x00034EA0
		[DefaultValue(typeof(uint), "10")]
		[XmlAttribute]
		public uint itemPageCount
		{
			get
			{
				return this.itemPageCountField;
			}
			set
			{
				this.itemPageCountField = value;
			}
		}

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x060016C3 RID: 5827 RVA: 0x00036CA9 File Offset: 0x00034EA9
		// (set) Token: 0x060016C4 RID: 5828 RVA: 0x00036CB1 File Offset: 0x00034EB1
		[XmlAttribute]
		[DefaultValue(ST_FieldSortType.manual)]
		public ST_FieldSortType sortType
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

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x060016C5 RID: 5829 RVA: 0x00036CBA File Offset: 0x00034EBA
		// (set) Token: 0x060016C6 RID: 5830 RVA: 0x00036CC2 File Offset: 0x00034EC2
		[XmlAttribute]
		public bool dataSourceSort
		{
			get
			{
				return this.dataSourceSortField;
			}
			set
			{
				this.dataSourceSortField = value;
			}
		}

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x060016C7 RID: 5831 RVA: 0x00036CCB File Offset: 0x00034ECB
		// (set) Token: 0x060016C8 RID: 5832 RVA: 0x00036CD3 File Offset: 0x00034ED3
		[XmlIgnore]
		public bool dataSourceSortSpecified
		{
			get
			{
				return this.dataSourceSortFieldSpecified;
			}
			set
			{
				this.dataSourceSortFieldSpecified = value;
			}
		}

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x060016C9 RID: 5833 RVA: 0x00036CDC File Offset: 0x00034EDC
		// (set) Token: 0x060016CA RID: 5834 RVA: 0x00036CE4 File Offset: 0x00034EE4
		[DefaultValue(false)]
		[XmlAttribute]
		public bool nonAutoSortDefault
		{
			get
			{
				return this.nonAutoSortDefaultField;
			}
			set
			{
				this.nonAutoSortDefaultField = value;
			}
		}

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x060016CB RID: 5835 RVA: 0x00036CED File Offset: 0x00034EED
		// (set) Token: 0x060016CC RID: 5836 RVA: 0x00036CF5 File Offset: 0x00034EF5
		[XmlAttribute]
		public uint rankBy
		{
			get
			{
				return this.rankByField;
			}
			set
			{
				this.rankByField = value;
			}
		}

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x060016CD RID: 5837 RVA: 0x00036CFE File Offset: 0x00034EFE
		// (set) Token: 0x060016CE RID: 5838 RVA: 0x00036D06 File Offset: 0x00034F06
		[XmlIgnore]
		public bool rankBySpecified
		{
			get
			{
				return this.rankByFieldSpecified;
			}
			set
			{
				this.rankByFieldSpecified = value;
			}
		}

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x060016CF RID: 5839 RVA: 0x00036D0F File Offset: 0x00034F0F
		// (set) Token: 0x060016D0 RID: 5840 RVA: 0x00036D17 File Offset: 0x00034F17
		[DefaultValue(true)]
		[XmlAttribute]
		public bool defaultSubtotal
		{
			get
			{
				return this.defaultSubtotalField;
			}
			set
			{
				this.defaultSubtotalField = value;
			}
		}

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x060016D1 RID: 5841 RVA: 0x00036D20 File Offset: 0x00034F20
		// (set) Token: 0x060016D2 RID: 5842 RVA: 0x00036D28 File Offset: 0x00034F28
		[DefaultValue(false)]
		[XmlAttribute]
		public bool sumSubtotal
		{
			get
			{
				return this.sumSubtotalField;
			}
			set
			{
				this.sumSubtotalField = value;
			}
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x060016D3 RID: 5843 RVA: 0x00036D31 File Offset: 0x00034F31
		// (set) Token: 0x060016D4 RID: 5844 RVA: 0x00036D39 File Offset: 0x00034F39
		[XmlAttribute]
		[DefaultValue(false)]
		public bool countASubtotal
		{
			get
			{
				return this.countASubtotalField;
			}
			set
			{
				this.countASubtotalField = value;
			}
		}

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x060016D5 RID: 5845 RVA: 0x00036D42 File Offset: 0x00034F42
		// (set) Token: 0x060016D6 RID: 5846 RVA: 0x00036D4A File Offset: 0x00034F4A
		[XmlAttribute]
		[DefaultValue(false)]
		public bool avgSubtotal
		{
			get
			{
				return this.avgSubtotalField;
			}
			set
			{
				this.avgSubtotalField = value;
			}
		}

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x060016D7 RID: 5847 RVA: 0x00036D53 File Offset: 0x00034F53
		// (set) Token: 0x060016D8 RID: 5848 RVA: 0x00036D5B File Offset: 0x00034F5B
		[DefaultValue(false)]
		[XmlAttribute]
		public bool maxSubtotal
		{
			get
			{
				return this.maxSubtotalField;
			}
			set
			{
				this.maxSubtotalField = value;
			}
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x060016D9 RID: 5849 RVA: 0x00036D64 File Offset: 0x00034F64
		// (set) Token: 0x060016DA RID: 5850 RVA: 0x00036D6C File Offset: 0x00034F6C
		[XmlAttribute]
		[DefaultValue(false)]
		public bool minSubtotal
		{
			get
			{
				return this.minSubtotalField;
			}
			set
			{
				this.minSubtotalField = value;
			}
		}

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x060016DB RID: 5851 RVA: 0x00036D75 File Offset: 0x00034F75
		// (set) Token: 0x060016DC RID: 5852 RVA: 0x00036D7D File Offset: 0x00034F7D
		[DefaultValue(false)]
		[XmlAttribute]
		public bool productSubtotal
		{
			get
			{
				return this.productSubtotalField;
			}
			set
			{
				this.productSubtotalField = value;
			}
		}

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x060016DD RID: 5853 RVA: 0x00036D86 File Offset: 0x00034F86
		// (set) Token: 0x060016DE RID: 5854 RVA: 0x00036D8E File Offset: 0x00034F8E
		[DefaultValue(false)]
		[XmlAttribute]
		public bool countSubtotal
		{
			get
			{
				return this.countSubtotalField;
			}
			set
			{
				this.countSubtotalField = value;
			}
		}

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x060016DF RID: 5855 RVA: 0x00036D97 File Offset: 0x00034F97
		// (set) Token: 0x060016E0 RID: 5856 RVA: 0x00036D9F File Offset: 0x00034F9F
		[XmlAttribute]
		[DefaultValue(false)]
		public bool stdDevSubtotal
		{
			get
			{
				return this.stdDevSubtotalField;
			}
			set
			{
				this.stdDevSubtotalField = value;
			}
		}

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x060016E1 RID: 5857 RVA: 0x00036DA8 File Offset: 0x00034FA8
		// (set) Token: 0x060016E2 RID: 5858 RVA: 0x00036DB0 File Offset: 0x00034FB0
		[DefaultValue(false)]
		[XmlAttribute]
		public bool stdDevPSubtotal
		{
			get
			{
				return this.stdDevPSubtotalField;
			}
			set
			{
				this.stdDevPSubtotalField = value;
			}
		}

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x060016E3 RID: 5859 RVA: 0x00036DB9 File Offset: 0x00034FB9
		// (set) Token: 0x060016E4 RID: 5860 RVA: 0x00036DC1 File Offset: 0x00034FC1
		[XmlAttribute]
		[DefaultValue(false)]
		public bool varSubtotal
		{
			get
			{
				return this.varSubtotalField;
			}
			set
			{
				this.varSubtotalField = value;
			}
		}

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x060016E5 RID: 5861 RVA: 0x00036DCA File Offset: 0x00034FCA
		// (set) Token: 0x060016E6 RID: 5862 RVA: 0x00036DD2 File Offset: 0x00034FD2
		[XmlAttribute]
		[DefaultValue(false)]
		public bool varPSubtotal
		{
			get
			{
				return this.varPSubtotalField;
			}
			set
			{
				this.varPSubtotalField = value;
			}
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x060016E7 RID: 5863 RVA: 0x00036DDB File Offset: 0x00034FDB
		// (set) Token: 0x060016E8 RID: 5864 RVA: 0x00036DE3 File Offset: 0x00034FE3
		[XmlAttribute]
		[DefaultValue(false)]
		public bool showPropCell
		{
			get
			{
				return this.showPropCellField;
			}
			set
			{
				this.showPropCellField = value;
			}
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x060016E9 RID: 5865 RVA: 0x00036DEC File Offset: 0x00034FEC
		// (set) Token: 0x060016EA RID: 5866 RVA: 0x00036DF4 File Offset: 0x00034FF4
		[XmlAttribute]
		[DefaultValue(false)]
		public bool showPropTip
		{
			get
			{
				return this.showPropTipField;
			}
			set
			{
				this.showPropTipField = value;
			}
		}

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x060016EB RID: 5867 RVA: 0x00036DFD File Offset: 0x00034FFD
		// (set) Token: 0x060016EC RID: 5868 RVA: 0x00036E05 File Offset: 0x00035005
		[DefaultValue(false)]
		[XmlAttribute]
		public bool showPropAsCaption
		{
			get
			{
				return this.showPropAsCaptionField;
			}
			set
			{
				this.showPropAsCaptionField = value;
			}
		}

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x060016ED RID: 5869 RVA: 0x00036E0E File Offset: 0x0003500E
		// (set) Token: 0x060016EE RID: 5870 RVA: 0x00036E16 File Offset: 0x00035016
		[DefaultValue(false)]
		[XmlAttribute]
		public bool defaultAttributeDrillState
		{
			get
			{
				return this.defaultAttributeDrillStateField;
			}
			set
			{
				this.defaultAttributeDrillStateField = value;
			}
		}

		// Token: 0x060016EF RID: 5871 RVA: 0x00036E1F File Offset: 0x0003501F
		public CT_Items AddNewItems()
		{
			this.itemsField = new CT_Items();
			return this.itemsField;
		}

		// Token: 0x04000C14 RID: 3092
		private CT_Items itemsField;

		// Token: 0x04000C15 RID: 3093
		private CT_AutoSortScope autoSortScopeField;

		// Token: 0x04000C16 RID: 3094
		private CT_ExtensionList extLstField;

		// Token: 0x04000C17 RID: 3095
		private string nameField;

		// Token: 0x04000C18 RID: 3096
		private ST_Axis axisField;

		// Token: 0x04000C19 RID: 3097
		private bool axisFieldSpecified;

		// Token: 0x04000C1A RID: 3098
		private bool dataFieldField;

		// Token: 0x04000C1B RID: 3099
		private string subtotalCaptionField;

		// Token: 0x04000C1C RID: 3100
		private bool showDropDownsField;

		// Token: 0x04000C1D RID: 3101
		private bool hiddenLevelField;

		// Token: 0x04000C1E RID: 3102
		private string uniqueMemberPropertyField;

		// Token: 0x04000C1F RID: 3103
		private bool compactField;

		// Token: 0x04000C20 RID: 3104
		private bool allDrilledField;

		// Token: 0x04000C21 RID: 3105
		private uint numFmtIdField;

		// Token: 0x04000C22 RID: 3106
		private bool numFmtIdFieldSpecified;

		// Token: 0x04000C23 RID: 3107
		private bool outlineField;

		// Token: 0x04000C24 RID: 3108
		private bool subtotalTopField;

		// Token: 0x04000C25 RID: 3109
		private bool dragToRowField;

		// Token: 0x04000C26 RID: 3110
		private bool dragToColField;

		// Token: 0x04000C27 RID: 3111
		private bool multipleItemSelectionAllowedField;

		// Token: 0x04000C28 RID: 3112
		private bool dragToPageField;

		// Token: 0x04000C29 RID: 3113
		private bool dragToDataField;

		// Token: 0x04000C2A RID: 3114
		private bool dragOffField;

		// Token: 0x04000C2B RID: 3115
		private bool showAllField;

		// Token: 0x04000C2C RID: 3116
		private bool insertBlankRowField;

		// Token: 0x04000C2D RID: 3117
		private bool serverFieldField;

		// Token: 0x04000C2E RID: 3118
		private bool insertPageBreakField;

		// Token: 0x04000C2F RID: 3119
		private bool autoShowField;

		// Token: 0x04000C30 RID: 3120
		private bool topAutoShowField;

		// Token: 0x04000C31 RID: 3121
		private bool hideNewItemsField;

		// Token: 0x04000C32 RID: 3122
		private bool measureFilterField;

		// Token: 0x04000C33 RID: 3123
		private bool includeNewItemsInFilterField;

		// Token: 0x04000C34 RID: 3124
		private uint itemPageCountField;

		// Token: 0x04000C35 RID: 3125
		private ST_FieldSortType sortTypeField;

		// Token: 0x04000C36 RID: 3126
		private bool dataSourceSortField;

		// Token: 0x04000C37 RID: 3127
		private bool dataSourceSortFieldSpecified;

		// Token: 0x04000C38 RID: 3128
		private bool nonAutoSortDefaultField;

		// Token: 0x04000C39 RID: 3129
		private uint rankByField;

		// Token: 0x04000C3A RID: 3130
		private bool rankByFieldSpecified;

		// Token: 0x04000C3B RID: 3131
		private bool defaultSubtotalField;

		// Token: 0x04000C3C RID: 3132
		private bool sumSubtotalField;

		// Token: 0x04000C3D RID: 3133
		private bool countASubtotalField;

		// Token: 0x04000C3E RID: 3134
		private bool avgSubtotalField;

		// Token: 0x04000C3F RID: 3135
		private bool maxSubtotalField;

		// Token: 0x04000C40 RID: 3136
		private bool minSubtotalField;

		// Token: 0x04000C41 RID: 3137
		private bool productSubtotalField;

		// Token: 0x04000C42 RID: 3138
		private bool countSubtotalField;

		// Token: 0x04000C43 RID: 3139
		private bool stdDevSubtotalField;

		// Token: 0x04000C44 RID: 3140
		private bool stdDevPSubtotalField;

		// Token: 0x04000C45 RID: 3141
		private bool varSubtotalField;

		// Token: 0x04000C46 RID: 3142
		private bool varPSubtotalField;

		// Token: 0x04000C47 RID: 3143
		private bool showPropCellField;

		// Token: 0x04000C48 RID: 3144
		private bool showPropTipField;

		// Token: 0x04000C49 RID: 3145
		private bool showPropAsCaptionField;

		// Token: 0x04000C4A RID: 3146
		private bool defaultAttributeDrillStateField;
	}
}

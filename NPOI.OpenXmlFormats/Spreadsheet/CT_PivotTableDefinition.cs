using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000226 RID: 550
	[XmlRoot("pivotTableDefinition", Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_PivotTableDefinition
	{
		// Token: 0x0600159D RID: 5533 RVA: 0x00033B0C File Offset: 0x00031D0C
		public static CT_PivotTableDefinition Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PivotTableDefinition ct_PivotTableDefinition = new CT_PivotTableDefinition();
			ct_PivotTableDefinition.name = XmlHelper.ReadString(node.Attributes["name"]);
			if (node.Attributes["cacheId"] != null)
			{
				ct_PivotTableDefinition.cacheId = XmlHelper.ReadUInt(node.Attributes["cacheId"]);
			}
			if (node.Attributes["dataOnRows"] != null)
			{
				ct_PivotTableDefinition.dataOnRows = XmlHelper.ReadBool(node.Attributes["dataOnRows"]);
			}
			if (node.Attributes["dataPosition"] != null)
			{
				ct_PivotTableDefinition.dataPosition = XmlHelper.ReadUInt(node.Attributes["dataPosition"]);
			}
			if (node.Attributes["autoFormatId"] != null)
			{
				ct_PivotTableDefinition.autoFormatId = XmlHelper.ReadUInt(node.Attributes["autoFormatId"]);
			}
			if (node.Attributes["applyNumberFormats"] != null)
			{
				ct_PivotTableDefinition.applyNumberFormats = XmlHelper.ReadBool(node.Attributes["applyNumberFormats"]);
			}
			if (node.Attributes["applyBorderFormats"] != null)
			{
				ct_PivotTableDefinition.applyBorderFormats = XmlHelper.ReadBool(node.Attributes["applyBorderFormats"]);
			}
			if (node.Attributes["applyFontFormats"] != null)
			{
				ct_PivotTableDefinition.applyFontFormats = XmlHelper.ReadBool(node.Attributes["applyFontFormats"]);
			}
			if (node.Attributes["applyPatternFormats"] != null)
			{
				ct_PivotTableDefinition.applyPatternFormats = XmlHelper.ReadBool(node.Attributes["applyPatternFormats"]);
			}
			if (node.Attributes["applyAlignmentFormats"] != null)
			{
				ct_PivotTableDefinition.applyAlignmentFormats = XmlHelper.ReadBool(node.Attributes["applyAlignmentFormats"]);
			}
			if (node.Attributes["applyWidthHeightFormats"] != null)
			{
				ct_PivotTableDefinition.applyWidthHeightFormats = XmlHelper.ReadBool(node.Attributes["applyWidthHeightFormats"]);
			}
			ct_PivotTableDefinition.dataCaption = XmlHelper.ReadString(node.Attributes["dataCaption"]);
			ct_PivotTableDefinition.grandTotalCaption = XmlHelper.ReadString(node.Attributes["grandTotalCaption"]);
			ct_PivotTableDefinition.errorCaption = XmlHelper.ReadString(node.Attributes["errorCaption"]);
			if (node.Attributes["showError"] != null)
			{
				ct_PivotTableDefinition.showError = XmlHelper.ReadBool(node.Attributes["showError"]);
			}
			ct_PivotTableDefinition.missingCaption = XmlHelper.ReadString(node.Attributes["missingCaption"]);
			if (node.Attributes["showMissing"] != null)
			{
				ct_PivotTableDefinition.showMissing = XmlHelper.ReadBool(node.Attributes["showMissing"]);
			}
			ct_PivotTableDefinition.pageStyle = XmlHelper.ReadString(node.Attributes["pageStyle"]);
			ct_PivotTableDefinition.pivotTableStyle = XmlHelper.ReadString(node.Attributes["pivotTableStyle"]);
			ct_PivotTableDefinition.vacatedStyle = XmlHelper.ReadString(node.Attributes["vacatedStyle"]);
			ct_PivotTableDefinition.tag = XmlHelper.ReadString(node.Attributes["tag"]);
			if (node.Attributes["updatedVersion"] != null)
			{
				ct_PivotTableDefinition.updatedVersion = XmlHelper.ReadByte(node.Attributes["updatedVersion"]);
			}
			if (node.Attributes["minRefreshableVersion"] != null)
			{
				ct_PivotTableDefinition.minRefreshableVersion = XmlHelper.ReadByte(node.Attributes["minRefreshableVersion"]);
			}
			if (node.Attributes["asteriskTotals"] != null)
			{
				ct_PivotTableDefinition.asteriskTotals = XmlHelper.ReadBool(node.Attributes["asteriskTotals"]);
			}
			if (node.Attributes["showItems"] != null)
			{
				ct_PivotTableDefinition.showItems = XmlHelper.ReadBool(node.Attributes["showItems"]);
			}
			if (node.Attributes["editData"] != null)
			{
				ct_PivotTableDefinition.editData = XmlHelper.ReadBool(node.Attributes["editData"]);
			}
			if (node.Attributes["disableFieldList"] != null)
			{
				ct_PivotTableDefinition.disableFieldList = XmlHelper.ReadBool(node.Attributes["disableFieldList"]);
			}
			if (node.Attributes["showCalcMbrs"] != null)
			{
				ct_PivotTableDefinition.showCalcMbrs = XmlHelper.ReadBool(node.Attributes["showCalcMbrs"]);
			}
			if (node.Attributes["visualTotals"] != null)
			{
				ct_PivotTableDefinition.visualTotals = XmlHelper.ReadBool(node.Attributes["visualTotals"]);
			}
			if (node.Attributes["showMultipleLabel"] != null)
			{
				ct_PivotTableDefinition.showMultipleLabel = XmlHelper.ReadBool(node.Attributes["showMultipleLabel"]);
			}
			if (node.Attributes["showDataDropDown"] != null)
			{
				ct_PivotTableDefinition.showDataDropDown = XmlHelper.ReadBool(node.Attributes["showDataDropDown"]);
			}
			if (node.Attributes["showDrill"] != null)
			{
				ct_PivotTableDefinition.showDrill = XmlHelper.ReadBool(node.Attributes["showDrill"]);
			}
			if (node.Attributes["printDrill"] != null)
			{
				ct_PivotTableDefinition.printDrill = XmlHelper.ReadBool(node.Attributes["printDrill"]);
			}
			if (node.Attributes["showMemberPropertyTips"] != null)
			{
				ct_PivotTableDefinition.showMemberPropertyTips = XmlHelper.ReadBool(node.Attributes["showMemberPropertyTips"]);
			}
			if (node.Attributes["showDataTips"] != null)
			{
				ct_PivotTableDefinition.showDataTips = XmlHelper.ReadBool(node.Attributes["showDataTips"]);
			}
			if (node.Attributes["enableWizard"] != null)
			{
				ct_PivotTableDefinition.enableWizard = XmlHelper.ReadBool(node.Attributes["enableWizard"]);
			}
			if (node.Attributes["enableDrill"] != null)
			{
				ct_PivotTableDefinition.enableDrill = XmlHelper.ReadBool(node.Attributes["enableDrill"]);
			}
			if (node.Attributes["enableFieldProperties"] != null)
			{
				ct_PivotTableDefinition.enableFieldProperties = XmlHelper.ReadBool(node.Attributes["enableFieldProperties"]);
			}
			if (node.Attributes["preserveFormatting"] != null)
			{
				ct_PivotTableDefinition.preserveFormatting = XmlHelper.ReadBool(node.Attributes["preserveFormatting"]);
			}
			if (node.Attributes["useAutoFormatting"] != null)
			{
				ct_PivotTableDefinition.useAutoFormatting = XmlHelper.ReadBool(node.Attributes["useAutoFormatting"]);
			}
			if (node.Attributes["pageWrap"] != null)
			{
				ct_PivotTableDefinition.pageWrap = XmlHelper.ReadUInt(node.Attributes["pageWrap"]);
			}
			if (node.Attributes["pageOverThenDown"] != null)
			{
				ct_PivotTableDefinition.pageOverThenDown = XmlHelper.ReadBool(node.Attributes["pageOverThenDown"]);
			}
			if (node.Attributes["subtotalHiddenItems"] != null)
			{
				ct_PivotTableDefinition.subtotalHiddenItems = XmlHelper.ReadBool(node.Attributes["subtotalHiddenItems"]);
			}
			if (node.Attributes["rowGrandTotals"] != null)
			{
				ct_PivotTableDefinition.rowGrandTotals = XmlHelper.ReadBool(node.Attributes["rowGrandTotals"]);
			}
			if (node.Attributes["colGrandTotals"] != null)
			{
				ct_PivotTableDefinition.colGrandTotals = XmlHelper.ReadBool(node.Attributes["colGrandTotals"]);
			}
			if (node.Attributes["fieldPrintTitles"] != null)
			{
				ct_PivotTableDefinition.fieldPrintTitles = XmlHelper.ReadBool(node.Attributes["fieldPrintTitles"]);
			}
			if (node.Attributes["itemPrintTitles"] != null)
			{
				ct_PivotTableDefinition.itemPrintTitles = XmlHelper.ReadBool(node.Attributes["itemPrintTitles"]);
			}
			if (node.Attributes["mergeItem"] != null)
			{
				ct_PivotTableDefinition.mergeItem = XmlHelper.ReadBool(node.Attributes["mergeItem"]);
			}
			if (node.Attributes["showDropZones"] != null)
			{
				ct_PivotTableDefinition.showDropZones = XmlHelper.ReadBool(node.Attributes["showDropZones"]);
			}
			if (node.Attributes["createdVersion"] != null)
			{
				ct_PivotTableDefinition.createdVersion = XmlHelper.ReadByte(node.Attributes["createdVersion"]);
			}
			if (node.Attributes["indent"] != null)
			{
				ct_PivotTableDefinition.indent = XmlHelper.ReadUInt(node.Attributes["indent"]);
			}
			if (node.Attributes["showEmptyRow"] != null)
			{
				ct_PivotTableDefinition.showEmptyRow = XmlHelper.ReadBool(node.Attributes["showEmptyRow"]);
			}
			if (node.Attributes["showEmptyCol"] != null)
			{
				ct_PivotTableDefinition.showEmptyCol = XmlHelper.ReadBool(node.Attributes["showEmptyCol"]);
			}
			if (node.Attributes["showHeaders"] != null)
			{
				ct_PivotTableDefinition.showHeaders = XmlHelper.ReadBool(node.Attributes["showHeaders"]);
			}
			if (node.Attributes["compact"] != null)
			{
				ct_PivotTableDefinition.compact = XmlHelper.ReadBool(node.Attributes["compact"]);
			}
			if (node.Attributes["outline"] != null)
			{
				ct_PivotTableDefinition.outline = XmlHelper.ReadBool(node.Attributes["outline"]);
			}
			if (node.Attributes["outlineData"] != null)
			{
				ct_PivotTableDefinition.outlineData = XmlHelper.ReadBool(node.Attributes["outlineData"]);
			}
			if (node.Attributes["compactData"] != null)
			{
				ct_PivotTableDefinition.compactData = XmlHelper.ReadBool(node.Attributes["compactData"]);
			}
			if (node.Attributes["published"] != null)
			{
				ct_PivotTableDefinition.published = XmlHelper.ReadBool(node.Attributes["published"]);
			}
			if (node.Attributes["gridDropZones"] != null)
			{
				ct_PivotTableDefinition.gridDropZones = XmlHelper.ReadBool(node.Attributes["gridDropZones"]);
			}
			if (node.Attributes["immersive"] != null)
			{
				ct_PivotTableDefinition.immersive = XmlHelper.ReadBool(node.Attributes["immersive"]);
			}
			if (node.Attributes["multipleFieldFilters"] != null)
			{
				ct_PivotTableDefinition.multipleFieldFilters = XmlHelper.ReadBool(node.Attributes["multipleFieldFilters"]);
			}
			if (node.Attributes["chartFormat"] != null)
			{
				ct_PivotTableDefinition.chartFormat = XmlHelper.ReadUInt(node.Attributes["chartFormat"]);
			}
			ct_PivotTableDefinition.rowHeaderCaption = XmlHelper.ReadString(node.Attributes["rowHeaderCaption"]);
			ct_PivotTableDefinition.colHeaderCaption = XmlHelper.ReadString(node.Attributes["colHeaderCaption"]);
			if (node.Attributes["fieldListSortAscending"] != null)
			{
				ct_PivotTableDefinition.fieldListSortAscending = XmlHelper.ReadBool(node.Attributes["fieldListSortAscending"]);
			}
			if (node.Attributes["mdxSubqueries"] != null)
			{
				ct_PivotTableDefinition.mdxSubqueries = XmlHelper.ReadBool(node.Attributes["mdxSubqueries"]);
			}
			if (node.Attributes["customListSort"] != null)
			{
				ct_PivotTableDefinition.customListSort = XmlHelper.ReadBool(node.Attributes["customListSort"]);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "location")
				{
					ct_PivotTableDefinition.location = CT_Location.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pivotFields")
				{
					ct_PivotTableDefinition.pivotFields = CT_PivotFields.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rowFields")
				{
					ct_PivotTableDefinition.rowFields = CT_RowFields.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rowItems")
				{
					ct_PivotTableDefinition.rowItems = CT_rowItems.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "colFields")
				{
					ct_PivotTableDefinition.colFields = CT_ColFields.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "colItems")
				{
					ct_PivotTableDefinition.colItems = CT_colItems.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pageFields")
				{
					ct_PivotTableDefinition.pageFields = CT_PageFields.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dataFields")
				{
					ct_PivotTableDefinition.dataFields = CT_DataFields.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "formats")
				{
					ct_PivotTableDefinition.formats = CT_Formats.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "conditionalFormats")
				{
					ct_PivotTableDefinition.conditionalFormats = CT_ConditionalFormats.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "chartFormats")
				{
					ct_PivotTableDefinition.chartFormats = CT_ChartFormats.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pivotHierarchies")
				{
					ct_PivotTableDefinition.pivotHierarchies = CT_PivotHierarchies.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pivotTableStyleInfo")
				{
					ct_PivotTableDefinition.pivotTableStyleInfo = CT_PivotTableStyle.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "filters")
				{
					ct_PivotTableDefinition.filters = CT_PivotFilters.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rowHierarchiesUsage")
				{
					ct_PivotTableDefinition.rowHierarchiesUsage = CT_RowHierarchiesUsage.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "colHierarchiesUsage")
				{
					ct_PivotTableDefinition.colHierarchiesUsage = CT_ColHierarchiesUsage.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_PivotTableDefinition.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_PivotTableDefinition;
		}

		// Token: 0x0600159E RID: 5534 RVA: 0x00034900 File Offset: 0x00032B00
		internal void Write(StreamWriter sw)
		{
			sw.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
			sw.Write("<pivotTableDefinition xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" ");
			sw.Write("xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" ");
			sw.Write("xmlns:s=\"http://schemas.openxmlformats.org/officeDocument/2006/sharedTypes\" ");
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "cacheId", this.cacheId);
			XmlHelper.WriteAttribute(sw, "dataOnRows", this.dataOnRows);
			XmlHelper.WriteAttribute(sw, "dataPosition", this.dataPosition);
			XmlHelper.WriteAttribute(sw, "autoFormatId", this.autoFormatId);
			XmlHelper.WriteAttribute(sw, "applyNumberFormats", this.applyNumberFormats);
			XmlHelper.WriteAttribute(sw, "applyBorderFormats", this.applyBorderFormats);
			XmlHelper.WriteAttribute(sw, "applyFontFormats", this.applyFontFormats);
			XmlHelper.WriteAttribute(sw, "applyPatternFormats", this.applyPatternFormats);
			XmlHelper.WriteAttribute(sw, "applyAlignmentFormats", this.applyAlignmentFormats);
			XmlHelper.WriteAttribute(sw, "applyWidthHeightFormats", this.applyWidthHeightFormats);
			XmlHelper.WriteAttribute(sw, "dataCaption", this.dataCaption);
			XmlHelper.WriteAttribute(sw, "grandTotalCaption", this.grandTotalCaption);
			XmlHelper.WriteAttribute(sw, "errorCaption", this.errorCaption);
			XmlHelper.WriteAttribute(sw, "showError", this.showError);
			XmlHelper.WriteAttribute(sw, "missingCaption", this.missingCaption);
			XmlHelper.WriteAttribute(sw, "showMissing", this.showMissing);
			XmlHelper.WriteAttribute(sw, "pageStyle", this.pageStyle);
			XmlHelper.WriteAttribute(sw, "pivotTableStyle", this.pivotTableStyle);
			XmlHelper.WriteAttribute(sw, "vacatedStyle", this.vacatedStyle);
			XmlHelper.WriteAttribute(sw, "tag", this.tag);
			XmlHelper.WriteAttribute(sw, "updatedVersion", (int)this.updatedVersion);
			XmlHelper.WriteAttribute(sw, "minRefreshableVersion", (int)this.minRefreshableVersion);
			XmlHelper.WriteAttribute(sw, "asteriskTotals", this.asteriskTotals);
			XmlHelper.WriteAttribute(sw, "showItems", this.showItems);
			XmlHelper.WriteAttribute(sw, "editData", this.editData);
			XmlHelper.WriteAttribute(sw, "disableFieldList", this.disableFieldList);
			XmlHelper.WriteAttribute(sw, "showCalcMbrs", this.showCalcMbrs);
			XmlHelper.WriteAttribute(sw, "visualTotals", this.visualTotals);
			XmlHelper.WriteAttribute(sw, "showMultipleLabel", this.showMultipleLabel);
			XmlHelper.WriteAttribute(sw, "showDataDropDown", this.showDataDropDown);
			XmlHelper.WriteAttribute(sw, "showDrill", this.showDrill);
			XmlHelper.WriteAttribute(sw, "printDrill", this.printDrill);
			XmlHelper.WriteAttribute(sw, "showMemberPropertyTips", this.showMemberPropertyTips);
			XmlHelper.WriteAttribute(sw, "showDataTips", this.showDataTips);
			XmlHelper.WriteAttribute(sw, "enableWizard", this.enableWizard);
			XmlHelper.WriteAttribute(sw, "enableDrill", this.enableDrill);
			XmlHelper.WriteAttribute(sw, "enableFieldProperties", this.enableFieldProperties);
			XmlHelper.WriteAttribute(sw, "preserveFormatting", this.preserveFormatting);
			XmlHelper.WriteAttribute(sw, "useAutoFormatting", this.useAutoFormatting);
			XmlHelper.WriteAttribute(sw, "pageWrap", this.pageWrap);
			XmlHelper.WriteAttribute(sw, "pageOverThenDown", this.pageOverThenDown);
			XmlHelper.WriteAttribute(sw, "subtotalHiddenItems", this.subtotalHiddenItems);
			XmlHelper.WriteAttribute(sw, "rowGrandTotals", this.rowGrandTotals);
			XmlHelper.WriteAttribute(sw, "colGrandTotals", this.colGrandTotals);
			XmlHelper.WriteAttribute(sw, "fieldPrintTitles", this.fieldPrintTitles);
			XmlHelper.WriteAttribute(sw, "itemPrintTitles", this.itemPrintTitles);
			XmlHelper.WriteAttribute(sw, "mergeItem", this.mergeItem);
			XmlHelper.WriteAttribute(sw, "showDropZones", this.showDropZones);
			XmlHelper.WriteAttribute(sw, "createdVersion", (int)this.createdVersion);
			XmlHelper.WriteAttribute(sw, "indent", this.indent);
			XmlHelper.WriteAttribute(sw, "showEmptyRow", this.showEmptyRow);
			XmlHelper.WriteAttribute(sw, "showEmptyCol", this.showEmptyCol);
			XmlHelper.WriteAttribute(sw, "showHeaders", this.showHeaders);
			XmlHelper.WriteAttribute(sw, "compact", this.compact);
			XmlHelper.WriteAttribute(sw, "outline", this.outline);
			XmlHelper.WriteAttribute(sw, "outlineData", this.outlineData);
			XmlHelper.WriteAttribute(sw, "compactData", this.compactData);
			XmlHelper.WriteAttribute(sw, "published", this.published);
			XmlHelper.WriteAttribute(sw, "gridDropZones", this.gridDropZones);
			XmlHelper.WriteAttribute(sw, "immersive", this.immersive);
			XmlHelper.WriteAttribute(sw, "multipleFieldFilters", this.multipleFieldFilters);
			XmlHelper.WriteAttribute(sw, "chartFormat", this.chartFormat);
			XmlHelper.WriteAttribute(sw, "rowHeaderCaption", this.rowHeaderCaption);
			XmlHelper.WriteAttribute(sw, "colHeaderCaption", this.colHeaderCaption);
			XmlHelper.WriteAttribute(sw, "fieldListSortAscending", this.fieldListSortAscending);
			XmlHelper.WriteAttribute(sw, "mdxSubqueries", this.mdxSubqueries);
			XmlHelper.WriteAttribute(sw, "customListSort", this.customListSort);
			sw.Write(">");
			if (this.location != null)
			{
				this.location.Write(sw, "location");
			}
			if (this.pivotFields != null)
			{
				this.pivotFields.Write(sw, "pivotFields");
			}
			if (this.rowFields != null)
			{
				this.rowFields.Write(sw, "rowFields");
			}
			if (this.rowItems != null)
			{
				this.rowItems.Write(sw, "rowItems");
			}
			if (this.colFields != null)
			{
				this.colFields.Write(sw, "colFields");
			}
			if (this.colItems != null)
			{
				this.colItems.Write(sw, "colItems");
			}
			if (this.pageFields != null)
			{
				this.pageFields.Write(sw, "pageFields");
			}
			if (this.dataFields != null)
			{
				this.dataFields.Write(sw, "dataFields");
			}
			if (this.formats != null)
			{
				this.formats.Write(sw, "formats");
			}
			if (this.conditionalFormats != null)
			{
				this.conditionalFormats.Write(sw, "conditionalFormats");
			}
			if (this.chartFormats != null)
			{
				this.chartFormats.Write(sw, "chartFormats");
			}
			if (this.pivotHierarchies != null)
			{
				this.pivotHierarchies.Write(sw, "pivotHierarchies");
			}
			if (this.pivotTableStyleInfo != null)
			{
				this.pivotTableStyleInfo.Write(sw, "pivotTableStyleInfo");
			}
			if (this.filters != null)
			{
				this.filters.Write(sw, "filters");
			}
			if (this.rowHierarchiesUsage != null)
			{
				this.rowHierarchiesUsage.Write(sw, "rowHierarchiesUsage");
			}
			if (this.colHierarchiesUsage != null)
			{
				this.colHierarchiesUsage.Write(sw, "colHierarchiesUsage");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</pivotTableDefinition>", new object[0]));
		}

		// Token: 0x0600159F RID: 5535 RVA: 0x00034F88 File Offset: 0x00033188
		public void Save(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				this.Write(streamWriter);
			}
		}

		// Token: 0x060015A0 RID: 5536 RVA: 0x00034FC0 File Offset: 0x000331C0
		public CT_PivotTableDefinition()
		{
			this.dataOnRowsField = false;
			this.showErrorField = false;
			this.showMissingField = true;
			this.updatedVersionField = 0;
			this.minRefreshableVersionField = 0;
			this.asteriskTotalsField = false;
			this.showItemsField = true;
			this.editDataField = false;
			this.disableFieldListField = false;
			this.showCalcMbrsField = true;
			this.visualTotalsField = true;
			this.showMultipleLabelField = true;
			this.showDataDropDownField = true;
			this.showDrillField = true;
			this.printDrillField = false;
			this.showMemberPropertyTipsField = true;
			this.showDataTipsField = true;
			this.enableWizardField = true;
			this.enableDrillField = true;
			this.enableFieldPropertiesField = true;
			this.preserveFormattingField = true;
			this.useAutoFormattingField = false;
			this.pageWrapField = 0U;
			this.pageOverThenDownField = false;
			this.subtotalHiddenItemsField = false;
			this.rowGrandTotalsField = true;
			this.colGrandTotalsField = true;
			this.fieldPrintTitlesField = false;
			this.itemPrintTitlesField = false;
			this.mergeItemField = false;
			this.showDropZonesField = true;
			this.createdVersionField = 0;
			this.indentField = 1U;
			this.showEmptyRowField = false;
			this.showEmptyColField = false;
			this.showHeadersField = true;
			this.compactField = true;
			this.outlineField = false;
			this.outlineDataField = false;
			this.compactDataField = true;
			this.publishedField = false;
			this.gridDropZonesField = false;
			this.immersiveField = true;
			this.multipleFieldFiltersField = true;
			this.chartFormatField = 0U;
			this.fieldListSortAscendingField = false;
			this.mdxSubqueriesField = false;
			this.customListSortField = true;
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x060015A1 RID: 5537 RVA: 0x00035123 File Offset: 0x00033323
		// (set) Token: 0x060015A2 RID: 5538 RVA: 0x0003512B File Offset: 0x0003332B
		[XmlElement(Order = 0)]
		public CT_Location location
		{
			get
			{
				return this.locationField;
			}
			set
			{
				this.locationField = value;
			}
		}

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x060015A3 RID: 5539 RVA: 0x00035134 File Offset: 0x00033334
		// (set) Token: 0x060015A4 RID: 5540 RVA: 0x0003513C File Offset: 0x0003333C
		[XmlElement(Order = 1)]
		public CT_PivotFields pivotFields
		{
			get
			{
				return this.pivotFieldsField;
			}
			set
			{
				this.pivotFieldsField = value;
			}
		}

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x060015A5 RID: 5541 RVA: 0x00035145 File Offset: 0x00033345
		// (set) Token: 0x060015A6 RID: 5542 RVA: 0x0003514D File Offset: 0x0003334D
		[XmlElement(Order = 2)]
		public CT_RowFields rowFields
		{
			get
			{
				return this.rowFieldsField;
			}
			set
			{
				this.rowFieldsField = value;
			}
		}

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x060015A7 RID: 5543 RVA: 0x00035156 File Offset: 0x00033356
		// (set) Token: 0x060015A8 RID: 5544 RVA: 0x0003515E File Offset: 0x0003335E
		[XmlElement(Order = 3)]
		public CT_rowItems rowItems
		{
			get
			{
				return this.rowItemsField;
			}
			set
			{
				this.rowItemsField = value;
			}
		}

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x060015A9 RID: 5545 RVA: 0x00035167 File Offset: 0x00033367
		// (set) Token: 0x060015AA RID: 5546 RVA: 0x0003516F File Offset: 0x0003336F
		[XmlElement(Order = 4)]
		public CT_ColFields colFields
		{
			get
			{
				return this.colFieldsField;
			}
			set
			{
				this.colFieldsField = value;
			}
		}

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x060015AB RID: 5547 RVA: 0x00035178 File Offset: 0x00033378
		// (set) Token: 0x060015AC RID: 5548 RVA: 0x00035180 File Offset: 0x00033380
		[XmlElement(Order = 5)]
		public CT_colItems colItems
		{
			get
			{
				return this.colItemsField;
			}
			set
			{
				this.colItemsField = value;
			}
		}

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x060015AD RID: 5549 RVA: 0x00035189 File Offset: 0x00033389
		// (set) Token: 0x060015AE RID: 5550 RVA: 0x00035191 File Offset: 0x00033391
		[XmlElement(Order = 6)]
		public CT_PageFields pageFields
		{
			get
			{
				return this.pageFieldsField;
			}
			set
			{
				this.pageFieldsField = value;
			}
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x060015AF RID: 5551 RVA: 0x0003519A File Offset: 0x0003339A
		// (set) Token: 0x060015B0 RID: 5552 RVA: 0x000351A2 File Offset: 0x000333A2
		[XmlElement(Order = 7)]
		public CT_DataFields dataFields
		{
			get
			{
				return this.dataFieldsField;
			}
			set
			{
				this.dataFieldsField = value;
			}
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x060015B1 RID: 5553 RVA: 0x000351AB File Offset: 0x000333AB
		// (set) Token: 0x060015B2 RID: 5554 RVA: 0x000351B3 File Offset: 0x000333B3
		[XmlElement(Order = 8)]
		public CT_Formats formats
		{
			get
			{
				return this.formatsField;
			}
			set
			{
				this.formatsField = value;
			}
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x060015B3 RID: 5555 RVA: 0x000351BC File Offset: 0x000333BC
		// (set) Token: 0x060015B4 RID: 5556 RVA: 0x000351C4 File Offset: 0x000333C4
		[XmlElement(Order = 9)]
		public CT_ConditionalFormats conditionalFormats
		{
			get
			{
				return this.conditionalFormatsField;
			}
			set
			{
				this.conditionalFormatsField = value;
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x060015B5 RID: 5557 RVA: 0x000351CD File Offset: 0x000333CD
		// (set) Token: 0x060015B6 RID: 5558 RVA: 0x000351D5 File Offset: 0x000333D5
		[XmlElement(Order = 10)]
		public CT_ChartFormats chartFormats
		{
			get
			{
				return this.chartFormatsField;
			}
			set
			{
				this.chartFormatsField = value;
			}
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x060015B7 RID: 5559 RVA: 0x000351DE File Offset: 0x000333DE
		// (set) Token: 0x060015B8 RID: 5560 RVA: 0x000351E6 File Offset: 0x000333E6
		[XmlElement(Order = 11)]
		public CT_PivotHierarchies pivotHierarchies
		{
			get
			{
				return this.pivotHierarchiesField;
			}
			set
			{
				this.pivotHierarchiesField = value;
			}
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x060015B9 RID: 5561 RVA: 0x000351EF File Offset: 0x000333EF
		// (set) Token: 0x060015BA RID: 5562 RVA: 0x000351F7 File Offset: 0x000333F7
		[XmlElement(Order = 12)]
		public CT_PivotTableStyle pivotTableStyleInfo
		{
			get
			{
				return this.pivotTableStyleInfoField;
			}
			set
			{
				this.pivotTableStyleInfoField = value;
			}
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x060015BB RID: 5563 RVA: 0x00035200 File Offset: 0x00033400
		// (set) Token: 0x060015BC RID: 5564 RVA: 0x00035208 File Offset: 0x00033408
		[XmlElement(Order = 13)]
		public CT_PivotFilters filters
		{
			get
			{
				return this.filtersField;
			}
			set
			{
				this.filtersField = value;
			}
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x060015BD RID: 5565 RVA: 0x00035211 File Offset: 0x00033411
		// (set) Token: 0x060015BE RID: 5566 RVA: 0x00035219 File Offset: 0x00033419
		[XmlElement(Order = 14)]
		public CT_RowHierarchiesUsage rowHierarchiesUsage
		{
			get
			{
				return this.rowHierarchiesUsageField;
			}
			set
			{
				this.rowHierarchiesUsageField = value;
			}
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x060015BF RID: 5567 RVA: 0x00035222 File Offset: 0x00033422
		// (set) Token: 0x060015C0 RID: 5568 RVA: 0x0003522A File Offset: 0x0003342A
		[XmlElement(Order = 15)]
		public CT_ColHierarchiesUsage colHierarchiesUsage
		{
			get
			{
				return this.colHierarchiesUsageField;
			}
			set
			{
				this.colHierarchiesUsageField = value;
			}
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x060015C1 RID: 5569 RVA: 0x00035233 File Offset: 0x00033433
		// (set) Token: 0x060015C2 RID: 5570 RVA: 0x0003523B File Offset: 0x0003343B
		[XmlElement(Order = 16)]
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

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x060015C3 RID: 5571 RVA: 0x00035244 File Offset: 0x00033444
		// (set) Token: 0x060015C4 RID: 5572 RVA: 0x0003524C File Offset: 0x0003344C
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

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x060015C5 RID: 5573 RVA: 0x00035255 File Offset: 0x00033455
		// (set) Token: 0x060015C6 RID: 5574 RVA: 0x0003525D File Offset: 0x0003345D
		[XmlAttribute]
		public uint cacheId
		{
			get
			{
				return this.cacheIdField;
			}
			set
			{
				this.cacheIdField = value;
			}
		}

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x060015C7 RID: 5575 RVA: 0x00035266 File Offset: 0x00033466
		// (set) Token: 0x060015C8 RID: 5576 RVA: 0x0003526E File Offset: 0x0003346E
		[DefaultValue(false)]
		[XmlAttribute]
		public bool dataOnRows
		{
			get
			{
				return this.dataOnRowsField;
			}
			set
			{
				this.dataOnRowsField = value;
			}
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x060015C9 RID: 5577 RVA: 0x00035277 File Offset: 0x00033477
		// (set) Token: 0x060015CA RID: 5578 RVA: 0x0003527F File Offset: 0x0003347F
		[XmlAttribute]
		public uint dataPosition
		{
			get
			{
				return this.dataPositionField;
			}
			set
			{
				this.dataPositionField = value;
			}
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x060015CB RID: 5579 RVA: 0x00035288 File Offset: 0x00033488
		// (set) Token: 0x060015CC RID: 5580 RVA: 0x00035290 File Offset: 0x00033490
		[XmlIgnore]
		public bool dataPositionSpecified
		{
			get
			{
				return this.dataPositionFieldSpecified;
			}
			set
			{
				this.dataPositionFieldSpecified = value;
			}
		}

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x060015CD RID: 5581 RVA: 0x00035299 File Offset: 0x00033499
		// (set) Token: 0x060015CE RID: 5582 RVA: 0x000352A1 File Offset: 0x000334A1
		[XmlAttribute]
		public uint autoFormatId
		{
			get
			{
				return this.autoFormatIdField;
			}
			set
			{
				this.autoFormatIdField = value;
			}
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x060015CF RID: 5583 RVA: 0x000352AA File Offset: 0x000334AA
		// (set) Token: 0x060015D0 RID: 5584 RVA: 0x000352B2 File Offset: 0x000334B2
		[XmlIgnore]
		public bool autoFormatIdSpecified
		{
			get
			{
				return this.autoFormatIdFieldSpecified;
			}
			set
			{
				this.autoFormatIdFieldSpecified = value;
			}
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x060015D1 RID: 5585 RVA: 0x000352BB File Offset: 0x000334BB
		// (set) Token: 0x060015D2 RID: 5586 RVA: 0x000352C3 File Offset: 0x000334C3
		[XmlAttribute]
		public bool applyNumberFormats
		{
			get
			{
				return this.applyNumberFormatsField;
			}
			set
			{
				this.applyNumberFormatsField = value;
			}
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x060015D3 RID: 5587 RVA: 0x000352CC File Offset: 0x000334CC
		// (set) Token: 0x060015D4 RID: 5588 RVA: 0x000352D4 File Offset: 0x000334D4
		[XmlIgnore]
		public bool applyNumberFormatsSpecified
		{
			get
			{
				return this.applyNumberFormatsFieldSpecified;
			}
			set
			{
				this.applyNumberFormatsFieldSpecified = value;
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x060015D5 RID: 5589 RVA: 0x000352DD File Offset: 0x000334DD
		// (set) Token: 0x060015D6 RID: 5590 RVA: 0x000352E5 File Offset: 0x000334E5
		[XmlAttribute]
		public bool applyBorderFormats
		{
			get
			{
				return this.applyBorderFormatsField;
			}
			set
			{
				this.applyBorderFormatsField = value;
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x060015D7 RID: 5591 RVA: 0x000352EE File Offset: 0x000334EE
		// (set) Token: 0x060015D8 RID: 5592 RVA: 0x000352F6 File Offset: 0x000334F6
		[XmlIgnore]
		public bool applyBorderFormatsSpecified
		{
			get
			{
				return this.applyBorderFormatsFieldSpecified;
			}
			set
			{
				this.applyBorderFormatsFieldSpecified = value;
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x060015D9 RID: 5593 RVA: 0x000352FF File Offset: 0x000334FF
		// (set) Token: 0x060015DA RID: 5594 RVA: 0x00035307 File Offset: 0x00033507
		[XmlAttribute]
		public bool applyFontFormats
		{
			get
			{
				return this.applyFontFormatsField;
			}
			set
			{
				this.applyFontFormatsField = value;
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x060015DB RID: 5595 RVA: 0x00035310 File Offset: 0x00033510
		// (set) Token: 0x060015DC RID: 5596 RVA: 0x00035318 File Offset: 0x00033518
		[XmlIgnore]
		public bool applyFontFormatsSpecified
		{
			get
			{
				return this.applyFontFormatsFieldSpecified;
			}
			set
			{
				this.applyFontFormatsFieldSpecified = value;
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x060015DD RID: 5597 RVA: 0x00035321 File Offset: 0x00033521
		// (set) Token: 0x060015DE RID: 5598 RVA: 0x00035329 File Offset: 0x00033529
		[XmlAttribute]
		public bool applyPatternFormats
		{
			get
			{
				return this.applyPatternFormatsField;
			}
			set
			{
				this.applyPatternFormatsField = value;
			}
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x060015DF RID: 5599 RVA: 0x00035332 File Offset: 0x00033532
		// (set) Token: 0x060015E0 RID: 5600 RVA: 0x0003533A File Offset: 0x0003353A
		[XmlIgnore]
		public bool applyPatternFormatsSpecified
		{
			get
			{
				return this.applyPatternFormatsFieldSpecified;
			}
			set
			{
				this.applyPatternFormatsFieldSpecified = value;
			}
		}

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x060015E1 RID: 5601 RVA: 0x00035343 File Offset: 0x00033543
		// (set) Token: 0x060015E2 RID: 5602 RVA: 0x0003534B File Offset: 0x0003354B
		[XmlAttribute]
		public bool applyAlignmentFormats
		{
			get
			{
				return this.applyAlignmentFormatsField;
			}
			set
			{
				this.applyAlignmentFormatsField = value;
			}
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x060015E3 RID: 5603 RVA: 0x00035354 File Offset: 0x00033554
		// (set) Token: 0x060015E4 RID: 5604 RVA: 0x0003535C File Offset: 0x0003355C
		[XmlIgnore]
		public bool applyAlignmentFormatsSpecified
		{
			get
			{
				return this.applyAlignmentFormatsFieldSpecified;
			}
			set
			{
				this.applyAlignmentFormatsFieldSpecified = value;
			}
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x060015E5 RID: 5605 RVA: 0x00035365 File Offset: 0x00033565
		// (set) Token: 0x060015E6 RID: 5606 RVA: 0x0003536D File Offset: 0x0003356D
		[XmlAttribute]
		public bool applyWidthHeightFormats
		{
			get
			{
				return this.applyWidthHeightFormatsField;
			}
			set
			{
				this.applyWidthHeightFormatsField = value;
			}
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x060015E7 RID: 5607 RVA: 0x00035376 File Offset: 0x00033576
		// (set) Token: 0x060015E8 RID: 5608 RVA: 0x0003537E File Offset: 0x0003357E
		[XmlIgnore]
		public bool applyWidthHeightFormatsSpecified
		{
			get
			{
				return this.applyWidthHeightFormatsFieldSpecified;
			}
			set
			{
				this.applyWidthHeightFormatsFieldSpecified = value;
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x060015E9 RID: 5609 RVA: 0x00035387 File Offset: 0x00033587
		// (set) Token: 0x060015EA RID: 5610 RVA: 0x0003538F File Offset: 0x0003358F
		[XmlAttribute]
		public string dataCaption
		{
			get
			{
				return this.dataCaptionField;
			}
			set
			{
				this.dataCaptionField = value;
			}
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x060015EB RID: 5611 RVA: 0x00035398 File Offset: 0x00033598
		// (set) Token: 0x060015EC RID: 5612 RVA: 0x000353A0 File Offset: 0x000335A0
		[XmlAttribute]
		public string grandTotalCaption
		{
			get
			{
				return this.grandTotalCaptionField;
			}
			set
			{
				this.grandTotalCaptionField = value;
			}
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x060015ED RID: 5613 RVA: 0x000353A9 File Offset: 0x000335A9
		// (set) Token: 0x060015EE RID: 5614 RVA: 0x000353B1 File Offset: 0x000335B1
		[XmlAttribute]
		public string errorCaption
		{
			get
			{
				return this.errorCaptionField;
			}
			set
			{
				this.errorCaptionField = value;
			}
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x060015EF RID: 5615 RVA: 0x000353BA File Offset: 0x000335BA
		// (set) Token: 0x060015F0 RID: 5616 RVA: 0x000353C2 File Offset: 0x000335C2
		[DefaultValue(false)]
		[XmlAttribute]
		public bool showError
		{
			get
			{
				return this.showErrorField;
			}
			set
			{
				this.showErrorField = value;
			}
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x060015F1 RID: 5617 RVA: 0x000353CB File Offset: 0x000335CB
		// (set) Token: 0x060015F2 RID: 5618 RVA: 0x000353D3 File Offset: 0x000335D3
		[XmlAttribute]
		public string missingCaption
		{
			get
			{
				return this.missingCaptionField;
			}
			set
			{
				this.missingCaptionField = value;
			}
		}

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x060015F3 RID: 5619 RVA: 0x000353DC File Offset: 0x000335DC
		// (set) Token: 0x060015F4 RID: 5620 RVA: 0x000353E4 File Offset: 0x000335E4
		[XmlAttribute]
		[DefaultValue(true)]
		public bool showMissing
		{
			get
			{
				return this.showMissingField;
			}
			set
			{
				this.showMissingField = value;
			}
		}

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x060015F5 RID: 5621 RVA: 0x000353ED File Offset: 0x000335ED
		// (set) Token: 0x060015F6 RID: 5622 RVA: 0x000353F5 File Offset: 0x000335F5
		[XmlAttribute]
		public string pageStyle
		{
			get
			{
				return this.pageStyleField;
			}
			set
			{
				this.pageStyleField = value;
			}
		}

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x060015F7 RID: 5623 RVA: 0x000353FE File Offset: 0x000335FE
		// (set) Token: 0x060015F8 RID: 5624 RVA: 0x00035406 File Offset: 0x00033606
		[XmlAttribute]
		public string pivotTableStyle
		{
			get
			{
				return this.pivotTableStyleField;
			}
			set
			{
				this.pivotTableStyleField = value;
			}
		}

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x060015F9 RID: 5625 RVA: 0x0003540F File Offset: 0x0003360F
		// (set) Token: 0x060015FA RID: 5626 RVA: 0x00035417 File Offset: 0x00033617
		[XmlAttribute]
		public string vacatedStyle
		{
			get
			{
				return this.vacatedStyleField;
			}
			set
			{
				this.vacatedStyleField = value;
			}
		}

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x060015FB RID: 5627 RVA: 0x00035420 File Offset: 0x00033620
		// (set) Token: 0x060015FC RID: 5628 RVA: 0x00035428 File Offset: 0x00033628
		[XmlAttribute]
		public string tag
		{
			get
			{
				return this.tagField;
			}
			set
			{
				this.tagField = value;
			}
		}

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x060015FD RID: 5629 RVA: 0x00035431 File Offset: 0x00033631
		// (set) Token: 0x060015FE RID: 5630 RVA: 0x00035439 File Offset: 0x00033639
		[DefaultValue(typeof(byte), "0")]
		[XmlAttribute]
		public byte updatedVersion
		{
			get
			{
				return this.updatedVersionField;
			}
			set
			{
				this.updatedVersionField = value;
			}
		}

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x060015FF RID: 5631 RVA: 0x00035442 File Offset: 0x00033642
		// (set) Token: 0x06001600 RID: 5632 RVA: 0x0003544A File Offset: 0x0003364A
		[XmlAttribute]
		[DefaultValue(typeof(byte), "0")]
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

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x06001601 RID: 5633 RVA: 0x00035453 File Offset: 0x00033653
		// (set) Token: 0x06001602 RID: 5634 RVA: 0x0003545B File Offset: 0x0003365B
		[DefaultValue(false)]
		[XmlAttribute]
		public bool asteriskTotals
		{
			get
			{
				return this.asteriskTotalsField;
			}
			set
			{
				this.asteriskTotalsField = value;
			}
		}

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x06001603 RID: 5635 RVA: 0x00035464 File Offset: 0x00033664
		// (set) Token: 0x06001604 RID: 5636 RVA: 0x0003546C File Offset: 0x0003366C
		[XmlAttribute]
		[DefaultValue(true)]
		public bool showItems
		{
			get
			{
				return this.showItemsField;
			}
			set
			{
				this.showItemsField = value;
			}
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06001605 RID: 5637 RVA: 0x00035475 File Offset: 0x00033675
		// (set) Token: 0x06001606 RID: 5638 RVA: 0x0003547D File Offset: 0x0003367D
		[XmlAttribute]
		[DefaultValue(false)]
		public bool editData
		{
			get
			{
				return this.editDataField;
			}
			set
			{
				this.editDataField = value;
			}
		}

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06001607 RID: 5639 RVA: 0x00035486 File Offset: 0x00033686
		// (set) Token: 0x06001608 RID: 5640 RVA: 0x0003548E File Offset: 0x0003368E
		[DefaultValue(false)]
		[XmlAttribute]
		public bool disableFieldList
		{
			get
			{
				return this.disableFieldListField;
			}
			set
			{
				this.disableFieldListField = value;
			}
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06001609 RID: 5641 RVA: 0x00035497 File Offset: 0x00033697
		// (set) Token: 0x0600160A RID: 5642 RVA: 0x0003549F File Offset: 0x0003369F
		[XmlAttribute]
		[DefaultValue(true)]
		public bool showCalcMbrs
		{
			get
			{
				return this.showCalcMbrsField;
			}
			set
			{
				this.showCalcMbrsField = value;
			}
		}

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x0600160B RID: 5643 RVA: 0x000354A8 File Offset: 0x000336A8
		// (set) Token: 0x0600160C RID: 5644 RVA: 0x000354B0 File Offset: 0x000336B0
		[DefaultValue(true)]
		[XmlAttribute]
		public bool visualTotals
		{
			get
			{
				return this.visualTotalsField;
			}
			set
			{
				this.visualTotalsField = value;
			}
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x0600160D RID: 5645 RVA: 0x000354B9 File Offset: 0x000336B9
		// (set) Token: 0x0600160E RID: 5646 RVA: 0x000354C1 File Offset: 0x000336C1
		[XmlAttribute]
		[DefaultValue(true)]
		public bool showMultipleLabel
		{
			get
			{
				return this.showMultipleLabelField;
			}
			set
			{
				this.showMultipleLabelField = value;
			}
		}

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x0600160F RID: 5647 RVA: 0x000354CA File Offset: 0x000336CA
		// (set) Token: 0x06001610 RID: 5648 RVA: 0x000354D2 File Offset: 0x000336D2
		[XmlAttribute]
		[DefaultValue(true)]
		public bool showDataDropDown
		{
			get
			{
				return this.showDataDropDownField;
			}
			set
			{
				this.showDataDropDownField = value;
			}
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06001611 RID: 5649 RVA: 0x000354DB File Offset: 0x000336DB
		// (set) Token: 0x06001612 RID: 5650 RVA: 0x000354E3 File Offset: 0x000336E3
		[DefaultValue(true)]
		[XmlAttribute]
		public bool showDrill
		{
			get
			{
				return this.showDrillField;
			}
			set
			{
				this.showDrillField = value;
			}
		}

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06001613 RID: 5651 RVA: 0x000354EC File Offset: 0x000336EC
		// (set) Token: 0x06001614 RID: 5652 RVA: 0x000354F4 File Offset: 0x000336F4
		[DefaultValue(false)]
		[XmlAttribute]
		public bool printDrill
		{
			get
			{
				return this.printDrillField;
			}
			set
			{
				this.printDrillField = value;
			}
		}

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x06001615 RID: 5653 RVA: 0x000354FD File Offset: 0x000336FD
		// (set) Token: 0x06001616 RID: 5654 RVA: 0x00035505 File Offset: 0x00033705
		[XmlAttribute]
		[DefaultValue(true)]
		public bool showMemberPropertyTips
		{
			get
			{
				return this.showMemberPropertyTipsField;
			}
			set
			{
				this.showMemberPropertyTipsField = value;
			}
		}

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06001617 RID: 5655 RVA: 0x0003550E File Offset: 0x0003370E
		// (set) Token: 0x06001618 RID: 5656 RVA: 0x00035516 File Offset: 0x00033716
		[XmlAttribute]
		[DefaultValue(true)]
		public bool showDataTips
		{
			get
			{
				return this.showDataTipsField;
			}
			set
			{
				this.showDataTipsField = value;
			}
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06001619 RID: 5657 RVA: 0x0003551F File Offset: 0x0003371F
		// (set) Token: 0x0600161A RID: 5658 RVA: 0x00035527 File Offset: 0x00033727
		[XmlAttribute]
		[DefaultValue(true)]
		public bool enableWizard
		{
			get
			{
				return this.enableWizardField;
			}
			set
			{
				this.enableWizardField = value;
			}
		}

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x0600161B RID: 5659 RVA: 0x00035530 File Offset: 0x00033730
		// (set) Token: 0x0600161C RID: 5660 RVA: 0x00035538 File Offset: 0x00033738
		[XmlAttribute]
		[DefaultValue(true)]
		public bool enableDrill
		{
			get
			{
				return this.enableDrillField;
			}
			set
			{
				this.enableDrillField = value;
			}
		}

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x0600161D RID: 5661 RVA: 0x00035541 File Offset: 0x00033741
		// (set) Token: 0x0600161E RID: 5662 RVA: 0x00035549 File Offset: 0x00033749
		[DefaultValue(true)]
		[XmlAttribute]
		public bool enableFieldProperties
		{
			get
			{
				return this.enableFieldPropertiesField;
			}
			set
			{
				this.enableFieldPropertiesField = value;
			}
		}

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x0600161F RID: 5663 RVA: 0x00035552 File Offset: 0x00033752
		// (set) Token: 0x06001620 RID: 5664 RVA: 0x0003555A File Offset: 0x0003375A
		[DefaultValue(true)]
		[XmlAttribute]
		public bool preserveFormatting
		{
			get
			{
				return this.preserveFormattingField;
			}
			set
			{
				this.preserveFormattingField = value;
			}
		}

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06001621 RID: 5665 RVA: 0x00035563 File Offset: 0x00033763
		// (set) Token: 0x06001622 RID: 5666 RVA: 0x0003556B File Offset: 0x0003376B
		[DefaultValue(false)]
		[XmlAttribute]
		public bool useAutoFormatting
		{
			get
			{
				return this.useAutoFormattingField;
			}
			set
			{
				this.useAutoFormattingField = value;
			}
		}

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06001623 RID: 5667 RVA: 0x00035574 File Offset: 0x00033774
		// (set) Token: 0x06001624 RID: 5668 RVA: 0x0003557C File Offset: 0x0003377C
		[DefaultValue(typeof(uint), "0")]
		[XmlAttribute]
		public uint pageWrap
		{
			get
			{
				return this.pageWrapField;
			}
			set
			{
				this.pageWrapField = value;
			}
		}

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x06001625 RID: 5669 RVA: 0x00035585 File Offset: 0x00033785
		// (set) Token: 0x06001626 RID: 5670 RVA: 0x0003558D File Offset: 0x0003378D
		[XmlAttribute]
		[DefaultValue(false)]
		public bool pageOverThenDown
		{
			get
			{
				return this.pageOverThenDownField;
			}
			set
			{
				this.pageOverThenDownField = value;
			}
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06001627 RID: 5671 RVA: 0x00035596 File Offset: 0x00033796
		// (set) Token: 0x06001628 RID: 5672 RVA: 0x0003559E File Offset: 0x0003379E
		[DefaultValue(false)]
		[XmlAttribute]
		public bool subtotalHiddenItems
		{
			get
			{
				return this.subtotalHiddenItemsField;
			}
			set
			{
				this.subtotalHiddenItemsField = value;
			}
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06001629 RID: 5673 RVA: 0x000355A7 File Offset: 0x000337A7
		// (set) Token: 0x0600162A RID: 5674 RVA: 0x000355AF File Offset: 0x000337AF
		[XmlAttribute]
		[DefaultValue(true)]
		public bool rowGrandTotals
		{
			get
			{
				return this.rowGrandTotalsField;
			}
			set
			{
				this.rowGrandTotalsField = value;
			}
		}

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x0600162B RID: 5675 RVA: 0x000355B8 File Offset: 0x000337B8
		// (set) Token: 0x0600162C RID: 5676 RVA: 0x000355C0 File Offset: 0x000337C0
		[DefaultValue(true)]
		[XmlAttribute]
		public bool colGrandTotals
		{
			get
			{
				return this.colGrandTotalsField;
			}
			set
			{
				this.colGrandTotalsField = value;
			}
		}

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x0600162D RID: 5677 RVA: 0x000355C9 File Offset: 0x000337C9
		// (set) Token: 0x0600162E RID: 5678 RVA: 0x000355D1 File Offset: 0x000337D1
		[XmlAttribute]
		[DefaultValue(false)]
		public bool fieldPrintTitles
		{
			get
			{
				return this.fieldPrintTitlesField;
			}
			set
			{
				this.fieldPrintTitlesField = value;
			}
		}

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x0600162F RID: 5679 RVA: 0x000355DA File Offset: 0x000337DA
		// (set) Token: 0x06001630 RID: 5680 RVA: 0x000355E2 File Offset: 0x000337E2
		[DefaultValue(false)]
		[XmlAttribute]
		public bool itemPrintTitles
		{
			get
			{
				return this.itemPrintTitlesField;
			}
			set
			{
				this.itemPrintTitlesField = value;
			}
		}

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06001631 RID: 5681 RVA: 0x000355EB File Offset: 0x000337EB
		// (set) Token: 0x06001632 RID: 5682 RVA: 0x000355F3 File Offset: 0x000337F3
		[XmlAttribute]
		[DefaultValue(false)]
		public bool mergeItem
		{
			get
			{
				return this.mergeItemField;
			}
			set
			{
				this.mergeItemField = value;
			}
		}

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06001633 RID: 5683 RVA: 0x000355FC File Offset: 0x000337FC
		// (set) Token: 0x06001634 RID: 5684 RVA: 0x00035604 File Offset: 0x00033804
		[DefaultValue(true)]
		[XmlAttribute]
		public bool showDropZones
		{
			get
			{
				return this.showDropZonesField;
			}
			set
			{
				this.showDropZonesField = value;
			}
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06001635 RID: 5685 RVA: 0x0003560D File Offset: 0x0003380D
		// (set) Token: 0x06001636 RID: 5686 RVA: 0x00035615 File Offset: 0x00033815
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

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06001637 RID: 5687 RVA: 0x0003561E File Offset: 0x0003381E
		// (set) Token: 0x06001638 RID: 5688 RVA: 0x00035626 File Offset: 0x00033826
		[DefaultValue(typeof(uint), "1")]
		[XmlAttribute]
		public uint indent
		{
			get
			{
				return this.indentField;
			}
			set
			{
				this.indentField = value;
			}
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06001639 RID: 5689 RVA: 0x0003562F File Offset: 0x0003382F
		// (set) Token: 0x0600163A RID: 5690 RVA: 0x00035637 File Offset: 0x00033837
		[XmlAttribute]
		[DefaultValue(false)]
		public bool showEmptyRow
		{
			get
			{
				return this.showEmptyRowField;
			}
			set
			{
				this.showEmptyRowField = value;
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x0600163B RID: 5691 RVA: 0x00035640 File Offset: 0x00033840
		// (set) Token: 0x0600163C RID: 5692 RVA: 0x00035648 File Offset: 0x00033848
		[DefaultValue(false)]
		[XmlAttribute]
		public bool showEmptyCol
		{
			get
			{
				return this.showEmptyColField;
			}
			set
			{
				this.showEmptyColField = value;
			}
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x0600163D RID: 5693 RVA: 0x00035651 File Offset: 0x00033851
		// (set) Token: 0x0600163E RID: 5694 RVA: 0x00035659 File Offset: 0x00033859
		[DefaultValue(true)]
		[XmlAttribute]
		public bool showHeaders
		{
			get
			{
				return this.showHeadersField;
			}
			set
			{
				this.showHeadersField = value;
			}
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x0600163F RID: 5695 RVA: 0x00035662 File Offset: 0x00033862
		// (set) Token: 0x06001640 RID: 5696 RVA: 0x0003566A File Offset: 0x0003386A
		[XmlAttribute]
		[DefaultValue(true)]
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

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06001641 RID: 5697 RVA: 0x00035673 File Offset: 0x00033873
		// (set) Token: 0x06001642 RID: 5698 RVA: 0x0003567B File Offset: 0x0003387B
		[DefaultValue(false)]
		[XmlAttribute]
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

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06001643 RID: 5699 RVA: 0x00035684 File Offset: 0x00033884
		// (set) Token: 0x06001644 RID: 5700 RVA: 0x0003568C File Offset: 0x0003388C
		[XmlAttribute]
		[DefaultValue(false)]
		public bool outlineData
		{
			get
			{
				return this.outlineDataField;
			}
			set
			{
				this.outlineDataField = value;
			}
		}

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06001645 RID: 5701 RVA: 0x00035695 File Offset: 0x00033895
		// (set) Token: 0x06001646 RID: 5702 RVA: 0x0003569D File Offset: 0x0003389D
		[XmlAttribute]
		[DefaultValue(true)]
		public bool compactData
		{
			get
			{
				return this.compactDataField;
			}
			set
			{
				this.compactDataField = value;
			}
		}

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06001647 RID: 5703 RVA: 0x000356A6 File Offset: 0x000338A6
		// (set) Token: 0x06001648 RID: 5704 RVA: 0x000356AE File Offset: 0x000338AE
		[DefaultValue(false)]
		[XmlAttribute]
		public bool published
		{
			get
			{
				return this.publishedField;
			}
			set
			{
				this.publishedField = value;
			}
		}

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06001649 RID: 5705 RVA: 0x000356B7 File Offset: 0x000338B7
		// (set) Token: 0x0600164A RID: 5706 RVA: 0x000356BF File Offset: 0x000338BF
		[XmlAttribute]
		[DefaultValue(false)]
		public bool gridDropZones
		{
			get
			{
				return this.gridDropZonesField;
			}
			set
			{
				this.gridDropZonesField = value;
			}
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x0600164B RID: 5707 RVA: 0x000356C8 File Offset: 0x000338C8
		// (set) Token: 0x0600164C RID: 5708 RVA: 0x000356D0 File Offset: 0x000338D0
		[DefaultValue(true)]
		[XmlAttribute]
		public bool immersive
		{
			get
			{
				return this.immersiveField;
			}
			set
			{
				this.immersiveField = value;
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x0600164D RID: 5709 RVA: 0x000356D9 File Offset: 0x000338D9
		// (set) Token: 0x0600164E RID: 5710 RVA: 0x000356E1 File Offset: 0x000338E1
		[DefaultValue(true)]
		[XmlAttribute]
		public bool multipleFieldFilters
		{
			get
			{
				return this.multipleFieldFiltersField;
			}
			set
			{
				this.multipleFieldFiltersField = value;
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x0600164F RID: 5711 RVA: 0x000356EA File Offset: 0x000338EA
		// (set) Token: 0x06001650 RID: 5712 RVA: 0x000356F2 File Offset: 0x000338F2
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
		public uint chartFormat
		{
			get
			{
				return this.chartFormatField;
			}
			set
			{
				this.chartFormatField = value;
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06001651 RID: 5713 RVA: 0x000356FB File Offset: 0x000338FB
		// (set) Token: 0x06001652 RID: 5714 RVA: 0x00035703 File Offset: 0x00033903
		[XmlAttribute]
		public string rowHeaderCaption
		{
			get
			{
				return this.rowHeaderCaptionField;
			}
			set
			{
				this.rowHeaderCaptionField = value;
			}
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06001653 RID: 5715 RVA: 0x0003570C File Offset: 0x0003390C
		// (set) Token: 0x06001654 RID: 5716 RVA: 0x00035714 File Offset: 0x00033914
		[XmlAttribute]
		public string colHeaderCaption
		{
			get
			{
				return this.colHeaderCaptionField;
			}
			set
			{
				this.colHeaderCaptionField = value;
			}
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06001655 RID: 5717 RVA: 0x0003571D File Offset: 0x0003391D
		// (set) Token: 0x06001656 RID: 5718 RVA: 0x00035725 File Offset: 0x00033925
		[DefaultValue(false)]
		[XmlAttribute]
		public bool fieldListSortAscending
		{
			get
			{
				return this.fieldListSortAscendingField;
			}
			set
			{
				this.fieldListSortAscendingField = value;
			}
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06001657 RID: 5719 RVA: 0x0003572E File Offset: 0x0003392E
		// (set) Token: 0x06001658 RID: 5720 RVA: 0x00035736 File Offset: 0x00033936
		[XmlAttribute]
		[DefaultValue(false)]
		public bool mdxSubqueries
		{
			get
			{
				return this.mdxSubqueriesField;
			}
			set
			{
				this.mdxSubqueriesField = value;
			}
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06001659 RID: 5721 RVA: 0x0003573F File Offset: 0x0003393F
		// (set) Token: 0x0600165A RID: 5722 RVA: 0x00035747 File Offset: 0x00033947
		[DefaultValue(true)]
		[XmlAttribute]
		public bool customListSort
		{
			get
			{
				return this.customListSortField;
			}
			set
			{
				this.customListSortField = value;
			}
		}

		// Token: 0x0600165B RID: 5723 RVA: 0x00035750 File Offset: 0x00033950
		public CT_PivotTableStyle AddNewPivotTableStyleInfo()
		{
			this.pivotTableStyleInfoField = new CT_PivotTableStyle();
			return this.pivotTableStyleInfoField;
		}

		// Token: 0x0600165C RID: 5724 RVA: 0x00035763 File Offset: 0x00033963
		public CT_RowFields AddNewRowFields()
		{
			this.rowFieldsField = new CT_RowFields();
			return this.rowFieldsField;
		}

		// Token: 0x0600165D RID: 5725 RVA: 0x00035776 File Offset: 0x00033976
		public CT_ColFields AddNewColFields()
		{
			this.colFieldsField = new CT_ColFields();
			return this.colFieldsField;
		}

		// Token: 0x0600165E RID: 5726 RVA: 0x00035789 File Offset: 0x00033989
		public CT_DataFields AddNewDataFields()
		{
			this.dataFieldsField = new CT_DataFields();
			return this.dataFieldsField;
		}

		// Token: 0x0600165F RID: 5727 RVA: 0x0003579C File Offset: 0x0003399C
		public CT_PageFields AddNewPageFields()
		{
			this.pageFieldsField = new CT_PageFields();
			return this.pageFieldsField;
		}

		// Token: 0x06001660 RID: 5728 RVA: 0x000357AF File Offset: 0x000339AF
		public CT_PivotFields AddNewPivotFields()
		{
			this.pivotFieldsField = new CT_PivotFields();
			return this.pivotFieldsField;
		}

		// Token: 0x06001661 RID: 5729 RVA: 0x000357C2 File Offset: 0x000339C2
		public CT_Location AddNewLocation()
		{
			this.locationField = new CT_Location();
			return this.locationField;
		}

		// Token: 0x04000BAE RID: 2990
		private CT_Location locationField;

		// Token: 0x04000BAF RID: 2991
		private CT_PivotFields pivotFieldsField;

		// Token: 0x04000BB0 RID: 2992
		private CT_RowFields rowFieldsField;

		// Token: 0x04000BB1 RID: 2993
		private CT_rowItems rowItemsField;

		// Token: 0x04000BB2 RID: 2994
		private CT_ColFields colFieldsField;

		// Token: 0x04000BB3 RID: 2995
		private CT_colItems colItemsField;

		// Token: 0x04000BB4 RID: 2996
		private CT_PageFields pageFieldsField;

		// Token: 0x04000BB5 RID: 2997
		private CT_DataFields dataFieldsField;

		// Token: 0x04000BB6 RID: 2998
		private CT_Formats formatsField;

		// Token: 0x04000BB7 RID: 2999
		private CT_ConditionalFormats conditionalFormatsField;

		// Token: 0x04000BB8 RID: 3000
		private CT_ChartFormats chartFormatsField;

		// Token: 0x04000BB9 RID: 3001
		private CT_PivotHierarchies pivotHierarchiesField;

		// Token: 0x04000BBA RID: 3002
		private CT_PivotTableStyle pivotTableStyleInfoField;

		// Token: 0x04000BBB RID: 3003
		private CT_PivotFilters filtersField;

		// Token: 0x04000BBC RID: 3004
		private CT_RowHierarchiesUsage rowHierarchiesUsageField;

		// Token: 0x04000BBD RID: 3005
		private CT_ColHierarchiesUsage colHierarchiesUsageField;

		// Token: 0x04000BBE RID: 3006
		private CT_ExtensionList extLstField;

		// Token: 0x04000BBF RID: 3007
		private string nameField;

		// Token: 0x04000BC0 RID: 3008
		private uint cacheIdField;

		// Token: 0x04000BC1 RID: 3009
		private bool dataOnRowsField;

		// Token: 0x04000BC2 RID: 3010
		private uint dataPositionField;

		// Token: 0x04000BC3 RID: 3011
		private bool dataPositionFieldSpecified;

		// Token: 0x04000BC4 RID: 3012
		private uint autoFormatIdField;

		// Token: 0x04000BC5 RID: 3013
		private bool autoFormatIdFieldSpecified;

		// Token: 0x04000BC6 RID: 3014
		private bool applyNumberFormatsField;

		// Token: 0x04000BC7 RID: 3015
		private bool applyNumberFormatsFieldSpecified;

		// Token: 0x04000BC8 RID: 3016
		private bool applyBorderFormatsField;

		// Token: 0x04000BC9 RID: 3017
		private bool applyBorderFormatsFieldSpecified;

		// Token: 0x04000BCA RID: 3018
		private bool applyFontFormatsField;

		// Token: 0x04000BCB RID: 3019
		private bool applyFontFormatsFieldSpecified;

		// Token: 0x04000BCC RID: 3020
		private bool applyPatternFormatsField;

		// Token: 0x04000BCD RID: 3021
		private bool applyPatternFormatsFieldSpecified;

		// Token: 0x04000BCE RID: 3022
		private bool applyAlignmentFormatsField;

		// Token: 0x04000BCF RID: 3023
		private bool applyAlignmentFormatsFieldSpecified;

		// Token: 0x04000BD0 RID: 3024
		private bool applyWidthHeightFormatsField;

		// Token: 0x04000BD1 RID: 3025
		private bool applyWidthHeightFormatsFieldSpecified;

		// Token: 0x04000BD2 RID: 3026
		private string dataCaptionField;

		// Token: 0x04000BD3 RID: 3027
		private string grandTotalCaptionField;

		// Token: 0x04000BD4 RID: 3028
		private string errorCaptionField;

		// Token: 0x04000BD5 RID: 3029
		private bool showErrorField;

		// Token: 0x04000BD6 RID: 3030
		private string missingCaptionField;

		// Token: 0x04000BD7 RID: 3031
		private bool showMissingField;

		// Token: 0x04000BD8 RID: 3032
		private string pageStyleField;

		// Token: 0x04000BD9 RID: 3033
		private string pivotTableStyleField;

		// Token: 0x04000BDA RID: 3034
		private string vacatedStyleField;

		// Token: 0x04000BDB RID: 3035
		private string tagField;

		// Token: 0x04000BDC RID: 3036
		private byte updatedVersionField;

		// Token: 0x04000BDD RID: 3037
		private byte minRefreshableVersionField;

		// Token: 0x04000BDE RID: 3038
		private bool asteriskTotalsField;

		// Token: 0x04000BDF RID: 3039
		private bool showItemsField;

		// Token: 0x04000BE0 RID: 3040
		private bool editDataField;

		// Token: 0x04000BE1 RID: 3041
		private bool disableFieldListField;

		// Token: 0x04000BE2 RID: 3042
		private bool showCalcMbrsField;

		// Token: 0x04000BE3 RID: 3043
		private bool visualTotalsField;

		// Token: 0x04000BE4 RID: 3044
		private bool showMultipleLabelField;

		// Token: 0x04000BE5 RID: 3045
		private bool showDataDropDownField;

		// Token: 0x04000BE6 RID: 3046
		private bool showDrillField;

		// Token: 0x04000BE7 RID: 3047
		private bool printDrillField;

		// Token: 0x04000BE8 RID: 3048
		private bool showMemberPropertyTipsField;

		// Token: 0x04000BE9 RID: 3049
		private bool showDataTipsField;

		// Token: 0x04000BEA RID: 3050
		private bool enableWizardField;

		// Token: 0x04000BEB RID: 3051
		private bool enableDrillField;

		// Token: 0x04000BEC RID: 3052
		private bool enableFieldPropertiesField;

		// Token: 0x04000BED RID: 3053
		private bool preserveFormattingField;

		// Token: 0x04000BEE RID: 3054
		private bool useAutoFormattingField;

		// Token: 0x04000BEF RID: 3055
		private uint pageWrapField;

		// Token: 0x04000BF0 RID: 3056
		private bool pageOverThenDownField;

		// Token: 0x04000BF1 RID: 3057
		private bool subtotalHiddenItemsField;

		// Token: 0x04000BF2 RID: 3058
		private bool rowGrandTotalsField;

		// Token: 0x04000BF3 RID: 3059
		private bool colGrandTotalsField;

		// Token: 0x04000BF4 RID: 3060
		private bool fieldPrintTitlesField;

		// Token: 0x04000BF5 RID: 3061
		private bool itemPrintTitlesField;

		// Token: 0x04000BF6 RID: 3062
		private bool mergeItemField;

		// Token: 0x04000BF7 RID: 3063
		private bool showDropZonesField;

		// Token: 0x04000BF8 RID: 3064
		private byte createdVersionField;

		// Token: 0x04000BF9 RID: 3065
		private uint indentField;

		// Token: 0x04000BFA RID: 3066
		private bool showEmptyRowField;

		// Token: 0x04000BFB RID: 3067
		private bool showEmptyColField;

		// Token: 0x04000BFC RID: 3068
		private bool showHeadersField;

		// Token: 0x04000BFD RID: 3069
		private bool compactField;

		// Token: 0x04000BFE RID: 3070
		private bool outlineField;

		// Token: 0x04000BFF RID: 3071
		private bool outlineDataField;

		// Token: 0x04000C00 RID: 3072
		private bool compactDataField;

		// Token: 0x04000C01 RID: 3073
		private bool publishedField;

		// Token: 0x04000C02 RID: 3074
		private bool gridDropZonesField;

		// Token: 0x04000C03 RID: 3075
		private bool immersiveField;

		// Token: 0x04000C04 RID: 3076
		private bool multipleFieldFiltersField;

		// Token: 0x04000C05 RID: 3077
		private uint chartFormatField;

		// Token: 0x04000C06 RID: 3078
		private string rowHeaderCaptionField;

		// Token: 0x04000C07 RID: 3079
		private string colHeaderCaptionField;

		// Token: 0x04000C08 RID: 3080
		private bool fieldListSortAscendingField;

		// Token: 0x04000C09 RID: 3081
		private bool mdxSubqueriesField;

		// Token: 0x04000C0A RID: 3082
		private bool customListSortField;
	}
}

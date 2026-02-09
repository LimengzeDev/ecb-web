using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000281 RID: 641
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", ElementName = "worksheet", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Worksheet
	{
		// Token: 0x06001C42 RID: 7234 RVA: 0x00043A48 File Offset: 0x00041C48
		public static CT_Worksheet Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Worksheet ct_Worksheet = new CT_Worksheet();
			ct_Worksheet.cols = new List<CT_Cols>();
			ct_Worksheet.conditionalFormatting = new List<CT_ConditionalFormatting>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "sheetPr")
				{
					ct_Worksheet.sheetPr = CT_SheetPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dimension")
				{
					ct_Worksheet.dimension = CT_SheetDimension.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sheetViews")
				{
					ct_Worksheet.sheetViews = CT_SheetViews.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sheetFormatPr")
				{
					ct_Worksheet.sheetFormatPr = CT_SheetFormatPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sheetData")
				{
					ct_Worksheet.sheetData = CT_SheetData.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sheetCalcPr")
				{
					ct_Worksheet.sheetCalcPr = CT_SheetCalcPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sheetProtection")
				{
					ct_Worksheet.sheetProtection = CT_SheetProtection.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "protectedRanges")
				{
					ct_Worksheet.protectedRanges = CT_ProtectedRanges.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "scenarios")
				{
					ct_Worksheet.scenarios = CT_Scenarios.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "autoFilter")
				{
					ct_Worksheet.autoFilter = CT_AutoFilter.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sortState")
				{
					ct_Worksheet.sortState = CT_SortState.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dataConsolidate")
				{
					ct_Worksheet.dataConsolidate = CT_DataConsolidate.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "customSheetViews")
				{
					ct_Worksheet.customSheetViews = CT_CustomSheetViews.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "mergeCells")
				{
					ct_Worksheet.mergeCells = CT_MergeCells.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "phoneticPr")
				{
					ct_Worksheet.phoneticPr = CT_PhoneticPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dataValidations")
				{
					ct_Worksheet.dataValidations = CT_DataValidations.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hyperlinks")
				{
					ct_Worksheet.hyperlinks = CT_Hyperlinks.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "printOptions")
				{
					ct_Worksheet.printOptions = CT_PrintOptions.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pageMargins")
				{
					ct_Worksheet.pageMargins = CT_PageMargins.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pageSetup")
				{
					ct_Worksheet.pageSetup = CT_PageSetup.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "headerFooter")
				{
					ct_Worksheet.headerFooter = CT_HeaderFooter.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rowBreaks")
				{
					ct_Worksheet.rowBreaks = CT_PageBreak.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "colBreaks")
				{
					ct_Worksheet.colBreaks = CT_PageBreak.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "customProperties")
				{
					ct_Worksheet.customProperties = CT_CustomProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cellWatches")
				{
					ct_Worksheet.cellWatches = CT_CellWatches.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ignoredErrors")
				{
					ct_Worksheet.ignoredErrors = CT_IgnoredErrors.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "smartTags")
				{
					ct_Worksheet.smartTags = CT_CellSmartTags.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "drawing")
				{
					ct_Worksheet.drawing = CT_Drawing.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "legacyDrawing")
				{
					ct_Worksheet.legacyDrawing = CT_LegacyDrawing.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "legacyDrawingHF")
				{
					ct_Worksheet.legacyDrawingHF = CT_LegacyDrawing.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "picture")
				{
					ct_Worksheet.picture = CT_SheetBackgroundPicture.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "oleObjects")
				{
					ct_Worksheet.oleObjects = CT_OleObjects.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "controls")
				{
					ct_Worksheet.controls = CT_Controls.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "webPublishItems")
				{
					ct_Worksheet.webPublishItems = CT_WebPublishItems.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tableParts")
				{
					ct_Worksheet.tableParts = CT_TableParts.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Worksheet.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cols")
				{
					ct_Worksheet.cols.Add(CT_Cols.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "conditionalFormatting")
				{
					ct_Worksheet.conditionalFormatting.Add(CT_ConditionalFormatting.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Worksheet;
		}

		// Token: 0x06001C43 RID: 7235 RVA: 0x00044024 File Offset: 0x00042224
		internal void Write(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				streamWriter.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
				streamWriter.Write("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">");
				if (this.sheetPr != null)
				{
					this.sheetPr.Write(streamWriter, "sheetPr");
				}
				if (this.dimension != null)
				{
					this.dimension.Write(streamWriter, "dimension");
				}
				if (this.sheetViews != null)
				{
					this.sheetViews.Write(streamWriter, "sheetViews");
				}
				if (this.sheetFormatPr != null)
				{
					this.sheetFormatPr.Write(streamWriter, "sheetFormatPr");
				}
				if (this.cols != null)
				{
					foreach (CT_Cols ct_Cols in this.cols)
					{
						ct_Cols.Write(streamWriter, "cols");
					}
				}
				if (this.sheetData != null)
				{
					this.sheetData.Write(streamWriter, "sheetData");
				}
				if (this.sheetCalcPr != null)
				{
					this.sheetCalcPr.Write(streamWriter, "sheetCalcPr");
				}
				if (this.sheetProtection != null)
				{
					this.sheetProtection.Write(streamWriter, "sheetProtection");
				}
				if (this.protectedRanges != null)
				{
					this.protectedRanges.Write(streamWriter, "protectedRanges");
				}
				if (this.scenarios != null)
				{
					this.scenarios.Write(streamWriter, "scenarios");
				}
				if (this.autoFilter != null)
				{
					this.autoFilter.Write(streamWriter, "autoFilter");
				}
				if (this.sortState != null)
				{
					this.sortState.Write(streamWriter, "sortState");
				}
				if (this.dataConsolidate != null)
				{
					this.dataConsolidate.Write(streamWriter, "dataConsolidate");
				}
				if (this.customSheetViews != null)
				{
					this.customSheetViews.Write(streamWriter, "customSheetViews");
				}
				if (this.mergeCells != null)
				{
					this.mergeCells.Write(streamWriter, "mergeCells");
				}
				if (this.phoneticPr != null)
				{
					this.phoneticPr.Write(streamWriter, "phoneticPr");
				}
				if (this.conditionalFormatting != null)
				{
					foreach (CT_ConditionalFormatting ct_ConditionalFormatting in this.conditionalFormatting)
					{
						ct_ConditionalFormatting.Write(streamWriter, "conditionalFormatting");
					}
				}
				if (this.dataValidations != null)
				{
					this.dataValidations.Write(streamWriter, "dataValidations");
				}
				if (this.hyperlinks != null)
				{
					this.hyperlinks.Write(streamWriter, "hyperlinks");
				}
				if (this.printOptions != null)
				{
					this.printOptions.Write(streamWriter, "printOptions");
				}
				if (this.pageMargins != null)
				{
					this.pageMargins.Write(streamWriter, "pageMargins");
				}
				if (this.pageSetup != null)
				{
					this.pageSetup.Write(streamWriter, "pageSetup");
				}
				if (this.headerFooter != null)
				{
					this.headerFooter.Write(streamWriter, "headerFooter");
				}
				if (this.rowBreaks != null)
				{
					this.rowBreaks.Write(streamWriter, "rowBreaks");
				}
				if (this.colBreaks != null)
				{
					this.colBreaks.Write(streamWriter, "colBreaks");
				}
				if (this.customProperties != null)
				{
					this.customProperties.Write(streamWriter, "customProperties");
				}
				if (this.cellWatches != null)
				{
					this.cellWatches.Write(streamWriter, "cellWatches");
				}
				if (this.ignoredErrors != null)
				{
					this.ignoredErrors.Write(streamWriter, "ignoredErrors");
				}
				if (this.smartTags != null)
				{
					this.smartTags.Write(streamWriter, "smartTags");
				}
				if (this.drawing != null)
				{
					this.drawing.Write(streamWriter, "drawing");
				}
				if (this.legacyDrawing != null)
				{
					this.legacyDrawing.Write(streamWriter, "legacyDrawing");
				}
				if (this.legacyDrawingHF != null)
				{
					this.legacyDrawingHF.Write(streamWriter, "legacyDrawingHF");
				}
				if (this.picture != null)
				{
					this.picture.Write(streamWriter, "picture");
				}
				if (this.oleObjects != null)
				{
					this.oleObjects.Write(streamWriter, "oleObjects");
				}
				if (this.controls != null)
				{
					this.controls.Write(streamWriter, "controls");
				}
				if (this.webPublishItems != null)
				{
					this.webPublishItems.Write(streamWriter, "webPublishItems");
				}
				if (this.tableParts != null)
				{
					this.tableParts.Write(streamWriter, "tableParts");
				}
				if (this.extLst != null)
				{
					this.extLst.Write(streamWriter, "extLst");
				}
				streamWriter.Write("</worksheet>");
			}
		}

		// Token: 0x06001C44 RID: 7236 RVA: 0x000444BC File Offset: 0x000426BC
		public CT_AutoFilter AddNewAutoFilter()
		{
			this.autoFilterField = new CT_AutoFilter();
			return this.autoFilterField;
		}

		// Token: 0x06001C45 RID: 7237 RVA: 0x000444CF File Offset: 0x000426CF
		public bool IsSetRowBreaks()
		{
			return this.rowBreaksField != null;
		}

		// Token: 0x06001C46 RID: 7238 RVA: 0x000444DD File Offset: 0x000426DD
		public CT_Drawing AddNewDrawing()
		{
			this.drawingField = new CT_Drawing();
			return this.drawingField;
		}

		// Token: 0x06001C47 RID: 7239 RVA: 0x000444F0 File Offset: 0x000426F0
		public CT_LegacyDrawing AddNewLegacyDrawing()
		{
			this.legacyDrawing = new CT_LegacyDrawing();
			return this.legacyDrawing;
		}

		// Token: 0x06001C48 RID: 7240 RVA: 0x00044503 File Offset: 0x00042703
		public CT_PageBreak AddNewRowBreaks()
		{
			this.rowBreaksField = new CT_PageBreak();
			return this.rowBreaksField;
		}

		// Token: 0x06001C49 RID: 7241 RVA: 0x00044516 File Offset: 0x00042716
		public CT_PageBreak AddNewColBreaks()
		{
			this.colBreaksField = new CT_PageBreak();
			return this.colBreaksField;
		}

		// Token: 0x06001C4A RID: 7242 RVA: 0x00044529 File Offset: 0x00042729
		public bool IsSetSheetFormatPr()
		{
			return this.sheetFormatPrField != null;
		}

		// Token: 0x06001C4B RID: 7243 RVA: 0x00044537 File Offset: 0x00042737
		public bool IsSetPrintOptions()
		{
			return this.printOptionsField != null;
		}

		// Token: 0x06001C4C RID: 7244 RVA: 0x00044545 File Offset: 0x00042745
		public void UnsetMergeCells()
		{
			this.mergeCellsField = null;
		}

		// Token: 0x06001C4D RID: 7245 RVA: 0x0004454E File Offset: 0x0004274E
		public CT_PrintOptions AddNewPrintOptions()
		{
			this.printOptionsField = new CT_PrintOptions();
			return this.printOptionsField;
		}

		// Token: 0x06001C4E RID: 7246 RVA: 0x00044561 File Offset: 0x00042761
		public CT_DataValidations AddNewDataValidations()
		{
			this.dataValidationsField = new CT_DataValidations();
			return this.dataValidationsField;
		}

		// Token: 0x06001C4F RID: 7247 RVA: 0x00044574 File Offset: 0x00042774
		public CT_SheetViews AddNewSheetViews()
		{
			this.sheetViewsField = new CT_SheetViews();
			return this.sheetViewsField;
		}

		// Token: 0x06001C50 RID: 7248 RVA: 0x00044587 File Offset: 0x00042787
		public CT_Hyperlinks AddNewHyperlinks()
		{
			this.hyperlinksField = new CT_Hyperlinks();
			return this.hyperlinksField;
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x0004459C File Offset: 0x0004279C
		public CT_ConditionalFormatting AddNewConditionalFormatting()
		{
			if (this.conditionalFormattingField == null)
			{
				this.conditionalFormattingField = new List<CT_ConditionalFormatting>();
			}
			CT_ConditionalFormatting ct_ConditionalFormatting = new CT_ConditionalFormatting();
			this.conditionalFormattingField.Add(ct_ConditionalFormatting);
			return ct_ConditionalFormatting;
		}

		// Token: 0x06001C52 RID: 7250 RVA: 0x000445CF File Offset: 0x000427CF
		public CT_ConditionalFormatting GetConditionalFormattingArray(int index)
		{
			if (this.conditionalFormattingField != null)
			{
				return this.conditionalFormattingField[index];
			}
			return null;
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x000445E7 File Offset: 0x000427E7
		public CT_MergeCells AddNewMergeCells()
		{
			this.mergeCellsField = new CT_MergeCells();
			return this.mergeCellsField;
		}

		// Token: 0x06001C54 RID: 7252 RVA: 0x000445FA File Offset: 0x000427FA
		public bool IsSetColBreaks()
		{
			return this.colBreaksField != null;
		}

		// Token: 0x06001C55 RID: 7253 RVA: 0x00044608 File Offset: 0x00042808
		public bool IsSetHyperlinks()
		{
			return this.hyperlinksField != null;
		}

		// Token: 0x06001C56 RID: 7254 RVA: 0x00044616 File Offset: 0x00042816
		public bool IsSetMergeCells()
		{
			return this.mergeCellsField != null;
		}

		// Token: 0x06001C57 RID: 7255 RVA: 0x00044624 File Offset: 0x00042824
		public bool IsSetSheetProtection()
		{
			return this.sheetProtectionField != null;
		}

		// Token: 0x06001C58 RID: 7256 RVA: 0x00044632 File Offset: 0x00042832
		public bool IsSetDrawing()
		{
			return this.drawingField != null;
		}

		// Token: 0x06001C59 RID: 7257 RVA: 0x00044640 File Offset: 0x00042840
		public void UnsetDrawing()
		{
			this.drawingField = null;
		}

		// Token: 0x06001C5A RID: 7258 RVA: 0x00044649 File Offset: 0x00042849
		public bool IsSetLegacyDrawing()
		{
			return this.legacyDrawingField != null;
		}

		// Token: 0x06001C5B RID: 7259 RVA: 0x00044657 File Offset: 0x00042857
		public void UnsetLegacyDrawing()
		{
			this.legacyDrawingField = null;
		}

		// Token: 0x06001C5C RID: 7260 RVA: 0x00044660 File Offset: 0x00042860
		public bool IsSetPageSetup()
		{
			return this.pageSetupField != null;
		}

		// Token: 0x06001C5D RID: 7261 RVA: 0x0004466E File Offset: 0x0004286E
		public bool IsSetTableParts()
		{
			return this.tablePartsField != null;
		}

		// Token: 0x06001C5E RID: 7262 RVA: 0x0004467C File Offset: 0x0004287C
		public bool IsSetSheetCalcPr()
		{
			return this.sheetCalcPrField != null;
		}

		// Token: 0x06001C5F RID: 7263 RVA: 0x0004468A File Offset: 0x0004288A
		public CT_SheetProtection AddNewSheetProtection()
		{
			this.sheetProtectionField = new CT_SheetProtection();
			return this.sheetProtectionField;
		}

		// Token: 0x06001C60 RID: 7264 RVA: 0x0004469D File Offset: 0x0004289D
		public CT_TableParts AddNewTableParts()
		{
			this.tablePartsField = new CT_TableParts();
			return this.tablePartsField;
		}

		// Token: 0x06001C61 RID: 7265 RVA: 0x000446B0 File Offset: 0x000428B0
		public CT_PageMargins AddNewPageMargins()
		{
			this.pageMarginsField = new CT_PageMargins();
			return this.pageMarginsField;
		}

		// Token: 0x06001C62 RID: 7266 RVA: 0x000446C3 File Offset: 0x000428C3
		public CT_PageSetup AddNewPageSetup()
		{
			this.pageSetupField = new CT_PageSetup();
			return this.pageSetupField;
		}

		// Token: 0x06001C63 RID: 7267 RVA: 0x000446D6 File Offset: 0x000428D6
		public void SetColsArray(List<CT_Cols> a)
		{
			this.colsField = a;
		}

		// Token: 0x06001C64 RID: 7268 RVA: 0x000446DF File Offset: 0x000428DF
		public int sizeOfColsArray()
		{
			if (this.colsField != null)
			{
				return this.colsField.Count;
			}
			return 0;
		}

		// Token: 0x06001C65 RID: 7269 RVA: 0x000446F6 File Offset: 0x000428F6
		public void RemoveCols(int index)
		{
			this.colsField.RemoveAt(index);
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x00044704 File Offset: 0x00042904
		public CT_Cols AddNewCols()
		{
			if (this.colsField == null)
			{
				this.colsField = new List<CT_Cols>();
			}
			CT_Cols ct_Cols = new CT_Cols();
			this.colsField.Add(ct_Cols);
			return ct_Cols;
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x00044737 File Offset: 0x00042937
		public void SetColsArray(int index, CT_Cols newCols)
		{
			if (this.colsField == null)
			{
				this.colsField = new List<CT_Cols>();
			}
			else
			{
				this.colsField.Clear();
			}
			this.colsField.Insert(index, newCols);
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x00044766 File Offset: 0x00042966
		public CT_Cols GetColsArray(int index)
		{
			if (this.colsField == null)
			{
				this.colsField = new List<CT_Cols>();
				this.colsField.Add(new CT_Cols());
			}
			return this.colsField[index];
		}

		// Token: 0x06001C69 RID: 7273 RVA: 0x00044797 File Offset: 0x00042997
		public List<CT_Cols> GetColsList()
		{
			return this.colsField;
		}

		// Token: 0x06001C6A RID: 7274 RVA: 0x0004479F File Offset: 0x0004299F
		public bool IsSetPageMargins()
		{
			return this.pageMarginsField != null;
		}

		// Token: 0x06001C6B RID: 7275 RVA: 0x000447AD File Offset: 0x000429AD
		public bool IsSetHyperLinks()
		{
			return this.hyperlinksField != null;
		}

		// Token: 0x06001C6C RID: 7276 RVA: 0x000447BB File Offset: 0x000429BB
		public bool IsSetSheetPr()
		{
			return this.sheetPrField != null;
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x000447C9 File Offset: 0x000429C9
		public int SizeOfConditionalFormattingArray()
		{
			if (this.conditionalFormattingField != null)
			{
				return this.conditionalFormatting.Count;
			}
			return 0;
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x000447E0 File Offset: 0x000429E0
		public void UnsetSheetProtection()
		{
			this.sheetProtectionField = null;
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x000447E9 File Offset: 0x000429E9
		public CT_SheetFormatPr AddNewSheetFormatPr()
		{
			this.sheetFormatPrField = new CT_SheetFormatPr();
			return this.sheetFormatPrField;
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x000447FC File Offset: 0x000429FC
		public CT_SheetCalcPr AddNewSheetCalcPr()
		{
			this.sheetCalcPrField = new CT_SheetCalcPr();
			return this.sheetCalcPrField;
		}

		// Token: 0x06001C71 RID: 7281 RVA: 0x0004480F File Offset: 0x00042A0F
		public CT_SheetPr AddNewSheetPr()
		{
			this.sheetPrField = new CT_SheetPr();
			return this.sheetPrField;
		}

		// Token: 0x06001C72 RID: 7282 RVA: 0x00044822 File Offset: 0x00042A22
		public CT_SheetDimension AddNewDimension()
		{
			this.dimensionField = new CT_SheetDimension();
			return this.dimensionField;
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x00044835 File Offset: 0x00042A35
		public CT_SheetData AddNewSheetData()
		{
			this.sheetDataField = new CT_SheetData();
			return this.sheetDataField;
		}

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x06001C74 RID: 7284 RVA: 0x00044848 File Offset: 0x00042A48
		// (set) Token: 0x06001C75 RID: 7285 RVA: 0x00044850 File Offset: 0x00042A50
		[XmlElement("sheetPr")]
		public CT_SheetPr sheetPr
		{
			get
			{
				return this.sheetPrField;
			}
			set
			{
				this.sheetPrField = value;
			}
		}

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x06001C76 RID: 7286 RVA: 0x00044859 File Offset: 0x00042A59
		// (set) Token: 0x06001C77 RID: 7287 RVA: 0x00044861 File Offset: 0x00042A61
		[XmlElement]
		public CT_SheetDimension dimension
		{
			get
			{
				return this.dimensionField;
			}
			set
			{
				this.dimensionField = value;
			}
		}

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x06001C78 RID: 7288 RVA: 0x0004486A File Offset: 0x00042A6A
		// (set) Token: 0x06001C79 RID: 7289 RVA: 0x00044872 File Offset: 0x00042A72
		[XmlElement]
		public CT_SheetViews sheetViews
		{
			get
			{
				return this.sheetViewsField;
			}
			set
			{
				this.sheetViewsField = value;
			}
		}

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x06001C7A RID: 7290 RVA: 0x0004487B File Offset: 0x00042A7B
		// (set) Token: 0x06001C7B RID: 7291 RVA: 0x00044883 File Offset: 0x00042A83
		[XmlElement]
		public CT_SheetFormatPr sheetFormatPr
		{
			get
			{
				return this.sheetFormatPrField;
			}
			set
			{
				this.sheetFormatPrField = value;
			}
		}

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06001C7C RID: 7292 RVA: 0x0004488C File Offset: 0x00042A8C
		// (set) Token: 0x06001C7D RID: 7293 RVA: 0x00044894 File Offset: 0x00042A94
		[XmlElement("cols")]
		public List<CT_Cols> cols
		{
			get
			{
				return this.colsField;
			}
			set
			{
				this.colsField = value;
			}
		}

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06001C7E RID: 7294 RVA: 0x0004489D File Offset: 0x00042A9D
		// (set) Token: 0x06001C7F RID: 7295 RVA: 0x000448A5 File Offset: 0x00042AA5
		[XmlElement("sheetData", IsNullable = false)]
		public CT_SheetData sheetData
		{
			get
			{
				return this.sheetDataField;
			}
			set
			{
				this.sheetDataField = value;
			}
		}

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x06001C80 RID: 7296 RVA: 0x000448AE File Offset: 0x00042AAE
		// (set) Token: 0x06001C81 RID: 7297 RVA: 0x000448B6 File Offset: 0x00042AB6
		[XmlElement]
		public CT_SheetCalcPr sheetCalcPr
		{
			get
			{
				return this.sheetCalcPrField;
			}
			set
			{
				this.sheetCalcPrField = value;
			}
		}

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x06001C82 RID: 7298 RVA: 0x000448BF File Offset: 0x00042ABF
		// (set) Token: 0x06001C83 RID: 7299 RVA: 0x000448C7 File Offset: 0x00042AC7
		[XmlElement]
		public CT_SheetProtection sheetProtection
		{
			get
			{
				return this.sheetProtectionField;
			}
			set
			{
				this.sheetProtectionField = value;
			}
		}

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x06001C84 RID: 7300 RVA: 0x000448D0 File Offset: 0x00042AD0
		// (set) Token: 0x06001C85 RID: 7301 RVA: 0x000448D8 File Offset: 0x00042AD8
		[XmlElement]
		public CT_ProtectedRanges protectedRanges
		{
			get
			{
				return this.protectedRangesField;
			}
			set
			{
				this.protectedRangesField = value;
			}
		}

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06001C86 RID: 7302 RVA: 0x000448E1 File Offset: 0x00042AE1
		// (set) Token: 0x06001C87 RID: 7303 RVA: 0x000448E9 File Offset: 0x00042AE9
		public CT_Scenarios scenarios
		{
			get
			{
				return this.scenariosField;
			}
			set
			{
				this.scenariosField = value;
			}
		}

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06001C88 RID: 7304 RVA: 0x000448F2 File Offset: 0x00042AF2
		// (set) Token: 0x06001C89 RID: 7305 RVA: 0x000448FA File Offset: 0x00042AFA
		public CT_AutoFilter autoFilter
		{
			get
			{
				return this.autoFilterField;
			}
			set
			{
				this.autoFilterField = value;
			}
		}

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06001C8A RID: 7306 RVA: 0x00044903 File Offset: 0x00042B03
		// (set) Token: 0x06001C8B RID: 7307 RVA: 0x0004490B File Offset: 0x00042B0B
		public CT_SortState sortState
		{
			get
			{
				return this.sortStateField;
			}
			set
			{
				this.sortStateField = value;
			}
		}

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06001C8C RID: 7308 RVA: 0x00044914 File Offset: 0x00042B14
		// (set) Token: 0x06001C8D RID: 7309 RVA: 0x0004491C File Offset: 0x00042B1C
		public CT_DataConsolidate dataConsolidate
		{
			get
			{
				return this.dataConsolidateField;
			}
			set
			{
				this.dataConsolidateField = value;
			}
		}

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06001C8E RID: 7310 RVA: 0x00044925 File Offset: 0x00042B25
		// (set) Token: 0x06001C8F RID: 7311 RVA: 0x0004492D File Offset: 0x00042B2D
		[XmlElement]
		public CT_CustomSheetViews customSheetViews
		{
			get
			{
				return this.customSheetViewsField;
			}
			set
			{
				this.customSheetViewsField = value;
			}
		}

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06001C90 RID: 7312 RVA: 0x00044936 File Offset: 0x00042B36
		// (set) Token: 0x06001C91 RID: 7313 RVA: 0x0004493E File Offset: 0x00042B3E
		[XmlElement]
		public CT_MergeCells mergeCells
		{
			get
			{
				return this.mergeCellsField;
			}
			set
			{
				this.mergeCellsField = value;
			}
		}

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06001C92 RID: 7314 RVA: 0x00044947 File Offset: 0x00042B47
		// (set) Token: 0x06001C93 RID: 7315 RVA: 0x0004494F File Offset: 0x00042B4F
		[XmlElement]
		public CT_PhoneticPr phoneticPr
		{
			get
			{
				return this.phoneticPrField;
			}
			set
			{
				this.phoneticPrField = value;
			}
		}

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06001C94 RID: 7316 RVA: 0x00044958 File Offset: 0x00042B58
		// (set) Token: 0x06001C95 RID: 7317 RVA: 0x00044973 File Offset: 0x00042B73
		[XmlElement]
		public List<CT_ConditionalFormatting> conditionalFormatting
		{
			get
			{
				if (this.conditionalFormattingField == null)
				{
					this.conditionalFormattingField = new List<CT_ConditionalFormatting>();
				}
				return this.conditionalFormattingField;
			}
			set
			{
				this.conditionalFormattingField = value;
			}
		}

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06001C96 RID: 7318 RVA: 0x0004497C File Offset: 0x00042B7C
		// (set) Token: 0x06001C97 RID: 7319 RVA: 0x00044984 File Offset: 0x00042B84
		[XmlElement]
		public CT_DataValidations dataValidations
		{
			get
			{
				return this.dataValidationsField;
			}
			set
			{
				this.dataValidationsField = value;
			}
		}

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x06001C98 RID: 7320 RVA: 0x0004498D File Offset: 0x00042B8D
		// (set) Token: 0x06001C99 RID: 7321 RVA: 0x00044995 File Offset: 0x00042B95
		[XmlElement]
		public CT_Hyperlinks hyperlinks
		{
			get
			{
				return this.hyperlinksField;
			}
			set
			{
				this.hyperlinksField = value;
			}
		}

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x06001C9A RID: 7322 RVA: 0x0004499E File Offset: 0x00042B9E
		// (set) Token: 0x06001C9B RID: 7323 RVA: 0x000449A6 File Offset: 0x00042BA6
		[XmlElement]
		public CT_PrintOptions printOptions
		{
			get
			{
				return this.printOptionsField;
			}
			set
			{
				this.printOptionsField = value;
			}
		}

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06001C9C RID: 7324 RVA: 0x000449AF File Offset: 0x00042BAF
		// (set) Token: 0x06001C9D RID: 7325 RVA: 0x000449B7 File Offset: 0x00042BB7
		[XmlElement]
		public CT_PageMargins pageMargins
		{
			get
			{
				return this.pageMarginsField;
			}
			set
			{
				this.pageMarginsField = value;
			}
		}

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06001C9E RID: 7326 RVA: 0x000449C0 File Offset: 0x00042BC0
		// (set) Token: 0x06001C9F RID: 7327 RVA: 0x000449C8 File Offset: 0x00042BC8
		[XmlElement]
		public CT_PageSetup pageSetup
		{
			get
			{
				return this.pageSetupField;
			}
			set
			{
				this.pageSetupField = value;
			}
		}

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06001CA0 RID: 7328 RVA: 0x000449D1 File Offset: 0x00042BD1
		// (set) Token: 0x06001CA1 RID: 7329 RVA: 0x000449D9 File Offset: 0x00042BD9
		[XmlElement]
		public CT_HeaderFooter headerFooter
		{
			get
			{
				return this.headerFooterField;
			}
			set
			{
				this.headerFooterField = value;
			}
		}

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06001CA2 RID: 7330 RVA: 0x000449E2 File Offset: 0x00042BE2
		// (set) Token: 0x06001CA3 RID: 7331 RVA: 0x000449EA File Offset: 0x00042BEA
		[XmlElement]
		public CT_PageBreak rowBreaks
		{
			get
			{
				return this.rowBreaksField;
			}
			set
			{
				this.rowBreaksField = value;
			}
		}

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x06001CA4 RID: 7332 RVA: 0x000449F3 File Offset: 0x00042BF3
		// (set) Token: 0x06001CA5 RID: 7333 RVA: 0x000449FB File Offset: 0x00042BFB
		[XmlElement]
		public CT_PageBreak colBreaks
		{
			get
			{
				return this.colBreaksField;
			}
			set
			{
				this.colBreaksField = value;
			}
		}

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x06001CA6 RID: 7334 RVA: 0x00044A04 File Offset: 0x00042C04
		// (set) Token: 0x06001CA7 RID: 7335 RVA: 0x00044A0C File Offset: 0x00042C0C
		[XmlElement]
		public CT_CustomProperties customProperties
		{
			get
			{
				return this.customPropertiesField;
			}
			set
			{
				this.customPropertiesField = value;
			}
		}

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x06001CA8 RID: 7336 RVA: 0x00044A15 File Offset: 0x00042C15
		// (set) Token: 0x06001CA9 RID: 7337 RVA: 0x00044A1D File Offset: 0x00042C1D
		[XmlElement]
		public CT_CellWatches cellWatches
		{
			get
			{
				return this.cellWatchesField;
			}
			set
			{
				this.cellWatchesField = value;
			}
		}

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x06001CAA RID: 7338 RVA: 0x00044A26 File Offset: 0x00042C26
		// (set) Token: 0x06001CAB RID: 7339 RVA: 0x00044A2E File Offset: 0x00042C2E
		[XmlElement]
		public CT_IgnoredErrors ignoredErrors
		{
			get
			{
				return this.ignoredErrorsField;
			}
			set
			{
				this.ignoredErrorsField = value;
			}
		}

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x06001CAC RID: 7340 RVA: 0x00044A37 File Offset: 0x00042C37
		// (set) Token: 0x06001CAD RID: 7341 RVA: 0x00044A3F File Offset: 0x00042C3F
		[XmlElement]
		public CT_CellSmartTags smartTags
		{
			get
			{
				return this.smartTagsField;
			}
			set
			{
				this.smartTagsField = value;
			}
		}

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06001CAE RID: 7342 RVA: 0x00044A48 File Offset: 0x00042C48
		// (set) Token: 0x06001CAF RID: 7343 RVA: 0x00044A50 File Offset: 0x00042C50
		[XmlElement]
		public CT_Drawing drawing
		{
			get
			{
				return this.drawingField;
			}
			set
			{
				this.drawingField = value;
			}
		}

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x06001CB0 RID: 7344 RVA: 0x00044A59 File Offset: 0x00042C59
		// (set) Token: 0x06001CB1 RID: 7345 RVA: 0x00044A61 File Offset: 0x00042C61
		[XmlElement]
		public CT_LegacyDrawing legacyDrawing
		{
			get
			{
				return this.legacyDrawingField;
			}
			set
			{
				this.legacyDrawingField = value;
			}
		}

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x06001CB2 RID: 7346 RVA: 0x00044A6A File Offset: 0x00042C6A
		// (set) Token: 0x06001CB3 RID: 7347 RVA: 0x00044A72 File Offset: 0x00042C72
		[XmlElement]
		public CT_LegacyDrawing legacyDrawingHF
		{
			get
			{
				return this.legacyDrawingHFField;
			}
			set
			{
				this.legacyDrawingHFField = value;
			}
		}

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06001CB4 RID: 7348 RVA: 0x00044A7B File Offset: 0x00042C7B
		// (set) Token: 0x06001CB5 RID: 7349 RVA: 0x00044A83 File Offset: 0x00042C83
		[XmlElement]
		public CT_SheetBackgroundPicture picture
		{
			get
			{
				return this.pictureField;
			}
			set
			{
				this.pictureField = value;
			}
		}

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x06001CB6 RID: 7350 RVA: 0x00044A8C File Offset: 0x00042C8C
		// (set) Token: 0x06001CB7 RID: 7351 RVA: 0x00044A94 File Offset: 0x00042C94
		[XmlElement]
		public CT_OleObjects oleObjects
		{
			get
			{
				return this.oleObjectsField;
			}
			set
			{
				this.oleObjectsField = value;
			}
		}

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x06001CB8 RID: 7352 RVA: 0x00044A9D File Offset: 0x00042C9D
		// (set) Token: 0x06001CB9 RID: 7353 RVA: 0x00044AA5 File Offset: 0x00042CA5
		[XmlElement]
		public CT_Controls controls
		{
			get
			{
				return this.controlsField;
			}
			set
			{
				this.controlsField = value;
			}
		}

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06001CBA RID: 7354 RVA: 0x00044AAE File Offset: 0x00042CAE
		// (set) Token: 0x06001CBB RID: 7355 RVA: 0x00044AB6 File Offset: 0x00042CB6
		[XmlElement]
		public CT_WebPublishItems webPublishItems
		{
			get
			{
				return this.webPublishItemsField;
			}
			set
			{
				this.webPublishItemsField = value;
			}
		}

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x06001CBC RID: 7356 RVA: 0x00044ABF File Offset: 0x00042CBF
		// (set) Token: 0x06001CBD RID: 7357 RVA: 0x00044AC7 File Offset: 0x00042CC7
		[XmlElement]
		public CT_TableParts tableParts
		{
			get
			{
				return this.tablePartsField;
			}
			set
			{
				this.tablePartsField = value;
			}
		}

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06001CBE RID: 7358 RVA: 0x00044AD0 File Offset: 0x00042CD0
		// (set) Token: 0x06001CBF RID: 7359 RVA: 0x00044AD8 File Offset: 0x00042CD8
		[XmlElement]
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

		// Token: 0x06001CC0 RID: 7360 RVA: 0x00044AE1 File Offset: 0x00042CE1
		public void UnsetPageSetup()
		{
			this.pageSetup = null;
		}

		// Token: 0x04000EA2 RID: 3746
		private CT_SheetPr sheetPrField;

		// Token: 0x04000EA3 RID: 3747
		private CT_SheetDimension dimensionField;

		// Token: 0x04000EA4 RID: 3748
		private CT_SheetViews sheetViewsField;

		// Token: 0x04000EA5 RID: 3749
		private CT_SheetFormatPr sheetFormatPrField;

		// Token: 0x04000EA6 RID: 3750
		private List<CT_Cols> colsField = new List<CT_Cols>();

		// Token: 0x04000EA7 RID: 3751
		private CT_SheetData sheetDataField = new CT_SheetData();

		// Token: 0x04000EA8 RID: 3752
		private CT_SheetCalcPr sheetCalcPrField;

		// Token: 0x04000EA9 RID: 3753
		private CT_SheetProtection sheetProtectionField;

		// Token: 0x04000EAA RID: 3754
		private CT_ProtectedRanges protectedRangesField;

		// Token: 0x04000EAB RID: 3755
		private CT_Scenarios scenariosField;

		// Token: 0x04000EAC RID: 3756
		private CT_AutoFilter autoFilterField;

		// Token: 0x04000EAD RID: 3757
		private CT_SortState sortStateField;

		// Token: 0x04000EAE RID: 3758
		private CT_DataConsolidate dataConsolidateField;

		// Token: 0x04000EAF RID: 3759
		private CT_CustomSheetViews customSheetViewsField;

		// Token: 0x04000EB0 RID: 3760
		private CT_MergeCells mergeCellsField;

		// Token: 0x04000EB1 RID: 3761
		private CT_PhoneticPr phoneticPrField;

		// Token: 0x04000EB2 RID: 3762
		private List<CT_ConditionalFormatting> conditionalFormattingField;

		// Token: 0x04000EB3 RID: 3763
		private CT_DataValidations dataValidationsField;

		// Token: 0x04000EB4 RID: 3764
		private CT_Hyperlinks hyperlinksField;

		// Token: 0x04000EB5 RID: 3765
		private CT_PrintOptions printOptionsField;

		// Token: 0x04000EB6 RID: 3766
		private CT_PageMargins pageMarginsField;

		// Token: 0x04000EB7 RID: 3767
		private CT_PageSetup pageSetupField;

		// Token: 0x04000EB8 RID: 3768
		private CT_HeaderFooter headerFooterField;

		// Token: 0x04000EB9 RID: 3769
		private CT_PageBreak rowBreaksField;

		// Token: 0x04000EBA RID: 3770
		private CT_PageBreak colBreaksField;

		// Token: 0x04000EBB RID: 3771
		private CT_CustomProperties customPropertiesField;

		// Token: 0x04000EBC RID: 3772
		private CT_CellWatches cellWatchesField;

		// Token: 0x04000EBD RID: 3773
		private CT_IgnoredErrors ignoredErrorsField;

		// Token: 0x04000EBE RID: 3774
		private CT_CellSmartTags smartTagsField;

		// Token: 0x04000EBF RID: 3775
		private CT_Drawing drawingField;

		// Token: 0x04000EC0 RID: 3776
		private CT_LegacyDrawing legacyDrawingField;

		// Token: 0x04000EC1 RID: 3777
		private CT_LegacyDrawing legacyDrawingHFField;

		// Token: 0x04000EC2 RID: 3778
		private CT_SheetBackgroundPicture pictureField;

		// Token: 0x04000EC3 RID: 3779
		private CT_OleObjects oleObjectsField;

		// Token: 0x04000EC4 RID: 3780
		private CT_Controls controlsField;

		// Token: 0x04000EC5 RID: 3781
		private CT_WebPublishItems webPublishItemsField;

		// Token: 0x04000EC6 RID: 3782
		private CT_TableParts tablePartsField;

		// Token: 0x04000EC7 RID: 3783
		private CT_ExtensionList extLstField;
	}
}

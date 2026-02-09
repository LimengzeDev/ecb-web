using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200052C RID: 1324
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Macrosheet
	{
		// Token: 0x060034AC RID: 13484 RVA: 0x00084490 File Offset: 0x00082690
		public CT_Macrosheet()
		{
			this.extLstField = new CT_ExtensionList();
			this.oleObjectsField = new List<CT_OleObject>();
			this.pictureField = new CT_SheetBackgroundPicture();
			this.legacyDrawingHFField = new CT_LegacyDrawing();
			this.legacyDrawingField = new CT_LegacyDrawing();
			this.drawingField = new CT_Drawing();
			this.customPropertiesField = new List<CT_CustomProperty>();
			this.colBreaksField = new CT_PageBreak();
			this.rowBreaksField = new CT_PageBreak();
			this.headerFooterField = new CT_HeaderFooter();
			this.pageSetupField = new CT_PageSetup();
			this.pageMarginsField = new CT_PageMargins();
			this.printOptionsField = new CT_PrintOptions();
			this.conditionalFormattingField = new List<CT_ConditionalFormatting>();
			this.phoneticPrField = new CT_PhoneticPr();
			this.customSheetViewsField = new List<CT_CustomSheetView>();
			this.dataConsolidateField = new CT_DataConsolidate();
			this.sortStateField = new CT_SortState();
			this.autoFilterField = new CT_AutoFilter();
			this.sheetProtectionField = new CT_SheetProtection();
			this.sheetDataField = new List<CT_Row>();
			this.colsField = new List<CT_Col>();
			this.sheetFormatPrField = new CT_SheetFormatPr();
			this.sheetViewsField = new CT_SheetViews();
			this.dimensionField = new CT_SheetDimension();
			this.sheetPrField = new CT_SheetPr();
		}

		// Token: 0x17001357 RID: 4951
		// (get) Token: 0x060034AD RID: 13485 RVA: 0x000845C1 File Offset: 0x000827C1
		// (set) Token: 0x060034AE RID: 13486 RVA: 0x000845C9 File Offset: 0x000827C9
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

		// Token: 0x17001358 RID: 4952
		// (get) Token: 0x060034AF RID: 13487 RVA: 0x000845D2 File Offset: 0x000827D2
		// (set) Token: 0x060034B0 RID: 13488 RVA: 0x000845DA File Offset: 0x000827DA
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

		// Token: 0x17001359 RID: 4953
		// (get) Token: 0x060034B1 RID: 13489 RVA: 0x000845E3 File Offset: 0x000827E3
		// (set) Token: 0x060034B2 RID: 13490 RVA: 0x000845EB File Offset: 0x000827EB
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

		// Token: 0x1700135A RID: 4954
		// (get) Token: 0x060034B3 RID: 13491 RVA: 0x000845F4 File Offset: 0x000827F4
		// (set) Token: 0x060034B4 RID: 13492 RVA: 0x000845FC File Offset: 0x000827FC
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

		// Token: 0x1700135B RID: 4955
		// (get) Token: 0x060034B5 RID: 13493 RVA: 0x00084605 File Offset: 0x00082805
		// (set) Token: 0x060034B6 RID: 13494 RVA: 0x0008460D File Offset: 0x0008280D
		[XmlArray(Order = 4)]
		[XmlArrayItem("col", typeof(CT_Col), IsNullable = false)]
		public List<CT_Col> cols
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

		// Token: 0x1700135C RID: 4956
		// (get) Token: 0x060034B7 RID: 13495 RVA: 0x00084616 File Offset: 0x00082816
		// (set) Token: 0x060034B8 RID: 13496 RVA: 0x0008461E File Offset: 0x0008281E
		[XmlArrayItem("row", IsNullable = false)]
		[XmlArray(Order = 5)]
		public List<CT_Row> sheetData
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

		// Token: 0x1700135D RID: 4957
		// (get) Token: 0x060034B9 RID: 13497 RVA: 0x00084627 File Offset: 0x00082827
		// (set) Token: 0x060034BA RID: 13498 RVA: 0x0008462F File Offset: 0x0008282F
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

		// Token: 0x1700135E RID: 4958
		// (get) Token: 0x060034BB RID: 13499 RVA: 0x00084638 File Offset: 0x00082838
		// (set) Token: 0x060034BC RID: 13500 RVA: 0x00084640 File Offset: 0x00082840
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

		// Token: 0x1700135F RID: 4959
		// (get) Token: 0x060034BD RID: 13501 RVA: 0x00084649 File Offset: 0x00082849
		// (set) Token: 0x060034BE RID: 13502 RVA: 0x00084651 File Offset: 0x00082851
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

		// Token: 0x17001360 RID: 4960
		// (get) Token: 0x060034BF RID: 13503 RVA: 0x0008465A File Offset: 0x0008285A
		// (set) Token: 0x060034C0 RID: 13504 RVA: 0x00084662 File Offset: 0x00082862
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

		// Token: 0x17001361 RID: 4961
		// (get) Token: 0x060034C1 RID: 13505 RVA: 0x0008466B File Offset: 0x0008286B
		// (set) Token: 0x060034C2 RID: 13506 RVA: 0x00084673 File Offset: 0x00082873
		[XmlArray(Order = 10)]
		[XmlArrayItem("customSheetView", IsNullable = false)]
		public List<CT_CustomSheetView> customSheetViews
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

		// Token: 0x17001362 RID: 4962
		// (get) Token: 0x060034C3 RID: 13507 RVA: 0x0008467C File Offset: 0x0008287C
		// (set) Token: 0x060034C4 RID: 13508 RVA: 0x00084684 File Offset: 0x00082884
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

		// Token: 0x17001363 RID: 4963
		// (get) Token: 0x060034C5 RID: 13509 RVA: 0x0008468D File Offset: 0x0008288D
		// (set) Token: 0x060034C6 RID: 13510 RVA: 0x00084695 File Offset: 0x00082895
		public List<CT_ConditionalFormatting> conditionalFormatting
		{
			get
			{
				return this.conditionalFormattingField;
			}
			set
			{
				this.conditionalFormattingField = value;
			}
		}

		// Token: 0x17001364 RID: 4964
		// (get) Token: 0x060034C7 RID: 13511 RVA: 0x0008469E File Offset: 0x0008289E
		// (set) Token: 0x060034C8 RID: 13512 RVA: 0x000846A6 File Offset: 0x000828A6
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

		// Token: 0x17001365 RID: 4965
		// (get) Token: 0x060034C9 RID: 13513 RVA: 0x000846AF File Offset: 0x000828AF
		// (set) Token: 0x060034CA RID: 13514 RVA: 0x000846B7 File Offset: 0x000828B7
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

		// Token: 0x17001366 RID: 4966
		// (get) Token: 0x060034CB RID: 13515 RVA: 0x000846C0 File Offset: 0x000828C0
		// (set) Token: 0x060034CC RID: 13516 RVA: 0x000846C8 File Offset: 0x000828C8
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

		// Token: 0x17001367 RID: 4967
		// (get) Token: 0x060034CD RID: 13517 RVA: 0x000846D1 File Offset: 0x000828D1
		// (set) Token: 0x060034CE RID: 13518 RVA: 0x000846D9 File Offset: 0x000828D9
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

		// Token: 0x17001368 RID: 4968
		// (get) Token: 0x060034CF RID: 13519 RVA: 0x000846E2 File Offset: 0x000828E2
		// (set) Token: 0x060034D0 RID: 13520 RVA: 0x000846EA File Offset: 0x000828EA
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

		// Token: 0x17001369 RID: 4969
		// (get) Token: 0x060034D1 RID: 13521 RVA: 0x000846F3 File Offset: 0x000828F3
		// (set) Token: 0x060034D2 RID: 13522 RVA: 0x000846FB File Offset: 0x000828FB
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

		// Token: 0x1700136A RID: 4970
		// (get) Token: 0x060034D3 RID: 13523 RVA: 0x00084704 File Offset: 0x00082904
		// (set) Token: 0x060034D4 RID: 13524 RVA: 0x0008470C File Offset: 0x0008290C
		[XmlArray(Order = 19)]
		[XmlArrayItem("customPr", IsNullable = false)]
		public List<CT_CustomProperty> customProperties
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

		// Token: 0x1700136B RID: 4971
		// (get) Token: 0x060034D5 RID: 13525 RVA: 0x00084715 File Offset: 0x00082915
		// (set) Token: 0x060034D6 RID: 13526 RVA: 0x0008471D File Offset: 0x0008291D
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

		// Token: 0x1700136C RID: 4972
		// (get) Token: 0x060034D7 RID: 13527 RVA: 0x00084726 File Offset: 0x00082926
		// (set) Token: 0x060034D8 RID: 13528 RVA: 0x0008472E File Offset: 0x0008292E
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

		// Token: 0x1700136D RID: 4973
		// (get) Token: 0x060034D9 RID: 13529 RVA: 0x00084737 File Offset: 0x00082937
		// (set) Token: 0x060034DA RID: 13530 RVA: 0x0008473F File Offset: 0x0008293F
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

		// Token: 0x1700136E RID: 4974
		// (get) Token: 0x060034DB RID: 13531 RVA: 0x00084748 File Offset: 0x00082948
		// (set) Token: 0x060034DC RID: 13532 RVA: 0x00084750 File Offset: 0x00082950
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

		// Token: 0x1700136F RID: 4975
		// (get) Token: 0x060034DD RID: 13533 RVA: 0x00084759 File Offset: 0x00082959
		// (set) Token: 0x060034DE RID: 13534 RVA: 0x00084761 File Offset: 0x00082961
		[XmlArrayItem("oleObject", IsNullable = false)]
		[XmlArray(Order = 24)]
		public List<CT_OleObject> oleObjects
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

		// Token: 0x17001370 RID: 4976
		// (get) Token: 0x060034DF RID: 13535 RVA: 0x0008476A File Offset: 0x0008296A
		// (set) Token: 0x060034E0 RID: 13536 RVA: 0x00084772 File Offset: 0x00082972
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

		// Token: 0x0400217E RID: 8574
		private CT_SheetPr sheetPrField;

		// Token: 0x0400217F RID: 8575
		private CT_SheetDimension dimensionField;

		// Token: 0x04002180 RID: 8576
		private CT_SheetViews sheetViewsField;

		// Token: 0x04002181 RID: 8577
		private CT_SheetFormatPr sheetFormatPrField;

		// Token: 0x04002182 RID: 8578
		private List<CT_Col> colsField;

		// Token: 0x04002183 RID: 8579
		private List<CT_Row> sheetDataField;

		// Token: 0x04002184 RID: 8580
		private CT_SheetProtection sheetProtectionField;

		// Token: 0x04002185 RID: 8581
		private CT_AutoFilter autoFilterField;

		// Token: 0x04002186 RID: 8582
		private CT_SortState sortStateField;

		// Token: 0x04002187 RID: 8583
		private CT_DataConsolidate dataConsolidateField;

		// Token: 0x04002188 RID: 8584
		private List<CT_CustomSheetView> customSheetViewsField;

		// Token: 0x04002189 RID: 8585
		private CT_PhoneticPr phoneticPrField;

		// Token: 0x0400218A RID: 8586
		private List<CT_ConditionalFormatting> conditionalFormattingField;

		// Token: 0x0400218B RID: 8587
		private CT_PrintOptions printOptionsField;

		// Token: 0x0400218C RID: 8588
		private CT_PageMargins pageMarginsField;

		// Token: 0x0400218D RID: 8589
		private CT_PageSetup pageSetupField;

		// Token: 0x0400218E RID: 8590
		private CT_HeaderFooter headerFooterField;

		// Token: 0x0400218F RID: 8591
		private CT_PageBreak rowBreaksField;

		// Token: 0x04002190 RID: 8592
		private CT_PageBreak colBreaksField;

		// Token: 0x04002191 RID: 8593
		private List<CT_CustomProperty> customPropertiesField;

		// Token: 0x04002192 RID: 8594
		private CT_Drawing drawingField;

		// Token: 0x04002193 RID: 8595
		private CT_LegacyDrawing legacyDrawingField;

		// Token: 0x04002194 RID: 8596
		private CT_LegacyDrawing legacyDrawingHFField;

		// Token: 0x04002195 RID: 8597
		private CT_SheetBackgroundPicture pictureField;

		// Token: 0x04002196 RID: 8598
		private List<CT_OleObject> oleObjectsField;

		// Token: 0x04002197 RID: 8599
		private CT_ExtensionList extLstField;
	}
}

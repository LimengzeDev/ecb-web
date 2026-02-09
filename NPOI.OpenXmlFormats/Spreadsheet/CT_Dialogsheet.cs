using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200052B RID: 1323
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Dialogsheet
	{
		// Token: 0x17001349 RID: 4937
		// (get) Token: 0x0600348F RID: 13455 RVA: 0x00084398 File Offset: 0x00082598
		// (set) Token: 0x06003490 RID: 13456 RVA: 0x000843A0 File Offset: 0x000825A0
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

		// Token: 0x1700134A RID: 4938
		// (get) Token: 0x06003491 RID: 13457 RVA: 0x000843A9 File Offset: 0x000825A9
		// (set) Token: 0x06003492 RID: 13458 RVA: 0x000843B1 File Offset: 0x000825B1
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

		// Token: 0x1700134B RID: 4939
		// (get) Token: 0x06003493 RID: 13459 RVA: 0x000843BA File Offset: 0x000825BA
		// (set) Token: 0x06003494 RID: 13460 RVA: 0x000843C2 File Offset: 0x000825C2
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

		// Token: 0x1700134C RID: 4940
		// (get) Token: 0x06003495 RID: 13461 RVA: 0x000843CB File Offset: 0x000825CB
		// (set) Token: 0x06003496 RID: 13462 RVA: 0x000843D3 File Offset: 0x000825D3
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

		// Token: 0x1700134D RID: 4941
		// (get) Token: 0x06003497 RID: 13463 RVA: 0x000843DC File Offset: 0x000825DC
		// (set) Token: 0x06003498 RID: 13464 RVA: 0x000843E4 File Offset: 0x000825E4
		[XmlArray(Order = 4)]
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

		// Token: 0x1700134E RID: 4942
		// (get) Token: 0x06003499 RID: 13465 RVA: 0x000843ED File Offset: 0x000825ED
		// (set) Token: 0x0600349A RID: 13466 RVA: 0x000843F5 File Offset: 0x000825F5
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

		// Token: 0x1700134F RID: 4943
		// (get) Token: 0x0600349B RID: 13467 RVA: 0x000843FE File Offset: 0x000825FE
		// (set) Token: 0x0600349C RID: 13468 RVA: 0x00084406 File Offset: 0x00082606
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

		// Token: 0x17001350 RID: 4944
		// (get) Token: 0x0600349D RID: 13469 RVA: 0x0008440F File Offset: 0x0008260F
		// (set) Token: 0x0600349E RID: 13470 RVA: 0x00084417 File Offset: 0x00082617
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

		// Token: 0x17001351 RID: 4945
		// (get) Token: 0x0600349F RID: 13471 RVA: 0x00084420 File Offset: 0x00082620
		// (set) Token: 0x060034A0 RID: 13472 RVA: 0x00084428 File Offset: 0x00082628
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

		// Token: 0x17001352 RID: 4946
		// (get) Token: 0x060034A1 RID: 13473 RVA: 0x00084431 File Offset: 0x00082631
		// (set) Token: 0x060034A2 RID: 13474 RVA: 0x00084439 File Offset: 0x00082639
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

		// Token: 0x17001353 RID: 4947
		// (get) Token: 0x060034A3 RID: 13475 RVA: 0x00084442 File Offset: 0x00082642
		// (set) Token: 0x060034A4 RID: 13476 RVA: 0x0008444A File Offset: 0x0008264A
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

		// Token: 0x17001354 RID: 4948
		// (get) Token: 0x060034A5 RID: 13477 RVA: 0x00084453 File Offset: 0x00082653
		// (set) Token: 0x060034A6 RID: 13478 RVA: 0x0008445B File Offset: 0x0008265B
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

		// Token: 0x17001355 RID: 4949
		// (get) Token: 0x060034A7 RID: 13479 RVA: 0x00084464 File Offset: 0x00082664
		// (set) Token: 0x060034A8 RID: 13480 RVA: 0x0008446C File Offset: 0x0008266C
		[XmlArrayItem("oleObject", IsNullable = false)]
		[XmlArray(Order = 12)]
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

		// Token: 0x17001356 RID: 4950
		// (get) Token: 0x060034A9 RID: 13481 RVA: 0x00084475 File Offset: 0x00082675
		// (set) Token: 0x060034AA RID: 13482 RVA: 0x0008447D File Offset: 0x0008267D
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

		// Token: 0x04002170 RID: 8560
		private CT_SheetPr sheetPrField;

		// Token: 0x04002171 RID: 8561
		private CT_SheetViews sheetViewsField;

		// Token: 0x04002172 RID: 8562
		private CT_SheetFormatPr sheetFormatPrField;

		// Token: 0x04002173 RID: 8563
		private CT_SheetProtection sheetProtectionField;

		// Token: 0x04002174 RID: 8564
		private List<CT_CustomSheetView> customSheetViewsField;

		// Token: 0x04002175 RID: 8565
		private CT_PrintOptions printOptionsField;

		// Token: 0x04002176 RID: 8566
		private CT_PageMargins pageMarginsField;

		// Token: 0x04002177 RID: 8567
		private CT_PageSetup pageSetupField;

		// Token: 0x04002178 RID: 8568
		private CT_HeaderFooter headerFooterField;

		// Token: 0x04002179 RID: 8569
		private CT_Drawing drawingField;

		// Token: 0x0400217A RID: 8570
		private CT_LegacyDrawing legacyDrawingField;

		// Token: 0x0400217B RID: 8571
		private CT_LegacyDrawing legacyDrawingHFField;

		// Token: 0x0400217C RID: 8572
		private List<CT_OleObject> oleObjectsField;

		// Token: 0x0400217D RID: 8573
		private CT_ExtensionList extLstField;
	}
}

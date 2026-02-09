using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000538 RID: 1336
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_MetadataType
	{
		// Token: 0x06003521 RID: 13601 RVA: 0x000852A8 File Offset: 0x000834A8
		public CT_MetadataType()
		{
			this.ghostRowField = false;
			this.ghostColField = false;
			this.editField = false;
			this.deleteField = false;
			this.copyField = false;
			this.pasteAllField = false;
			this.pasteFormulasField = false;
			this.pasteValuesField = false;
			this.pasteFormatsField = false;
			this.pasteCommentsField = false;
			this.pasteDataValidationField = false;
			this.pasteBordersField = false;
			this.pasteColWidthsField = false;
			this.pasteNumberFormatsField = false;
			this.mergeField = false;
			this.splitFirstField = false;
			this.splitAllField = false;
			this.rowColShiftField = false;
			this.clearAllField = false;
			this.clearFormatsField = false;
			this.clearContentsField = false;
			this.clearCommentsField = false;
			this.assignField = false;
			this.coerceField = false;
			this.adjustField = false;
			this.cellMetaField = false;
		}

		// Token: 0x17001383 RID: 4995
		// (get) Token: 0x06003522 RID: 13602 RVA: 0x00085371 File Offset: 0x00083571
		// (set) Token: 0x06003523 RID: 13603 RVA: 0x00085379 File Offset: 0x00083579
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

		// Token: 0x17001384 RID: 4996
		// (get) Token: 0x06003524 RID: 13604 RVA: 0x00085382 File Offset: 0x00083582
		// (set) Token: 0x06003525 RID: 13605 RVA: 0x0008538A File Offset: 0x0008358A
		public uint minSupportedVersion
		{
			get
			{
				return this.minSupportedVersionField;
			}
			set
			{
				this.minSupportedVersionField = value;
			}
		}

		// Token: 0x17001385 RID: 4997
		// (get) Token: 0x06003526 RID: 13606 RVA: 0x00085393 File Offset: 0x00083593
		// (set) Token: 0x06003527 RID: 13607 RVA: 0x0008539B File Offset: 0x0008359B
		[DefaultValue(false)]
		public bool ghostRow
		{
			get
			{
				return this.ghostRowField;
			}
			set
			{
				this.ghostRowField = value;
			}
		}

		// Token: 0x17001386 RID: 4998
		// (get) Token: 0x06003528 RID: 13608 RVA: 0x000853A4 File Offset: 0x000835A4
		// (set) Token: 0x06003529 RID: 13609 RVA: 0x000853AC File Offset: 0x000835AC
		[DefaultValue(false)]
		public bool ghostCol
		{
			get
			{
				return this.ghostColField;
			}
			set
			{
				this.ghostColField = value;
			}
		}

		// Token: 0x17001387 RID: 4999
		// (get) Token: 0x0600352A RID: 13610 RVA: 0x000853B5 File Offset: 0x000835B5
		// (set) Token: 0x0600352B RID: 13611 RVA: 0x000853BD File Offset: 0x000835BD
		[DefaultValue(false)]
		public bool edit
		{
			get
			{
				return this.editField;
			}
			set
			{
				this.editField = value;
			}
		}

		// Token: 0x17001388 RID: 5000
		// (get) Token: 0x0600352C RID: 13612 RVA: 0x000853C6 File Offset: 0x000835C6
		// (set) Token: 0x0600352D RID: 13613 RVA: 0x000853CE File Offset: 0x000835CE
		[DefaultValue(false)]
		public bool delete
		{
			get
			{
				return this.deleteField;
			}
			set
			{
				this.deleteField = value;
			}
		}

		// Token: 0x17001389 RID: 5001
		// (get) Token: 0x0600352E RID: 13614 RVA: 0x000853D7 File Offset: 0x000835D7
		// (set) Token: 0x0600352F RID: 13615 RVA: 0x000853DF File Offset: 0x000835DF
		[DefaultValue(false)]
		public bool copy
		{
			get
			{
				return this.copyField;
			}
			set
			{
				this.copyField = value;
			}
		}

		// Token: 0x1700138A RID: 5002
		// (get) Token: 0x06003530 RID: 13616 RVA: 0x000853E8 File Offset: 0x000835E8
		// (set) Token: 0x06003531 RID: 13617 RVA: 0x000853F0 File Offset: 0x000835F0
		[DefaultValue(false)]
		public bool pasteAll
		{
			get
			{
				return this.pasteAllField;
			}
			set
			{
				this.pasteAllField = value;
			}
		}

		// Token: 0x1700138B RID: 5003
		// (get) Token: 0x06003532 RID: 13618 RVA: 0x000853F9 File Offset: 0x000835F9
		// (set) Token: 0x06003533 RID: 13619 RVA: 0x00085401 File Offset: 0x00083601
		[DefaultValue(false)]
		public bool pasteFormulas
		{
			get
			{
				return this.pasteFormulasField;
			}
			set
			{
				this.pasteFormulasField = value;
			}
		}

		// Token: 0x1700138C RID: 5004
		// (get) Token: 0x06003534 RID: 13620 RVA: 0x0008540A File Offset: 0x0008360A
		// (set) Token: 0x06003535 RID: 13621 RVA: 0x00085412 File Offset: 0x00083612
		[DefaultValue(false)]
		public bool pasteValues
		{
			get
			{
				return this.pasteValuesField;
			}
			set
			{
				this.pasteValuesField = value;
			}
		}

		// Token: 0x1700138D RID: 5005
		// (get) Token: 0x06003536 RID: 13622 RVA: 0x0008541B File Offset: 0x0008361B
		// (set) Token: 0x06003537 RID: 13623 RVA: 0x00085423 File Offset: 0x00083623
		[DefaultValue(false)]
		public bool pasteFormats
		{
			get
			{
				return this.pasteFormatsField;
			}
			set
			{
				this.pasteFormatsField = value;
			}
		}

		// Token: 0x1700138E RID: 5006
		// (get) Token: 0x06003538 RID: 13624 RVA: 0x0008542C File Offset: 0x0008362C
		// (set) Token: 0x06003539 RID: 13625 RVA: 0x00085434 File Offset: 0x00083634
		[DefaultValue(false)]
		public bool pasteComments
		{
			get
			{
				return this.pasteCommentsField;
			}
			set
			{
				this.pasteCommentsField = value;
			}
		}

		// Token: 0x1700138F RID: 5007
		// (get) Token: 0x0600353A RID: 13626 RVA: 0x0008543D File Offset: 0x0008363D
		// (set) Token: 0x0600353B RID: 13627 RVA: 0x00085445 File Offset: 0x00083645
		[DefaultValue(false)]
		public bool pasteDataValidation
		{
			get
			{
				return this.pasteDataValidationField;
			}
			set
			{
				this.pasteDataValidationField = value;
			}
		}

		// Token: 0x17001390 RID: 5008
		// (get) Token: 0x0600353C RID: 13628 RVA: 0x0008544E File Offset: 0x0008364E
		// (set) Token: 0x0600353D RID: 13629 RVA: 0x00085456 File Offset: 0x00083656
		[DefaultValue(false)]
		public bool pasteBorders
		{
			get
			{
				return this.pasteBordersField;
			}
			set
			{
				this.pasteBordersField = value;
			}
		}

		// Token: 0x17001391 RID: 5009
		// (get) Token: 0x0600353E RID: 13630 RVA: 0x0008545F File Offset: 0x0008365F
		// (set) Token: 0x0600353F RID: 13631 RVA: 0x00085467 File Offset: 0x00083667
		[DefaultValue(false)]
		public bool pasteColWidths
		{
			get
			{
				return this.pasteColWidthsField;
			}
			set
			{
				this.pasteColWidthsField = value;
			}
		}

		// Token: 0x17001392 RID: 5010
		// (get) Token: 0x06003540 RID: 13632 RVA: 0x00085470 File Offset: 0x00083670
		// (set) Token: 0x06003541 RID: 13633 RVA: 0x00085478 File Offset: 0x00083678
		[DefaultValue(false)]
		public bool pasteNumberFormats
		{
			get
			{
				return this.pasteNumberFormatsField;
			}
			set
			{
				this.pasteNumberFormatsField = value;
			}
		}

		// Token: 0x17001393 RID: 5011
		// (get) Token: 0x06003542 RID: 13634 RVA: 0x00085481 File Offset: 0x00083681
		// (set) Token: 0x06003543 RID: 13635 RVA: 0x00085489 File Offset: 0x00083689
		[DefaultValue(false)]
		public bool merge
		{
			get
			{
				return this.mergeField;
			}
			set
			{
				this.mergeField = value;
			}
		}

		// Token: 0x17001394 RID: 5012
		// (get) Token: 0x06003544 RID: 13636 RVA: 0x00085492 File Offset: 0x00083692
		// (set) Token: 0x06003545 RID: 13637 RVA: 0x0008549A File Offset: 0x0008369A
		[DefaultValue(false)]
		public bool splitFirst
		{
			get
			{
				return this.splitFirstField;
			}
			set
			{
				this.splitFirstField = value;
			}
		}

		// Token: 0x17001395 RID: 5013
		// (get) Token: 0x06003546 RID: 13638 RVA: 0x000854A3 File Offset: 0x000836A3
		// (set) Token: 0x06003547 RID: 13639 RVA: 0x000854AB File Offset: 0x000836AB
		[DefaultValue(false)]
		public bool splitAll
		{
			get
			{
				return this.splitAllField;
			}
			set
			{
				this.splitAllField = value;
			}
		}

		// Token: 0x17001396 RID: 5014
		// (get) Token: 0x06003548 RID: 13640 RVA: 0x000854B4 File Offset: 0x000836B4
		// (set) Token: 0x06003549 RID: 13641 RVA: 0x000854BC File Offset: 0x000836BC
		[DefaultValue(false)]
		public bool rowColShift
		{
			get
			{
				return this.rowColShiftField;
			}
			set
			{
				this.rowColShiftField = value;
			}
		}

		// Token: 0x17001397 RID: 5015
		// (get) Token: 0x0600354A RID: 13642 RVA: 0x000854C5 File Offset: 0x000836C5
		// (set) Token: 0x0600354B RID: 13643 RVA: 0x000854CD File Offset: 0x000836CD
		[DefaultValue(false)]
		public bool clearAll
		{
			get
			{
				return this.clearAllField;
			}
			set
			{
				this.clearAllField = value;
			}
		}

		// Token: 0x17001398 RID: 5016
		// (get) Token: 0x0600354C RID: 13644 RVA: 0x000854D6 File Offset: 0x000836D6
		// (set) Token: 0x0600354D RID: 13645 RVA: 0x000854DE File Offset: 0x000836DE
		[DefaultValue(false)]
		public bool clearFormats
		{
			get
			{
				return this.clearFormatsField;
			}
			set
			{
				this.clearFormatsField = value;
			}
		}

		// Token: 0x17001399 RID: 5017
		// (get) Token: 0x0600354E RID: 13646 RVA: 0x000854E7 File Offset: 0x000836E7
		// (set) Token: 0x0600354F RID: 13647 RVA: 0x000854EF File Offset: 0x000836EF
		[DefaultValue(false)]
		public bool clearContents
		{
			get
			{
				return this.clearContentsField;
			}
			set
			{
				this.clearContentsField = value;
			}
		}

		// Token: 0x1700139A RID: 5018
		// (get) Token: 0x06003550 RID: 13648 RVA: 0x000854F8 File Offset: 0x000836F8
		// (set) Token: 0x06003551 RID: 13649 RVA: 0x00085500 File Offset: 0x00083700
		[DefaultValue(false)]
		public bool clearComments
		{
			get
			{
				return this.clearCommentsField;
			}
			set
			{
				this.clearCommentsField = value;
			}
		}

		// Token: 0x1700139B RID: 5019
		// (get) Token: 0x06003552 RID: 13650 RVA: 0x00085509 File Offset: 0x00083709
		// (set) Token: 0x06003553 RID: 13651 RVA: 0x00085511 File Offset: 0x00083711
		[DefaultValue(false)]
		public bool assign
		{
			get
			{
				return this.assignField;
			}
			set
			{
				this.assignField = value;
			}
		}

		// Token: 0x1700139C RID: 5020
		// (get) Token: 0x06003554 RID: 13652 RVA: 0x0008551A File Offset: 0x0008371A
		// (set) Token: 0x06003555 RID: 13653 RVA: 0x00085522 File Offset: 0x00083722
		[DefaultValue(false)]
		public bool coerce
		{
			get
			{
				return this.coerceField;
			}
			set
			{
				this.coerceField = value;
			}
		}

		// Token: 0x1700139D RID: 5021
		// (get) Token: 0x06003556 RID: 13654 RVA: 0x0008552B File Offset: 0x0008372B
		// (set) Token: 0x06003557 RID: 13655 RVA: 0x00085533 File Offset: 0x00083733
		[DefaultValue(false)]
		public bool adjust
		{
			get
			{
				return this.adjustField;
			}
			set
			{
				this.adjustField = value;
			}
		}

		// Token: 0x1700139E RID: 5022
		// (get) Token: 0x06003558 RID: 13656 RVA: 0x0008553C File Offset: 0x0008373C
		// (set) Token: 0x06003559 RID: 13657 RVA: 0x00085544 File Offset: 0x00083744
		[DefaultValue(false)]
		public bool cellMeta
		{
			get
			{
				return this.cellMetaField;
			}
			set
			{
				this.cellMetaField = value;
			}
		}

		// Token: 0x040021AA RID: 8618
		private string nameField;

		// Token: 0x040021AB RID: 8619
		private uint minSupportedVersionField;

		// Token: 0x040021AC RID: 8620
		private bool ghostRowField;

		// Token: 0x040021AD RID: 8621
		private bool ghostColField;

		// Token: 0x040021AE RID: 8622
		private bool editField;

		// Token: 0x040021AF RID: 8623
		private bool deleteField;

		// Token: 0x040021B0 RID: 8624
		private bool copyField;

		// Token: 0x040021B1 RID: 8625
		private bool pasteAllField;

		// Token: 0x040021B2 RID: 8626
		private bool pasteFormulasField;

		// Token: 0x040021B3 RID: 8627
		private bool pasteValuesField;

		// Token: 0x040021B4 RID: 8628
		private bool pasteFormatsField;

		// Token: 0x040021B5 RID: 8629
		private bool pasteCommentsField;

		// Token: 0x040021B6 RID: 8630
		private bool pasteDataValidationField;

		// Token: 0x040021B7 RID: 8631
		private bool pasteBordersField;

		// Token: 0x040021B8 RID: 8632
		private bool pasteColWidthsField;

		// Token: 0x040021B9 RID: 8633
		private bool pasteNumberFormatsField;

		// Token: 0x040021BA RID: 8634
		private bool mergeField;

		// Token: 0x040021BB RID: 8635
		private bool splitFirstField;

		// Token: 0x040021BC RID: 8636
		private bool splitAllField;

		// Token: 0x040021BD RID: 8637
		private bool rowColShiftField;

		// Token: 0x040021BE RID: 8638
		private bool clearAllField;

		// Token: 0x040021BF RID: 8639
		private bool clearFormatsField;

		// Token: 0x040021C0 RID: 8640
		private bool clearContentsField;

		// Token: 0x040021C1 RID: 8641
		private bool clearCommentsField;

		// Token: 0x040021C2 RID: 8642
		private bool assignField;

		// Token: 0x040021C3 RID: 8643
		private bool coerceField;

		// Token: 0x040021C4 RID: 8644
		private bool adjustField;

		// Token: 0x040021C5 RID: 8645
		private bool cellMetaField;
	}
}

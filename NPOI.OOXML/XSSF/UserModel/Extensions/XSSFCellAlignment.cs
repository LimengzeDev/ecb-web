using System;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;

namespace NPOI.XSSF.UserModel.Extensions
{
	// Token: 0x0200002E RID: 46
	public class XSSFCellAlignment
	{
		// Token: 0x06000218 RID: 536 RVA: 0x0000AA3C File Offset: 0x00008C3C
		public XSSFCellAlignment(CT_CellAlignment cellAlignment)
		{
			this.cellAlignement = cellAlignment;
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000219 RID: 537 RVA: 0x0000AA4C File Offset: 0x00008C4C
		// (set) Token: 0x0600021A RID: 538 RVA: 0x0000AA66 File Offset: 0x00008C66
		public VerticalAlignment Vertical
		{
			get
			{
				return (VerticalAlignment)this.cellAlignement.vertical;
			}
			set
			{
				this.cellAlignement.vertical = (ST_VerticalAlignment)value;
				this.cellAlignement.verticalSpecified = true;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600021B RID: 539 RVA: 0x0000AA80 File Offset: 0x00008C80
		// (set) Token: 0x0600021C RID: 540 RVA: 0x0000AA9A File Offset: 0x00008C9A
		public HorizontalAlignment Horizontal
		{
			get
			{
				return (HorizontalAlignment)this.cellAlignement.horizontal;
			}
			set
			{
				this.cellAlignement.horizontal = (ST_HorizontalAlignment)value;
				this.cellAlignement.horizontalSpecified = true;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600021D RID: 541 RVA: 0x0000AAB4 File Offset: 0x00008CB4
		// (set) Token: 0x0600021E RID: 542 RVA: 0x0000AAC1 File Offset: 0x00008CC1
		public long Indent
		{
			get
			{
				return this.cellAlignement.indent;
			}
			set
			{
				this.cellAlignement.indent = value;
				this.cellAlignement.indentSpecified = true;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600021F RID: 543 RVA: 0x0000AADB File Offset: 0x00008CDB
		// (set) Token: 0x06000220 RID: 544 RVA: 0x0000AAE8 File Offset: 0x00008CE8
		public long TextRotation
		{
			get
			{
				return this.cellAlignement.textRotation;
			}
			set
			{
				this.cellAlignement.textRotation = value;
				this.cellAlignement.textRotationSpecified = true;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000221 RID: 545 RVA: 0x0000AB02 File Offset: 0x00008D02
		// (set) Token: 0x06000222 RID: 546 RVA: 0x0000AB0F File Offset: 0x00008D0F
		public bool WrapText
		{
			get
			{
				return this.cellAlignement.wrapText;
			}
			set
			{
				this.cellAlignement.wrapText = value;
				this.cellAlignement.wrapTextSpecified = true;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000223 RID: 547 RVA: 0x0000AB29 File Offset: 0x00008D29
		// (set) Token: 0x06000224 RID: 548 RVA: 0x0000AB36 File Offset: 0x00008D36
		public bool ShrinkToFit
		{
			get
			{
				return this.cellAlignement.shrinkToFit;
			}
			set
			{
				this.cellAlignement.shrinkToFit = value;
				this.cellAlignement.shrinkToFitSpecified = value;
			}
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000AB50 File Offset: 0x00008D50
		public CT_CellAlignment GetCTCellAlignment()
		{
			return this.cellAlignement;
		}

		// Token: 0x040000AB RID: 171
		private CT_CellAlignment cellAlignement;
	}
}

using System;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.HSSF.Util;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020000B7 RID: 183
	public class HSSFCellStyle : CellStyle
	{
		// Token: 0x060005E8 RID: 1512 RVA: 0x0000D859 File Offset: 0x0000BA59
		public HSSFCellStyle(short index, ExtendedFormatRecord rec, HSSFWorkbook workbook) : this(index, rec, workbook.Workbook)
		{
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0000D869 File Offset: 0x0000BA69
		public HSSFCellStyle(short index, ExtendedFormatRecord rec, InternalWorkbook workbook)
		{
			this.workbook = workbook;
			this.index = index;
			this.format = rec;
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x0000D886 File Offset: 0x0000BA86
		public short Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x0000D88E File Offset: 0x0000BA8E
		public HSSFCellStyle ParentStyle
		{
			get
			{
				if (this.format.ParentIndex == 0)
				{
					return null;
				}
				return new HSSFCellStyle(this.format.ParentIndex, this.workbook.GetExFormatAt((int)this.format.ParentIndex), this.workbook);
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x0000D8CB File Offset: 0x0000BACB
		// (set) Token: 0x060005ED RID: 1517 RVA: 0x0000D8D8 File Offset: 0x0000BAD8
		public short DataFormat
		{
			get
			{
				return this.format.FormatIndex;
			}
			set
			{
				this.format.FormatIndex = value;
			}
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0000D8E8 File Offset: 0x0000BAE8
		public string GetDataFormatString()
		{
			HSSFDataFormat hssfdataFormat = new HSSFDataFormat(this.workbook);
			return hssfdataFormat.GetFormat(this.DataFormat);
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0000D910 File Offset: 0x0000BB10
		public string GetDataFormatString(InternalWorkbook workbook)
		{
			HSSFDataFormat hssfdataFormat = new HSSFDataFormat(workbook);
			return hssfdataFormat.GetFormat(this.DataFormat);
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0000D930 File Offset: 0x0000BB30
		public void SetFont(Font font)
		{
			this.format.IsIndentNotParentFont = true;
			short fontIndex = font.Index;
			this.format.FontIndex = fontIndex;
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x0000D95C File Offset: 0x0000BB5C
		public short FontIndex
		{
			get
			{
				return this.format.FontIndex;
			}
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0000D969 File Offset: 0x0000BB69
		public Font GetFont(Workbook parentWorkbook)
		{
			return ((HSSFWorkbook)parentWorkbook).GetFontAt(this.FontIndex);
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x0000D97C File Offset: 0x0000BB7C
		// (set) Token: 0x060005F4 RID: 1524 RVA: 0x0000D989 File Offset: 0x0000BB89
		public bool IsHidden
		{
			get
			{
				return this.format.IsHidden;
			}
			set
			{
				this.format.IsIndentNotParentCellOptions = true;
				this.format.IsHidden = value;
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x0000D9A3 File Offset: 0x0000BBA3
		// (set) Token: 0x060005F6 RID: 1526 RVA: 0x0000D9B0 File Offset: 0x0000BBB0
		public bool IsLocked
		{
			get
			{
				return this.format.IsLocked;
			}
			set
			{
				this.format.IsIndentNotParentCellOptions = true;
				this.format.IsLocked = value;
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x0000D9CA File Offset: 0x0000BBCA
		// (set) Token: 0x060005F8 RID: 1528 RVA: 0x0000D9D7 File Offset: 0x0000BBD7
		public HorizontalAlignment Alignment
		{
			get
			{
				return (HorizontalAlignment)this.format.Alignment;
			}
			set
			{
				this.format.IsIndentNotParentAlignment = true;
				this.format.Alignment = (short)value;
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x0000D9F2 File Offset: 0x0000BBF2
		// (set) Token: 0x060005FA RID: 1530 RVA: 0x0000D9FF File Offset: 0x0000BBFF
		public bool WrapText
		{
			get
			{
				return this.format.WrapText;
			}
			set
			{
				this.format.IsIndentNotParentAlignment = true;
				this.format.WrapText = value;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x0000DA19 File Offset: 0x0000BC19
		// (set) Token: 0x060005FC RID: 1532 RVA: 0x0000DA26 File Offset: 0x0000BC26
		public VerticalAlignment VerticalAlignment
		{
			get
			{
				return (VerticalAlignment)this.format.VerticalAlignment;
			}
			set
			{
				this.format.VerticalAlignment = (short)value;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x0000DA38 File Offset: 0x0000BC38
		// (set) Token: 0x060005FE RID: 1534 RVA: 0x0000DA60 File Offset: 0x0000BC60
		public short Rotation
		{
			get
			{
				short num = this.format.Rotation;
				if (num > 90)
				{
					num = 90 - num;
				}
				return num;
			}
			set
			{
				short rotation = value;
				if (value < 0 && value >= -90)
				{
					rotation = 90 - value;
				}
				else if (value < -90 || value > 90)
				{
					throw new ArgumentException("The rotation must be between -90 and 90 degrees");
				}
				this.format.Rotation = rotation;
			}
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0000DAA1 File Offset: 0x0000BCA1
		public void VerifyBelongsToWorkbook(HSSFWorkbook wb)
		{
			if (wb.Workbook != this.workbook)
			{
				throw new ArgumentException("This Style does not belong to the supplied Workbook. Are you trying to assign a style from one workbook to the cell of a differnt workbook?");
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x0000DABC File Offset: 0x0000BCBC
		// (set) Token: 0x06000601 RID: 1537 RVA: 0x0000DAC9 File Offset: 0x0000BCC9
		public short Indention
		{
			get
			{
				return this.format.Indent;
			}
			set
			{
				this.format.Indent = value;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x0000DAD7 File Offset: 0x0000BCD7
		// (set) Token: 0x06000603 RID: 1539 RVA: 0x0000DAE4 File Offset: 0x0000BCE4
		public CellBorderType BorderLeft
		{
			get
			{
				return (CellBorderType)this.format.BorderLeft;
			}
			set
			{
				this.format.IsIndentNotParentBorder = true;
				this.format.BorderLeft = (short)value;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x0000DAFE File Offset: 0x0000BCFE
		// (set) Token: 0x06000605 RID: 1541 RVA: 0x0000DB0B File Offset: 0x0000BD0B
		public CellBorderType BorderRight
		{
			get
			{
				return (CellBorderType)this.format.BorderRight;
			}
			set
			{
				this.format.IsIndentNotParentBorder = true;
				this.format.BorderRight = (short)value;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000606 RID: 1542 RVA: 0x0000DB25 File Offset: 0x0000BD25
		// (set) Token: 0x06000607 RID: 1543 RVA: 0x0000DB32 File Offset: 0x0000BD32
		public CellBorderType BorderTop
		{
			get
			{
				return (CellBorderType)this.format.BorderTop;
			}
			set
			{
				this.format.IsIndentNotParentBorder = true;
				this.format.BorderTop = (short)value;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x0000DB4C File Offset: 0x0000BD4C
		// (set) Token: 0x06000609 RID: 1545 RVA: 0x0000DB59 File Offset: 0x0000BD59
		public CellBorderType BorderBottom
		{
			get
			{
				return (CellBorderType)this.format.BorderBottom;
			}
			set
			{
				this.format.IsIndentNotParentBorder = true;
				this.format.BorderBottom = (short)value;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x0000DB73 File Offset: 0x0000BD73
		// (set) Token: 0x0600060B RID: 1547 RVA: 0x0000DB80 File Offset: 0x0000BD80
		public short LeftBorderColor
		{
			get
			{
				return this.format.LeftBorderPaletteIdx;
			}
			set
			{
				this.format.LeftBorderPaletteIdx = value;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x0000DB8E File Offset: 0x0000BD8E
		// (set) Token: 0x0600060D RID: 1549 RVA: 0x0000DB9B File Offset: 0x0000BD9B
		public short RightBorderColor
		{
			get
			{
				return this.format.RightBorderPaletteIdx;
			}
			set
			{
				this.format.RightBorderPaletteIdx = value;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x0000DBA9 File Offset: 0x0000BDA9
		// (set) Token: 0x0600060F RID: 1551 RVA: 0x0000DBB6 File Offset: 0x0000BDB6
		public short TopBorderColor
		{
			get
			{
				return this.format.TopBorderPaletteIdx;
			}
			set
			{
				this.format.TopBorderPaletteIdx = value;
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x0000DBC4 File Offset: 0x0000BDC4
		// (set) Token: 0x06000611 RID: 1553 RVA: 0x0000DBD1 File Offset: 0x0000BDD1
		public short BottomBorderColor
		{
			get
			{
				return this.format.BottomBorderPaletteIdx;
			}
			set
			{
				this.format.BottomBorderPaletteIdx = value;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x0000DBDF File Offset: 0x0000BDDF
		// (set) Token: 0x06000613 RID: 1555 RVA: 0x0000DBEC File Offset: 0x0000BDEC
		public bool ShrinkToFit
		{
			get
			{
				return this.format.ShrinkToFit;
			}
			set
			{
				this.format.ShrinkToFit = value;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x0000DBFA File Offset: 0x0000BDFA
		// (set) Token: 0x06000615 RID: 1557 RVA: 0x0000DC07 File Offset: 0x0000BE07
		public FillPatternType FillPattern
		{
			get
			{
				return (FillPatternType)this.format.AdtlFillPattern;
			}
			set
			{
				this.format.AdtlFillPattern = (short)value;
			}
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x0000DC18 File Offset: 0x0000BE18
		private void CheckDefaultBackgroundFills()
		{
			if (this.format.FillForeground == HSSFColor.AUTOMATIC.index)
			{
				if (this.format.FillBackground != HSSFColor.AUTOMATIC.index + 1)
				{
					this.FillBackgroundColor = HSSFColor.AUTOMATIC.index + 1;
					return;
				}
			}
			else if (this.format.FillBackground == HSSFColor.AUTOMATIC.index + 1 && this.format.FillForeground != HSSFColor.AUTOMATIC.index)
			{
				this.FillBackgroundColor = HSSFColor.AUTOMATIC.index;
			}
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x0000DC8B File Offset: 0x0000BE8B
		public void CloneStyleFrom(CellStyle source)
		{
			if (source is HSSFCellStyle)
			{
				this.CloneStyleFrom((HSSFCellStyle)source);
				return;
			}
			throw new ArgumentException("Can only clone from one HSSFCellStyle to another, not between HSSFCellStyle and XSSFCellStyle");
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x0000DCAC File Offset: 0x0000BEAC
		public void CloneStyleFrom(HSSFCellStyle source)
		{
			this.format.CloneStyleFrom(source.format);
			if (this.workbook != source.workbook)
			{
				short dataFormat = this.workbook.CreateFormat(source.GetDataFormatString());
				this.DataFormat = dataFormat;
				FontRecord fontRecord = this.workbook.CreateNewFont();
				fontRecord.CloneStyleFrom(source.workbook.GetFontRecordAt((int)source.FontIndex));
				HSSFFont font = new HSSFFont((short)this.workbook.GetFontIndex(fontRecord), fontRecord);
				this.SetFont(font);
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x0000DD30 File Offset: 0x0000BF30
		public string UserStyleName
		{
			get
			{
				StyleRecord styleRecord = this.workbook.GetStyleRecord((int)this.index);
				if (styleRecord == null)
				{
					return null;
				}
				if (styleRecord.Type == StyleRecord.STYLE_BUILT_IN)
				{
					return null;
				}
				return styleRecord.Name;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x0000DD6C File Offset: 0x0000BF6C
		// (set) Token: 0x0600061B RID: 1563 RVA: 0x0000DD96 File Offset: 0x0000BF96
		public short FillBackgroundColor
		{
			get
			{
				short fillBackground = this.format.FillBackground;
				if (fillBackground == HSSFColor.AUTOMATIC.index + 1)
				{
					return HSSFColor.AUTOMATIC.index;
				}
				return fillBackground;
			}
			set
			{
				this.format.FillBackground = value;
				this.CheckDefaultBackgroundFills();
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x0000DDAA File Offset: 0x0000BFAA
		// (set) Token: 0x0600061D RID: 1565 RVA: 0x0000DDB7 File Offset: 0x0000BFB7
		public short FillForegroundColor
		{
			get
			{
				return this.format.FillForeground;
			}
			set
			{
				this.format.FillForeground = value;
				this.CheckDefaultBackgroundFills();
			}
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x0000DDCC File Offset: 0x0000BFCC
		public override int GetHashCode()
		{
			int num = 31;
			int num2 = 1;
			num2 = num * num2 + ((this.format == null) ? 0 : this.format.GetHashCode());
			return num * num2 + (int)this.index;
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x0000DE08 File Offset: 0x0000C008
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			if (obj == null)
			{
				return false;
			}
			if (obj is HSSFCellStyle)
			{
				HSSFCellStyle hssfcellStyle = (HSSFCellStyle)obj;
				if (this.format == null)
				{
					if (hssfcellStyle.format != null)
					{
						return false;
					}
				}
				else if (!this.format.Equals(hssfcellStyle.format))
				{
					return false;
				}
				return this.index == hssfcellStyle.index;
			}
			return false;
		}

		// Token: 0x040002A0 RID: 672
		private ExtendedFormatRecord format;

		// Token: 0x040002A1 RID: 673
		private short index;

		// Token: 0x040002A2 RID: 674
		private InternalWorkbook workbook;
	}
}

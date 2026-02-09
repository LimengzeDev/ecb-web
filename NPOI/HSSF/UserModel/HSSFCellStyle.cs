using System;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200034B RID: 843
	public class HSSFCellStyle : ICellStyle
	{
		// Token: 0x06002075 RID: 8309 RVA: 0x0006F2BC File Offset: 0x0006D4BC
		public HSSFCellStyle(short index, ExtendedFormatRecord rec, HSSFWorkbook workbook) : this(index, rec, workbook.Workbook)
		{
		}

		// Token: 0x06002076 RID: 8310 RVA: 0x0006F2CC File Offset: 0x0006D4CC
		public HSSFCellStyle(short index, ExtendedFormatRecord rec, InternalWorkbook workbook)
		{
			this._workbook = workbook;
			this.index = index;
			this._format = rec;
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x06002077 RID: 8311 RVA: 0x0006F2E9 File Offset: 0x0006D4E9
		public short Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x06002078 RID: 8312 RVA: 0x0006F2F4 File Offset: 0x0006D4F4
		public HSSFCellStyle ParentStyle
		{
			get
			{
				short parentIndex = this._format.ParentIndex;
				if (parentIndex == 0 || parentIndex == 4095)
				{
					return null;
				}
				return new HSSFCellStyle(parentIndex, this._workbook.GetExFormatAt((int)parentIndex), this._workbook);
			}
		}

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x06002079 RID: 8313 RVA: 0x0006F332 File Offset: 0x0006D532
		// (set) Token: 0x0600207A RID: 8314 RVA: 0x0006F33F File Offset: 0x0006D53F
		public short DataFormat
		{
			get
			{
				return this._format.FormatIndex;
			}
			set
			{
				this._format.FormatIndex = value;
			}
		}

		// Token: 0x0600207B RID: 8315 RVA: 0x0006F350 File Offset: 0x0006D550
		public string GetDataFormatString()
		{
			if (HSSFCellStyle.getDataFormatStringCache != null && HSSFCellStyle.lastDateFormat == this.DataFormat && this._workbook.Formats.Equals(HSSFCellStyle.lastFormats))
			{
				return HSSFCellStyle.getDataFormatStringCache;
			}
			HSSFCellStyle.lastFormats = this._workbook.Formats;
			HSSFCellStyle.lastDateFormat = this.DataFormat;
			HSSFCellStyle.getDataFormatStringCache = this.GetDataFormatString(this._workbook);
			return HSSFCellStyle.getDataFormatStringCache;
		}

		// Token: 0x0600207C RID: 8316 RVA: 0x0006F3C0 File Offset: 0x0006D5C0
		public string GetDataFormatString(IWorkbook workbook)
		{
			HSSFDataFormat hssfdataFormat = new HSSFDataFormat(((HSSFWorkbook)workbook).Workbook);
			int dataFormat = (int)this.DataFormat;
			if (dataFormat != -1)
			{
				return hssfdataFormat.GetFormat(this.DataFormat);
			}
			return "General";
		}

		// Token: 0x0600207D RID: 8317 RVA: 0x0006F3FC File Offset: 0x0006D5FC
		public string GetDataFormatString(InternalWorkbook workbook)
		{
			HSSFDataFormat hssfdataFormat = new HSSFDataFormat(workbook);
			return hssfdataFormat.GetFormat(this.DataFormat);
		}

		// Token: 0x0600207E RID: 8318 RVA: 0x0006F41C File Offset: 0x0006D61C
		public void SetFont(IFont font)
		{
			this._format.IsIndentNotParentFont = true;
			short fontIndex = font.Index;
			this._format.FontIndex = fontIndex;
		}

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x0600207F RID: 8319 RVA: 0x0006F448 File Offset: 0x0006D648
		public short FontIndex
		{
			get
			{
				return this._format.FontIndex;
			}
		}

		// Token: 0x06002080 RID: 8320 RVA: 0x0006F455 File Offset: 0x0006D655
		public IFont GetFont(IWorkbook parentWorkbook)
		{
			return ((HSSFWorkbook)parentWorkbook).GetFontAt(this.FontIndex);
		}

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x06002081 RID: 8321 RVA: 0x0006F468 File Offset: 0x0006D668
		// (set) Token: 0x06002082 RID: 8322 RVA: 0x0006F475 File Offset: 0x0006D675
		public bool IsHidden
		{
			get
			{
				return this._format.IsHidden;
			}
			set
			{
				this._format.IsIndentNotParentCellOptions = true;
				this._format.IsHidden = value;
			}
		}

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x06002083 RID: 8323 RVA: 0x0006F48F File Offset: 0x0006D68F
		// (set) Token: 0x06002084 RID: 8324 RVA: 0x0006F49C File Offset: 0x0006D69C
		public bool IsLocked
		{
			get
			{
				return this._format.IsLocked;
			}
			set
			{
				this._format.IsIndentNotParentCellOptions = true;
				this._format.IsLocked = value;
			}
		}

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x06002085 RID: 8325 RVA: 0x0006F4B6 File Offset: 0x0006D6B6
		// (set) Token: 0x06002086 RID: 8326 RVA: 0x0006F4C3 File Offset: 0x0006D6C3
		public HorizontalAlignment Alignment
		{
			get
			{
				return (HorizontalAlignment)this._format.Alignment;
			}
			set
			{
				this._format.IsIndentNotParentAlignment = true;
				this._format.Alignment = (short)value;
			}
		}

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x06002087 RID: 8327 RVA: 0x0006F4DE File Offset: 0x0006D6DE
		// (set) Token: 0x06002088 RID: 8328 RVA: 0x0006F4EB File Offset: 0x0006D6EB
		public bool WrapText
		{
			get
			{
				return this._format.WrapText;
			}
			set
			{
				this._format.IsIndentNotParentAlignment = true;
				this._format.WrapText = value;
			}
		}

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x06002089 RID: 8329 RVA: 0x0006F505 File Offset: 0x0006D705
		// (set) Token: 0x0600208A RID: 8330 RVA: 0x0006F512 File Offset: 0x0006D712
		public VerticalAlignment VerticalAlignment
		{
			get
			{
				return (VerticalAlignment)this._format.VerticalAlignment;
			}
			set
			{
				this._format.VerticalAlignment = (short)value;
			}
		}

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x0600208B RID: 8331 RVA: 0x0006F524 File Offset: 0x0006D724
		// (set) Token: 0x0600208C RID: 8332 RVA: 0x0006F554 File Offset: 0x0006D754
		public short Rotation
		{
			get
			{
				short num = this._format.Rotation;
				if (num == 255)
				{
					return num;
				}
				if (num > 90)
				{
					num = 90 - num;
				}
				return num;
			}
			set
			{
				short num = value;
				if (num != 255)
				{
					if (value < 0 && value >= -90)
					{
						num = 90 - value;
					}
					else if (value < -90 || value > 90)
					{
						throw new ArgumentException("The rotation must be between -90 and 90 degrees, or 0xff");
					}
				}
				this._format.Rotation = num;
			}
		}

		// Token: 0x0600208D RID: 8333 RVA: 0x0006F59D File Offset: 0x0006D79D
		public void VerifyBelongsToWorkbook(HSSFWorkbook wb)
		{
			if (wb.Workbook != this._workbook)
			{
				throw new ArgumentException("This Style does not belong to the supplied Workbook. Are you trying to assign a style from one workbook to the cell of a differnt workbook?");
			}
		}

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x0600208E RID: 8334 RVA: 0x0006F5B8 File Offset: 0x0006D7B8
		// (set) Token: 0x0600208F RID: 8335 RVA: 0x0006F5C5 File Offset: 0x0006D7C5
		public short Indention
		{
			get
			{
				return this._format.Indent;
			}
			set
			{
				this._format.Indent = value;
			}
		}

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x06002090 RID: 8336 RVA: 0x0006F5D3 File Offset: 0x0006D7D3
		// (set) Token: 0x06002091 RID: 8337 RVA: 0x0006F5E0 File Offset: 0x0006D7E0
		public BorderStyle BorderLeft
		{
			get
			{
				return (BorderStyle)this._format.BorderLeft;
			}
			set
			{
				this._format.IsIndentNotParentBorder = true;
				this._format.BorderLeft = (short)value;
			}
		}

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x06002092 RID: 8338 RVA: 0x0006F5FA File Offset: 0x0006D7FA
		// (set) Token: 0x06002093 RID: 8339 RVA: 0x0006F607 File Offset: 0x0006D807
		public BorderStyle BorderRight
		{
			get
			{
				return (BorderStyle)this._format.BorderRight;
			}
			set
			{
				this._format.IsIndentNotParentBorder = true;
				this._format.BorderRight = (short)value;
			}
		}

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x06002094 RID: 8340 RVA: 0x0006F621 File Offset: 0x0006D821
		// (set) Token: 0x06002095 RID: 8341 RVA: 0x0006F62E File Offset: 0x0006D82E
		public BorderStyle BorderTop
		{
			get
			{
				return (BorderStyle)this._format.BorderTop;
			}
			set
			{
				this._format.IsIndentNotParentBorder = true;
				this._format.BorderTop = (short)value;
			}
		}

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x06002096 RID: 8342 RVA: 0x0006F648 File Offset: 0x0006D848
		// (set) Token: 0x06002097 RID: 8343 RVA: 0x0006F655 File Offset: 0x0006D855
		public BorderStyle BorderBottom
		{
			get
			{
				return (BorderStyle)this._format.BorderBottom;
			}
			set
			{
				this._format.IsIndentNotParentBorder = true;
				this._format.BorderBottom = (short)value;
			}
		}

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x06002098 RID: 8344 RVA: 0x0006F66F File Offset: 0x0006D86F
		// (set) Token: 0x06002099 RID: 8345 RVA: 0x0006F67C File Offset: 0x0006D87C
		public short LeftBorderColor
		{
			get
			{
				return this._format.LeftBorderPaletteIdx;
			}
			set
			{
				this._format.LeftBorderPaletteIdx = value;
			}
		}

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x0600209A RID: 8346 RVA: 0x0006F68A File Offset: 0x0006D88A
		// (set) Token: 0x0600209B RID: 8347 RVA: 0x0006F697 File Offset: 0x0006D897
		public short RightBorderColor
		{
			get
			{
				return this._format.RightBorderPaletteIdx;
			}
			set
			{
				this._format.RightBorderPaletteIdx = value;
			}
		}

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x0600209C RID: 8348 RVA: 0x0006F6A5 File Offset: 0x0006D8A5
		// (set) Token: 0x0600209D RID: 8349 RVA: 0x0006F6B2 File Offset: 0x0006D8B2
		public short TopBorderColor
		{
			get
			{
				return this._format.TopBorderPaletteIdx;
			}
			set
			{
				this._format.TopBorderPaletteIdx = value;
			}
		}

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x0600209E RID: 8350 RVA: 0x0006F6C0 File Offset: 0x0006D8C0
		// (set) Token: 0x0600209F RID: 8351 RVA: 0x0006F6CD File Offset: 0x0006D8CD
		public short BottomBorderColor
		{
			get
			{
				return this._format.BottomBorderPaletteIdx;
			}
			set
			{
				this._format.BottomBorderPaletteIdx = value;
			}
		}

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x060020A0 RID: 8352 RVA: 0x0006F6DB File Offset: 0x0006D8DB
		// (set) Token: 0x060020A1 RID: 8353 RVA: 0x0006F6E8 File Offset: 0x0006D8E8
		public short BorderDiagonalColor
		{
			get
			{
				return this._format.AdtlDiagBorderPaletteIdx;
			}
			set
			{
				this._format.AdtlDiagBorderPaletteIdx = value;
			}
		}

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x060020A2 RID: 8354 RVA: 0x0006F6F6 File Offset: 0x0006D8F6
		// (set) Token: 0x060020A3 RID: 8355 RVA: 0x0006F703 File Offset: 0x0006D903
		public BorderStyle BorderDiagonalLineStyle
		{
			get
			{
				return (BorderStyle)this._format.AdtlDiagLineStyle;
			}
			set
			{
				this._format.AdtlDiagLineStyle = (short)value;
			}
		}

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x060020A4 RID: 8356 RVA: 0x0006F711 File Offset: 0x0006D911
		// (set) Token: 0x060020A5 RID: 8357 RVA: 0x0006F71E File Offset: 0x0006D91E
		public BorderDiagonal BorderDiagonal
		{
			get
			{
				return (BorderDiagonal)this._format.Diagonal;
			}
			set
			{
				this._format.Diagonal = (short)value;
			}
		}

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x060020A6 RID: 8358 RVA: 0x0006F72D File Offset: 0x0006D92D
		// (set) Token: 0x060020A7 RID: 8359 RVA: 0x0006F73A File Offset: 0x0006D93A
		public bool ShrinkToFit
		{
			get
			{
				return this._format.ShrinkToFit;
			}
			set
			{
				this._format.ShrinkToFit = value;
			}
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x060020A8 RID: 8360 RVA: 0x0006F748 File Offset: 0x0006D948
		// (set) Token: 0x060020A9 RID: 8361 RVA: 0x0006F755 File Offset: 0x0006D955
		public short ReadingOrder
		{
			get
			{
				return this._format.ReadingOrder;
			}
			set
			{
				this._format.ReadingOrder = value;
			}
		}

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x060020AA RID: 8362 RVA: 0x0006F763 File Offset: 0x0006D963
		// (set) Token: 0x060020AB RID: 8363 RVA: 0x0006F770 File Offset: 0x0006D970
		public FillPattern FillPattern
		{
			get
			{
				return (FillPattern)this._format.AdtlFillPattern;
			}
			set
			{
				this._format.AdtlFillPattern = (short)value;
			}
		}

		// Token: 0x060020AC RID: 8364 RVA: 0x0006F780 File Offset: 0x0006D980
		private void CheckDefaultBackgroundFills()
		{
			if (this._format.FillForeground == 64)
			{
				if (this._format.FillBackground != 65)
				{
					this.FillBackgroundColor = 65;
					return;
				}
			}
			else if (this._format.FillBackground == 65 && this._format.FillForeground != 64)
			{
				this.FillBackgroundColor = 64;
			}
		}

		// Token: 0x060020AD RID: 8365 RVA: 0x0006F7DA File Offset: 0x0006D9DA
		public void CloneStyleFrom(ICellStyle source)
		{
			if (source is HSSFCellStyle)
			{
				this.CloneStyleFrom((HSSFCellStyle)source);
				return;
			}
			throw new ArgumentException("Can only clone from one HSSFCellStyle to another, not between HSSFCellStyle and XSSFCellStyle");
		}

		// Token: 0x060020AE RID: 8366 RVA: 0x0006F7FC File Offset: 0x0006D9FC
		public void CloneStyleFrom(HSSFCellStyle source)
		{
			this._format.CloneStyleFrom(source._format);
			if (this._workbook != source._workbook)
			{
				HSSFCellStyle.lastDateFormat = short.MinValue;
				HSSFCellStyle.lastFormats = null;
				HSSFCellStyle.getDataFormatStringCache = null;
				short dataFormat = (short)this._workbook.CreateFormat(source.GetDataFormatString());
				this.DataFormat = dataFormat;
				FontRecord fontRecord = this._workbook.CreateNewFont();
				fontRecord.CloneStyleFrom(source._workbook.GetFontRecordAt((int)source.FontIndex));
				HSSFFont font = new HSSFFont((short)this._workbook.GetFontIndex(fontRecord), fontRecord);
				this.SetFont(font);
			}
		}

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x060020AF RID: 8367 RVA: 0x0006F898 File Offset: 0x0006DA98
		// (set) Token: 0x060020B0 RID: 8368 RVA: 0x0006F8BA File Offset: 0x0006DABA
		public short FillBackgroundColor
		{
			get
			{
				short fillBackground = this._format.FillBackground;
				if (fillBackground == 65)
				{
					return 64;
				}
				return fillBackground;
			}
			set
			{
				this._format.FillBackground = value;
				this.CheckDefaultBackgroundFills();
			}
		}

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x060020B1 RID: 8369 RVA: 0x0006F8D0 File Offset: 0x0006DAD0
		public IColor FillBackgroundColorColor
		{
			get
			{
				HSSFPalette hssfpalette = new HSSFPalette(this._workbook.CustomPalette);
				return hssfpalette.GetColor(this.FillBackgroundColor);
			}
		}

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x060020B2 RID: 8370 RVA: 0x0006F8FA File Offset: 0x0006DAFA
		// (set) Token: 0x060020B3 RID: 8371 RVA: 0x0006F907 File Offset: 0x0006DB07
		public short FillForegroundColor
		{
			get
			{
				return this._format.FillForeground;
			}
			set
			{
				this._format.FillForeground = value;
				this.CheckDefaultBackgroundFills();
			}
		}

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x060020B4 RID: 8372 RVA: 0x0006F91C File Offset: 0x0006DB1C
		public IColor FillForegroundColorColor
		{
			get
			{
				HSSFPalette hssfpalette = new HSSFPalette(this._workbook.CustomPalette);
				return hssfpalette.GetColor(this.FillForegroundColor);
			}
		}

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x060020B5 RID: 8373 RVA: 0x0006F948 File Offset: 0x0006DB48
		// (set) Token: 0x060020B6 RID: 8374 RVA: 0x0006F97C File Offset: 0x0006DB7C
		public string UserStyleName
		{
			get
			{
				StyleRecord styleRecord = this._workbook.GetStyleRecord((int)this.index);
				if (styleRecord == null)
				{
					return null;
				}
				if (styleRecord.IsBuiltin)
				{
					return null;
				}
				return styleRecord.Name;
			}
			set
			{
				StyleRecord styleRecord = this._workbook.GetStyleRecord((int)this.index);
				if (styleRecord == null)
				{
					styleRecord = this._workbook.CreateStyleRecord((int)this.index);
				}
				if (styleRecord.IsBuiltin && this.index <= 20)
				{
					throw new ArgumentException("Unable to set user specified style names for built in styles!");
				}
				styleRecord.Name = value;
			}
		}

		// Token: 0x060020B7 RID: 8375 RVA: 0x0006F9D4 File Offset: 0x0006DBD4
		public override int GetHashCode()
		{
			int num = 31;
			int num2 = 1;
			num2 = num * num2 + ((this._format == null) ? 0 : this._format.GetHashCode());
			return num * num2 + (int)this.index;
		}

		// Token: 0x060020B8 RID: 8376 RVA: 0x0006FA10 File Offset: 0x0006DC10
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
				if (this._format == null)
				{
					if (hssfcellStyle._format != null)
					{
						return false;
					}
				}
				else if (!this._format.Equals(hssfcellStyle._format))
				{
					return false;
				}
				return this.index == hssfcellStyle.index;
			}
			return false;
		}

		// Token: 0x04001182 RID: 4482
		private ExtendedFormatRecord _format;

		// Token: 0x04001183 RID: 4483
		private short index;

		// Token: 0x04001184 RID: 4484
		private InternalWorkbook _workbook;

		// Token: 0x04001185 RID: 4485
		private static short lastDateFormat = short.MinValue;

		// Token: 0x04001186 RID: 4486
		private static List<FormatRecord> lastFormats = null;

		// Token: 0x04001187 RID: 4487
		private static string getDataFormatStringCache = null;
	}
}

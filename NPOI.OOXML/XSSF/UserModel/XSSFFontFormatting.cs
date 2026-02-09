using System;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000065 RID: 101
	public class XSSFFontFormatting : IFontFormatting
	{
		// Token: 0x0600063B RID: 1595 RVA: 0x000183BA File Offset: 0x000165BA
		internal XSSFFontFormatting(CT_Font font)
		{
			this._font = font;
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x000183CC File Offset: 0x000165CC
		// (set) Token: 0x0600063D RID: 1597 RVA: 0x000183FE File Offset: 0x000165FE
		public FontSuperScript EscapementType
		{
			get
			{
				if (this._font.sizeOfVertAlignArray() == 0)
				{
					return FontSuperScript.NONE;
				}
				CT_VerticalAlignFontProperty vertAlignArray = this._font.GetVertAlignArray(0);
				return (FontSuperScript)(vertAlignArray.val - ST_VerticalAlignRun.superscript);
			}
			set
			{
				this._font.SetVertAlignArray(null);
				if (value != FontSuperScript.NONE)
				{
					this._font.AddNewVertAlign().val = (ST_VerticalAlignRun)((short)(value + 1));
				}
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x00018424 File Offset: 0x00016624
		// (set) Token: 0x0600063F RID: 1599 RVA: 0x00018460 File Offset: 0x00016660
		public short FontColorIndex
		{
			get
			{
				if (this._font.sizeOfColorArray() == 0)
				{
					return -1;
				}
				int num = 0;
				CT_Color colorArray = this._font.GetColorArray(0);
				if (colorArray.IsSetIndexed())
				{
					num = (int)colorArray.indexed;
				}
				return (short)num;
			}
			set
			{
				this._font.SetColorArray(null);
				if (value != -1)
				{
					CT_Color ct_Color = this._font.AddNewColor();
					ct_Color.indexed = (uint)value;
					ct_Color.indexedSpecified = true;
				}
			}
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00018497 File Offset: 0x00016697
		public XSSFColor GetXSSFColor()
		{
			if (this._font.sizeOfColorArray() == 0)
			{
				return null;
			}
			return new XSSFColor(this._font.GetColorArray(0));
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x000184BC File Offset: 0x000166BC
		// (set) Token: 0x06000642 RID: 1602 RVA: 0x000184F6 File Offset: 0x000166F6
		public int FontHeight
		{
			get
			{
				if (this._font.sizeOfSzArray() == 0)
				{
					return -1;
				}
				CT_FontSize szArray = this._font.GetSzArray(0);
				return (int)((short)(20.0 * szArray.val));
			}
			set
			{
				this._font.SetSzArray(null);
				if (value != -1)
				{
					this._font.AddNewSz().val = (double)value / 20.0;
				}
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x00018524 File Offset: 0x00016724
		// (set) Token: 0x06000644 RID: 1604 RVA: 0x0001857C File Offset: 0x0001677C
		public FontUnderlineType UnderlineType
		{
			get
			{
				if (this._font.sizeOfUArray() == 0)
				{
					return FontUnderlineType.NONE;
				}
				CT_UnderlineProperty uarray = this._font.GetUArray(0);
				switch (uarray.val)
				{
				case ST_UnderlineValues.single:
					return FontUnderlineType.SINGLE;
				case ST_UnderlineValues.@double:
					return FontUnderlineType.DOUBLE;
				case ST_UnderlineValues.singleAccounting:
					return FontUnderlineType.SINGLE_ACCOUNTING;
				case ST_UnderlineValues.doubleAccounting:
					return FontUnderlineType.DOUBLE_ACCOUNTING;
				default:
					return FontUnderlineType.NONE;
				}
			}
			set
			{
				this._font.SetUArray(null);
				if (value != FontUnderlineType.NONE)
				{
					FontUnderline fontUnderline = FontUnderline.ValueOf(value);
					ST_UnderlineValues value2 = (ST_UnderlineValues)fontUnderline.Value;
					this._font.AddNewU().val = value2;
				}
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x000185B7 File Offset: 0x000167B7
		public bool IsBold
		{
			get
			{
				return this._font.SizeOfBArray() == 1 && this._font.GetBArray(0).val;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x000185DA File Offset: 0x000167DA
		public bool IsItalic
		{
			get
			{
				return this._font.sizeOfIArray() == 1 && this._font.GetIArray(0).val;
			}
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00018600 File Offset: 0x00016800
		public void SetFontStyle(bool italic, bool bold)
		{
			this._font.SetIArray(null);
			this._font.SetBArray(null);
			if (italic)
			{
				this._font.AddNewI().val = true;
			}
			if (bold)
			{
				this._font.AddNewB().val = true;
			}
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0001864D File Offset: 0x0001684D
		public void ResetFontStyle()
		{
			this._font = new CT_Font();
		}

		// Token: 0x04000162 RID: 354
		private CT_Font _font;
	}
}

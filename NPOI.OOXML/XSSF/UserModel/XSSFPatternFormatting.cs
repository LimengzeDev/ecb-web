using System;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x0200006F RID: 111
	public class XSSFPatternFormatting : IPatternFormatting
	{
		// Token: 0x060006D0 RID: 1744 RVA: 0x00019B47 File Offset: 0x00017D47
		public XSSFPatternFormatting(CT_Fill fill)
		{
			this._fill = fill;
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060006D1 RID: 1745 RVA: 0x00019B56 File Offset: 0x00017D56
		// (set) Token: 0x060006D2 RID: 1746 RVA: 0x00019B98 File Offset: 0x00017D98
		public short FillBackgroundColor
		{
			get
			{
				if (!this._fill.IsSetPatternFill())
				{
					return 0;
				}
				if (!this._fill.GetPatternFill().bgColor.indexedSpecified)
				{
					return 0;
				}
				return (short)this._fill.GetPatternFill().bgColor.indexed;
			}
			set
			{
				CT_PatternFill ct_PatternFill = this._fill.IsSetPatternFill() ? this._fill.GetPatternFill() : this._fill.AddNewPatternFill();
				ct_PatternFill.bgColor = new CT_Color
				{
					indexed = (uint)value,
					indexedSpecified = true
				};
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x00019BE8 File Offset: 0x00017DE8
		// (set) Token: 0x060006D4 RID: 1748 RVA: 0x00019C48 File Offset: 0x00017E48
		public short FillForegroundColor
		{
			get
			{
				if (!this._fill.IsSetPatternFill() || !this._fill.GetPatternFill().IsSetFgColor())
				{
					return 0;
				}
				if (!this._fill.GetPatternFill().fgColor.indexedSpecified)
				{
					return 0;
				}
				return (short)this._fill.GetPatternFill().fgColor.indexed;
			}
			set
			{
				CT_PatternFill ct_PatternFill = this._fill.IsSetPatternFill() ? this._fill.GetPatternFill() : this._fill.AddNewPatternFill();
				ct_PatternFill.fgColor = new CT_Color
				{
					indexed = (uint)value,
					indexedSpecified = true
				};
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x00019C96 File Offset: 0x00017E96
		// (set) Token: 0x060006D6 RID: 1750 RVA: 0x00019CCC File Offset: 0x00017ECC
		public short FillPattern
		{
			get
			{
				if (!this._fill.IsSetPatternFill() || !this._fill.GetPatternFill().IsSetPatternType())
				{
					return 0;
				}
				return (short)this._fill.GetPatternFill().patternType;
			}
			set
			{
				CT_PatternFill ct_PatternFill = this._fill.IsSetPatternFill() ? this._fill.GetPatternFill() : this._fill.AddNewPatternFill();
				ct_PatternFill.patternType = (ST_PatternType)value;
			}
		}

		// Token: 0x0400017C RID: 380
		private CT_Fill _fill;
	}
}

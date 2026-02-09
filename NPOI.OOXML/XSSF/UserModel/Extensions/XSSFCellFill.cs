using System;
using NPOI.OpenXmlFormats.Spreadsheet;

namespace NPOI.XSSF.UserModel.Extensions
{
	// Token: 0x02000031 RID: 49
	public class XSSFCellFill
	{
		// Token: 0x06000233 RID: 563 RVA: 0x0000ADA5 File Offset: 0x00008FA5
		public XSSFCellFill(CT_Fill fill)
		{
			this._fill = fill;
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000ADB4 File Offset: 0x00008FB4
		public XSSFCellFill()
		{
			this._fill = new CT_Fill();
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000ADC8 File Offset: 0x00008FC8
		public XSSFColor GetFillBackgroundColor()
		{
			CT_PatternFill patternFill = this._fill.GetPatternFill();
			if (patternFill == null)
			{
				return null;
			}
			CT_Color bgColor = patternFill.bgColor;
			if (bgColor != null)
			{
				return new XSSFColor(bgColor);
			}
			return null;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000ADF8 File Offset: 0x00008FF8
		public void SetFillBackgroundColor(int index)
		{
			CT_PatternFill ct_PatternFill = this.EnsureCTPatternFill();
			CT_Color ct_Color = ct_PatternFill.IsSetBgColor() ? ct_PatternFill.bgColor : ct_PatternFill.AddNewBgColor();
			ct_Color.indexed = (uint)index;
			ct_Color.indexedSpecified = true;
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000AE34 File Offset: 0x00009034
		public void SetFillBackgroundColor(XSSFColor color)
		{
			CT_PatternFill ct_PatternFill = this.EnsureCTPatternFill();
			ct_PatternFill.bgColor = color.GetCTColor();
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000AE54 File Offset: 0x00009054
		public XSSFColor GetFillForegroundColor()
		{
			CT_PatternFill patternFill = this._fill.GetPatternFill();
			if (patternFill == null)
			{
				return null;
			}
			CT_Color fgColor = patternFill.fgColor;
			if (fgColor != null)
			{
				return new XSSFColor(fgColor);
			}
			return null;
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000AE84 File Offset: 0x00009084
		public void SetFillForegroundColor(int index)
		{
			CT_PatternFill ct_PatternFill = this.EnsureCTPatternFill();
			CT_Color ct_Color = ct_PatternFill.IsSetFgColor() ? ct_PatternFill.fgColor : ct_PatternFill.AddNewFgColor();
			ct_Color.indexed = (uint)index;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000AEB8 File Offset: 0x000090B8
		public void SetFillForegroundColor(XSSFColor color)
		{
			CT_PatternFill ct_PatternFill = this.EnsureCTPatternFill();
			ct_PatternFill.fgColor = color.GetCTColor();
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000AED8 File Offset: 0x000090D8
		public ST_PatternType GetPatternType()
		{
			CT_PatternFill patternFill = this._fill.GetPatternFill();
			if (patternFill != null)
			{
				return patternFill.patternType;
			}
			return ST_PatternType.none;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000AEFC File Offset: 0x000090FC
		public void SetPatternType(ST_PatternType patternType)
		{
			CT_PatternFill ct_PatternFill = this.EnsureCTPatternFill();
			ct_PatternFill.patternType = patternType;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000AF18 File Offset: 0x00009118
		private CT_PatternFill EnsureCTPatternFill()
		{
			CT_PatternFill ct_PatternFill = this._fill.GetPatternFill();
			if (ct_PatternFill == null)
			{
				ct_PatternFill = this._fill.AddNewPatternFill();
			}
			return ct_PatternFill;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000AF41 File Offset: 0x00009141
		internal CT_Fill GetCTFill()
		{
			return this._fill;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000AF49 File Offset: 0x00009149
		public override int GetHashCode()
		{
			return this._fill.ToString().GetHashCode();
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000AF5C File Offset: 0x0000915C
		public override bool Equals(object o)
		{
			if (!(o is XSSFCellFill))
			{
				return false;
			}
			XSSFCellFill xssfcellFill = (XSSFCellFill)o;
			return this._fill.ToString().Equals(xssfcellFill.GetCTFill().ToString());
		}

		// Token: 0x040000B4 RID: 180
		private CT_Fill _fill;
	}
}

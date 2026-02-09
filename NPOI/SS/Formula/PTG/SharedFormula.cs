using System;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020002ED RID: 749
	public class SharedFormula
	{
		// Token: 0x06001CA8 RID: 7336 RVA: 0x0006438A File Offset: 0x0006258A
		public SharedFormula(SpreadsheetVersion ssVersion)
		{
			this._columnWrappingMask = ssVersion.LastColumnIndex;
			this._rowWrappingMask = ssVersion.LastRowIndex;
		}

		// Token: 0x06001CA9 RID: 7337 RVA: 0x000643AC File Offset: 0x000625AC
		public Ptg[] ConvertSharedFormulas(Ptg[] ptgs, int formulaRow, int formulaColumn)
		{
			Ptg[] array = new Ptg[ptgs.Length];
			for (int i = 0; i < ptgs.Length; i++)
			{
				Ptg ptg = ptgs[i];
				byte ptgClass = byte.MaxValue;
				if (!ptg.IsBaseToken)
				{
					ptgClass = ptg.PtgClass;
				}
				if (ptg is RefPtgBase)
				{
					RefPtgBase refPtgBase = (RefPtgBase)ptg;
					ptg = new RefPtg(this.FixupRelativeRow(formulaRow, refPtgBase.Row, refPtgBase.IsRowRelative), this.FixupRelativeColumn(formulaColumn, refPtgBase.Column, refPtgBase.IsColRelative), refPtgBase.IsRowRelative, refPtgBase.IsColRelative);
					ptg.PtgClass = ptgClass;
				}
				else if (ptg is AreaPtgBase)
				{
					AreaPtgBase areaPtgBase = (AreaPtgBase)ptg;
					ptg = new AreaPtg(this.FixupRelativeRow(formulaRow, areaPtgBase.FirstRow, areaPtgBase.IsFirstRowRelative), this.FixupRelativeRow(formulaRow, areaPtgBase.LastRow, areaPtgBase.IsLastRowRelative), this.FixupRelativeColumn(formulaColumn, areaPtgBase.FirstColumn, areaPtgBase.IsFirstColRelative), this.FixupRelativeColumn(formulaColumn, areaPtgBase.LastColumn, areaPtgBase.IsLastColRelative), areaPtgBase.IsFirstRowRelative, areaPtgBase.IsLastRowRelative, areaPtgBase.IsFirstColRelative, areaPtgBase.IsLastColRelative);
					ptg.PtgClass = ptgClass;
				}
				else if (ptg is OperandPtg)
				{
					ptg = ((OperandPtg)ptg).Copy();
				}
				array[i] = ptg;
			}
			return array;
		}

		// Token: 0x06001CAA RID: 7338 RVA: 0x000644F4 File Offset: 0x000626F4
		private int FixupRelativeColumn(int currentcolumn, int column, bool relative)
		{
			if (relative)
			{
				return column + currentcolumn & this._columnWrappingMask;
			}
			return column;
		}

		// Token: 0x06001CAB RID: 7339 RVA: 0x00064505 File Offset: 0x00062705
		private int FixupRelativeRow(int currentrow, int row, bool relative)
		{
			if (relative)
			{
				return row + currentrow & this._rowWrappingMask;
			}
			return row;
		}

		// Token: 0x0400105A RID: 4186
		private int _columnWrappingMask;

		// Token: 0x0400105B RID: 4187
		private int _rowWrappingMask;
	}
}

using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula
{
	// Token: 0x020000DA RID: 218
	public interface ThreeDEval : TwoDEval, ValueEval, ISheetRange
	{
		// Token: 0x060004FE RID: 1278
		ValueEval GetValue(int sheetIndex, int rowIndex, int columnIndex);
	}
}

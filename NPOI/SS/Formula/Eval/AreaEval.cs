using System;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003D6 RID: 982
	public interface AreaEval : ThreeDEval, TwoDEval, ValueEval, ISheetRange
	{
		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x060026E9 RID: 9961
		int FirstRow { get; }

		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x060026EA RID: 9962
		int LastRow { get; }

		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x060026EB RID: 9963
		int FirstColumn { get; }

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x060026EC RID: 9964
		int LastColumn { get; }

		// Token: 0x060026ED RID: 9965
		bool Contains(int row, int col);

		// Token: 0x060026EE RID: 9966
		bool ContainsColumn(int col);

		// Token: 0x060026EF RID: 9967
		bool ContainsRow(int row);

		// Token: 0x060026F0 RID: 9968
		ValueEval GetAbsoluteValue(int row, int col);

		// Token: 0x060026F1 RID: 9969
		ValueEval GetRelativeValue(int relativeRowIndex, int relativeColumnIndex);

		// Token: 0x060026F2 RID: 9970
		AreaEval Offset(int relFirstRowIx, int relLastRowIx, int relFirstColIx, int relLastColIx);
	}
}

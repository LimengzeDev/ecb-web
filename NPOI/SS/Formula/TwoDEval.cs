using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula
{
	// Token: 0x020000D9 RID: 217
	public interface TwoDEval : ValueEval
	{
		// Token: 0x060004F6 RID: 1270
		ValueEval GetValue(int rowIndex, int columnIndex);

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060004F7 RID: 1271
		int Width { get; }

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060004F8 RID: 1272
		int Height { get; }

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060004F9 RID: 1273
		bool IsRow { get; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060004FA RID: 1274
		bool IsColumn { get; }

		// Token: 0x060004FB RID: 1275
		TwoDEval GetRow(int rowIndex);

		// Token: 0x060004FC RID: 1276
		TwoDEval GetColumn(int columnIndex);

		// Token: 0x060004FD RID: 1277
		bool IsSubTotal(int rowIndex, int columnIndex);
	}
}

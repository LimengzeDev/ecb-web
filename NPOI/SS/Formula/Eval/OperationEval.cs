using System;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003E8 RID: 1000
	public interface OperationEval : Eval
	{
		// Token: 0x06002751 RID: 10065
		Eval Evaluate(Eval[] evals, int srcCellRow, short srcCellCol);

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x06002752 RID: 10066
		int NumberOfOperands { get; }
	}
}

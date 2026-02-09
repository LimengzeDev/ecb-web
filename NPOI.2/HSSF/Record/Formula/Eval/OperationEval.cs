using System;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x0200008D RID: 141
	public interface OperationEval : Eval
	{
		// Token: 0x06000417 RID: 1047
		Eval Evaluate(Eval[] evals, int srcCellRow, short srcCellCol);

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000418 RID: 1048
		int NumberOfOperands { get; }
	}
}

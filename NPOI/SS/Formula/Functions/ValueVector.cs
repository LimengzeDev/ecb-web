using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000B1 RID: 177
	public interface ValueVector
	{
		// Token: 0x060003FC RID: 1020
		ValueEval GetItem(int index);

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060003FD RID: 1021
		int Size { get; }
	}
}

using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000085 RID: 133
	public interface ValueVector
	{
		// Token: 0x060003FF RID: 1023
		ValueEval GetItem(int index);

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000400 RID: 1024
		int Size { get; }
	}
}

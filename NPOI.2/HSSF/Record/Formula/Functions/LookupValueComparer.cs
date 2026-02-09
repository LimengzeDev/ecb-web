using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000262 RID: 610
	public interface LookupValueComparer
	{
		// Token: 0x0600164C RID: 5708
		CompareResult CompareTo(ValueEval other);
	}
}

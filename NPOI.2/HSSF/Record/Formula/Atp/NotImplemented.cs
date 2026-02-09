using System;
using NPOI.HSSF.Record.Formula.Eval;
using NPOI.HSSF.Record.Formula.Functions;
using NPOI.SS.Formula;

namespace NPOI.HSSF.Record.Formula.Atp
{
	// Token: 0x02000306 RID: 774
	public class NotImplemented : FreeRefFunction
	{
		// Token: 0x06001C6C RID: 7276 RVA: 0x00050D23 File Offset: 0x0004EF23
		public NotImplemented(string functionName)
		{
			this._functionName = functionName;
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x00050D32 File Offset: 0x0004EF32
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			throw new NotImplementedException(this._functionName);
		}

		// Token: 0x04000D71 RID: 3441
		private string _functionName;
	}
}

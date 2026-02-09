using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Formula.Functions;

namespace NPOI.SS.Formula.Atp
{
	// Token: 0x020003C2 RID: 962
	public class NotImplemented : FreeRefFunction
	{
		// Token: 0x06002682 RID: 9858 RVA: 0x0007B0CA File Offset: 0x000792CA
		public NotImplemented(string functionName)
		{
			this._functionName = functionName;
		}

		// Token: 0x06002683 RID: 9859 RVA: 0x0007B0D9 File Offset: 0x000792D9
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			throw new NotImplementedFunctionException(this._functionName);
		}

		// Token: 0x040012A1 RID: 4769
		private string _functionName;
	}
}

using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020003EF RID: 1007
	public class NotImplementedFunction : Function
	{
		// Token: 0x06002456 RID: 9302 RVA: 0x0006CE82 File Offset: 0x0006B082
		internal NotImplementedFunction()
		{
			this._functionName = base.GetType().Name;
		}

		// Token: 0x06002457 RID: 9303 RVA: 0x0006CE9B File Offset: 0x0006B09B
		public NotImplementedFunction(string name)
		{
			this._functionName = name;
		}

		// Token: 0x06002458 RID: 9304 RVA: 0x0006CEAA File Offset: 0x0006B0AA
		public ValueEval Evaluate(ValueEval[] operands, int srcRow, int srcCol)
		{
			throw new NotImplementedException(this._functionName);
		}

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06002459 RID: 9305 RVA: 0x0006CEB7 File Offset: 0x0006B0B7
		public string FunctionName
		{
			get
			{
				return this._functionName;
			}
		}

		// Token: 0x04001145 RID: 4421
		private string _functionName;
	}
}

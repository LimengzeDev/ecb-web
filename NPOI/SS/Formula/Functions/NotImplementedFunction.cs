using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000474 RID: 1140
	public class NotImplementedFunction : Function
	{
		// Token: 0x06002983 RID: 10627 RVA: 0x00086D41 File Offset: 0x00084F41
		internal NotImplementedFunction()
		{
			this._functionName = base.GetType().Name;
		}

		// Token: 0x06002984 RID: 10628 RVA: 0x00086D5A File Offset: 0x00084F5A
		public NotImplementedFunction(string name)
		{
			this._functionName = name;
		}

		// Token: 0x06002985 RID: 10629 RVA: 0x00086D69 File Offset: 0x00084F69
		public ValueEval Evaluate(ValueEval[] operands, int srcRow, int srcCol)
		{
			throw new NotImplementedFunctionException(this._functionName);
		}

		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x06002986 RID: 10630 RVA: 0x00086D76 File Offset: 0x00084F76
		public string FunctionName
		{
			get
			{
				return this._functionName;
			}
		}

		// Token: 0x040013A9 RID: 5033
		private string _functionName;
	}
}

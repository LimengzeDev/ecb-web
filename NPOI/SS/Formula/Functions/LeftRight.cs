using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020004B3 RID: 1203
	public class LeftRight : Var1or2ArgFunction
	{
		// Token: 0x06002A42 RID: 10818 RVA: 0x00088B67 File Offset: 0x00086D67
		public LeftRight(bool isLeft)
		{
			this._isLeft = isLeft;
		}

		// Token: 0x06002A43 RID: 10819 RVA: 0x00088B76 File Offset: 0x00086D76
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			return this.Evaluate(srcRowIndex, srcColumnIndex, arg0, LeftRight.DEFAULT_ARG1);
		}

		// Token: 0x06002A44 RID: 10820 RVA: 0x00088B88 File Offset: 0x00086D88
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			string text;
			int num;
			try
			{
				text = TextFunction.EvaluateStringArg(arg0, srcRowIndex, srcColumnIndex);
				num = TextFunction.EvaluateIntArg(arg1, srcRowIndex, srcColumnIndex);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			if (num < 0)
			{
				return ErrorEval.VALUE_INVALID;
			}
			string value;
			if (this._isLeft)
			{
				value = text.Substring(0, Math.Min(text.Length, num));
			}
			else
			{
				value = text.Substring(Math.Max(0, text.Length - num));
			}
			return new StringEval(value);
		}

		// Token: 0x040013C8 RID: 5064
		private static ValueEval DEFAULT_ARG1 = new NumberEval(1.0);

		// Token: 0x040013C9 RID: 5065
		private bool _isLeft;
	}
}

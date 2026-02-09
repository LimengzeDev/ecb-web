using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200032C RID: 812
	public class SearchFind : Var2or3ArgFunction
	{
		// Token: 0x06001E1F RID: 7711 RVA: 0x00056D77 File Offset: 0x00054F77
		public SearchFind(bool isCaseSensitive)
		{
			this._isCaseSensitive = isCaseSensitive;
		}

		// Token: 0x06001E20 RID: 7712 RVA: 0x00056D88 File Offset: 0x00054F88
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			ValueEval result;
			try
			{
				string needle = TextFunction.EvaluateStringArg(arg0, srcRowIndex, srcColumnIndex);
				string haystack = TextFunction.EvaluateStringArg(arg1, srcRowIndex, srcColumnIndex);
				result = this.Eval(haystack, needle, 0);
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x06001E21 RID: 7713 RVA: 0x00056DD0 File Offset: 0x00054FD0
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2)
		{
			ValueEval result;
			try
			{
				string needle = TextFunction.EvaluateStringArg(arg0, srcRowIndex, srcColumnIndex);
				string haystack = TextFunction.EvaluateStringArg(arg1, srcRowIndex, srcColumnIndex);
				int num = TextFunction.EvaluateIntArg(arg2, srcRowIndex, srcColumnIndex) - 1;
				if (num < 0)
				{
					result = ErrorEval.VALUE_INVALID;
				}
				else
				{
					result = this.Eval(haystack, needle, num);
				}
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x06001E22 RID: 7714 RVA: 0x00056E34 File Offset: 0x00055034
		private ValueEval Eval(string haystack, string needle, int startIndex)
		{
			int num;
			if (this._isCaseSensitive)
			{
				num = haystack.IndexOf(needle, startIndex);
			}
			else
			{
				num = haystack.ToUpper().IndexOf(needle.ToUpper(), startIndex);
			}
			if (num == -1)
			{
				return ErrorEval.VALUE_INVALID;
			}
			return new NumberEval((double)(num + 1));
		}

		// Token: 0x04000E83 RID: 3715
		private bool _isCaseSensitive;
	}
}

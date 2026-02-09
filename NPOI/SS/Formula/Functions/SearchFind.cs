using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020004B8 RID: 1208
	public class SearchFind : Var2or3ArgFunction
	{
		// Token: 0x06002A4E RID: 10830 RVA: 0x00088D9B File Offset: 0x00086F9B
		public SearchFind(bool isCaseSensitive)
		{
			this._isCaseSensitive = isCaseSensitive;
		}

		// Token: 0x06002A4F RID: 10831 RVA: 0x00088DAC File Offset: 0x00086FAC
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

		// Token: 0x06002A50 RID: 10832 RVA: 0x00088DF4 File Offset: 0x00086FF4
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

		// Token: 0x06002A51 RID: 10833 RVA: 0x00088E58 File Offset: 0x00087058
		private ValueEval Eval(string haystack, string needle, int startIndex)
		{
			int num;
			if (this._isCaseSensitive)
			{
				num = haystack.IndexOf(needle, startIndex, StringComparison.CurrentCulture);
			}
			else
			{
				num = haystack.IndexOf(needle, startIndex, StringComparison.CurrentCultureIgnoreCase);
			}
			if (num == -1)
			{
				return ErrorEval.VALUE_INVALID;
			}
			return new NumberEval((double)(num + 1));
		}

		// Token: 0x040013CA RID: 5066
		private bool _isCaseSensitive;
	}
}

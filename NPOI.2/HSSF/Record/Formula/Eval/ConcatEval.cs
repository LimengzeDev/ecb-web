using System;
using System.Text;
using NPOI.HSSF.Record.Formula.Functions;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x0200032F RID: 815
	public class ConcatEval : Fixed2ArgFunction
	{
		// Token: 0x06001E27 RID: 7719 RVA: 0x00056E9D File Offset: 0x0005509D
		private ConcatEval()
		{
		}

		// Token: 0x06001E28 RID: 7720 RVA: 0x00056EA8 File Offset: 0x000550A8
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			ValueEval singleValue;
			ValueEval singleValue2;
			try
			{
				singleValue = OperandResolver.GetSingleValue(arg0, srcRowIndex, srcColumnIndex);
				singleValue2 = OperandResolver.GetSingleValue(arg1, srcRowIndex, srcColumnIndex);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.GetText(singleValue));
			stringBuilder.Append(this.GetText(singleValue2));
			return new StringEval(stringBuilder.ToString());
		}

		// Token: 0x06001E29 RID: 7721 RVA: 0x00056F18 File Offset: 0x00055118
		private object GetText(ValueEval ve)
		{
			if (ve is StringValueEval)
			{
				StringValueEval stringValueEval = (StringValueEval)ve;
				return stringValueEval.StringValue;
			}
			if (ve == BlankEval.instance)
			{
				return "";
			}
			throw new InvalidOperationException("Unexpected value type (" + ve.GetType().Name + ")");
		}

		// Token: 0x04000E84 RID: 3716
		public static Function instance = new ConcatEval();
	}
}

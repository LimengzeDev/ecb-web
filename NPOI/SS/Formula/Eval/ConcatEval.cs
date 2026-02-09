using System;
using System.Text;
using NPOI.SS.Formula.Functions;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003DC RID: 988
	public class ConcatEval : Fixed2ArgFunction
	{
		// Token: 0x06002719 RID: 10009 RVA: 0x0007D2A8 File Offset: 0x0007B4A8
		private ConcatEval()
		{
		}

		// Token: 0x0600271A RID: 10010 RVA: 0x0007D2B0 File Offset: 0x0007B4B0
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

		// Token: 0x0600271B RID: 10011 RVA: 0x0007D320 File Offset: 0x0007B520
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

		// Token: 0x040012DE RID: 4830
		public static Function instance = new ConcatEval();
	}
}

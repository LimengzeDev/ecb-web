using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000093 RID: 147
	public class Bin2Dec : Fixed1ArgFunction, FreeRefFunction
	{
		// Token: 0x06000380 RID: 896 RVA: 0x0000D990 File Offset: 0x0000BB90
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval numberVE)
		{
			string text;
			if (numberVE is RefEval)
			{
				RefEval refEval = (RefEval)numberVE;
				text = OperandResolver.CoerceValueToString(refEval.GetInnerValueEval(refEval.FirstSheetIndex));
			}
			else
			{
				text = OperandResolver.CoerceValueToString(numberVE);
			}
			if (text.Length > 10)
			{
				return ErrorEval.NUM_ERROR;
			}
			string text2;
			bool flag;
			if (text.Length < 10)
			{
				text2 = text;
				flag = true;
			}
			else
			{
				text2 = text.Substring(1);
				flag = text.StartsWith("0");
			}
			string s;
			try
			{
				if (flag)
				{
					s = this.getDecimalValue(text2).ToString();
				}
				else
				{
					string unsigned = Bin2Dec.toggleBits(text2);
					int decimalValue = this.getDecimalValue(unsigned);
					s = "-" + (decimalValue + 1).ToString();
				}
			}
			catch (FormatException)
			{
				return ErrorEval.NUM_ERROR;
			}
			return new NumberEval((double)long.Parse(s));
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0000DA6C File Offset: 0x0000BC6C
		private int getDecimalValue(string unsigned)
		{
			int num = 0;
			int length = unsigned.Length;
			int num2 = length - 1;
			for (int i = 0; i < length; i++)
			{
				int num3 = int.Parse(unsigned.Substring(i, 1));
				int num4 = (int)((double)num3 * Math.Pow(2.0, (double)num2));
				num += num4;
				num2--;
			}
			return num;
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0000DAC4 File Offset: 0x0000BCC4
		private static string toggleBits(string s)
		{
			long num = Convert.ToInt64(s, 2);
			long value = num ^ (1L << s.Length) - 1L;
			string text = Convert.ToString(value, 2);
			while (text.Length < s.Length)
			{
				text = '0' + text;
			}
			return text;
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0000DB12 File Offset: 0x0000BD12
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			if (args.Length != 1)
			{
				return ErrorEval.VALUE_INVALID;
			}
			return this.Evaluate(ec.RowIndex, ec.ColumnIndex, args[0]);
		}

		// Token: 0x04000300 RID: 768
		public static FreeRefFunction instance = new Bin2Dec();
	}
}

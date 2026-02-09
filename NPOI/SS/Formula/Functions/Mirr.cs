using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000B9 RID: 185
	public class Mirr : MultiOperandNumericFunction
	{
		// Token: 0x06000417 RID: 1047 RVA: 0x0000FF5C File Offset: 0x0000E15C
		public Mirr() : base(false, false)
		{
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x0000FF66 File Offset: 0x0000E166
		protected override int MaxNumOperands
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0000FF6C File Offset: 0x0000E16C
		protected internal override double Evaluate(double[] values)
		{
			double financeRate = values[values.Length - 1];
			double reinvestRate = values[values.Length - 2];
			double[] array = new double[values.Length - 2];
			Array.Copy(values, 0, array, 0, array.Length);
			bool flag = true;
			foreach (double num in array)
			{
				flag &= (num < 0.0);
			}
			if (flag)
			{
				return -1.0;
			}
			bool flag2 = true;
			foreach (double num2 in array)
			{
				flag2 &= (num2 > 0.0);
			}
			if (flag2)
			{
				throw new EvaluationException(ErrorEval.DIV_ZERO);
			}
			return Mirr.mirr(array, financeRate, reinvestRate);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00010028 File Offset: 0x0000E228
		private static double mirr(double[] in1, double financeRate, double reinvestRate)
		{
			double result = 0.0;
			int num = in1.Length - 1;
			double num2 = 0.0;
			double num3 = 0.0;
			int num4 = 0;
			foreach (double num5 in in1)
			{
				if (num5 < 0.0)
				{
					num2 += num5 / Math.Pow(1.0 + financeRate + reinvestRate, (double)num4++);
				}
			}
			foreach (double num6 in in1)
			{
				if (num6 > 0.0)
				{
					num3 += num6 * Math.Pow(1.0 + financeRate, (double)(num - num4++));
				}
			}
			if (num3 != 0.0 && num2 != 0.0)
			{
				result = Math.Pow(-num3 / num2, 1.0 / (double)num) - 1.0;
			}
			return result;
		}
	}
}

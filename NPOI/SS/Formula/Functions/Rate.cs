using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000BE RID: 190
	public class Rate : Function
	{
		// Token: 0x0600042B RID: 1067 RVA: 0x000104E4 File Offset: 0x0000E6E4
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			if (args.Length < 3)
			{
				return ErrorEval.VALUE_INVALID;
			}
			double fv = 0.0;
			double type = 0.0;
			double guess = 0.1;
			double num;
			try
			{
				ValueEval singleValue = OperandResolver.GetSingleValue(args[0], srcRowIndex, srcColumnIndex);
				ValueEval singleValue2 = OperandResolver.GetSingleValue(args[1], srcRowIndex, srcColumnIndex);
				ValueEval singleValue3 = OperandResolver.GetSingleValue(args[2], srcRowIndex, srcColumnIndex);
				ValueEval ev = null;
				if (args.Length >= 4)
				{
					ev = OperandResolver.GetSingleValue(args[3], srcRowIndex, srcColumnIndex);
				}
				ValueEval ev2 = null;
				if (args.Length >= 5)
				{
					ev2 = OperandResolver.GetSingleValue(args[4], srcRowIndex, srcColumnIndex);
				}
				ValueEval ev3 = null;
				if (args.Length >= 6)
				{
					ev3 = OperandResolver.GetSingleValue(args[5], srcRowIndex, srcColumnIndex);
				}
				double nper = OperandResolver.CoerceValueToDouble(singleValue);
				double pmt = OperandResolver.CoerceValueToDouble(singleValue2);
				double pv = OperandResolver.CoerceValueToDouble(singleValue3);
				if (args.Length >= 4)
				{
					fv = OperandResolver.CoerceValueToDouble(ev);
				}
				if (args.Length >= 5)
				{
					type = OperandResolver.CoerceValueToDouble(ev2);
				}
				if (args.Length >= 6)
				{
					guess = OperandResolver.CoerceValueToDouble(ev3);
				}
				num = this.CalculateRate(nper, pmt, pv, fv, type, guess);
				Rate.CheckValue(num);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(num);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00010604 File Offset: 0x0000E804
		private double CalculateRate(double nper, double pmt, double pv, double fv, double type, double guess)
		{
			int num = 20;
			double num2 = 1E-07;
			double num3 = 0.0;
			double num4 = guess;
			if (Math.Abs(num4) < num2)
			{
				double num5 = pv * (1.0 + nper * num4) + pmt * (1.0 + num4 * type) * nper + fv;
			}
			else
			{
				num3 = Math.Exp(nper * Math.Log(1.0 + num4));
				double num5 = pv * num3 + pmt * (1.0 / num4 + type) * (num3 - 1.0) + fv;
			}
			double num6 = pv + pmt * nper + fv;
			double num7 = pv * num3 + pmt * (1.0 / num4 + type) * (num3 - 1.0) + fv;
			double num9;
			double num8 = num9 = 0.0;
			double num10 = num4;
			while (Math.Abs(num6 - num7) > num2 && num9 < (double)num)
			{
				num4 = (num7 * num8 - num6 * num10) / (num7 - num6);
				num8 = num10;
				num10 = num4;
				double num5;
				if (Math.Abs(num4) < num2)
				{
					num5 = pv * (1.0 + nper * num4) + pmt * (1.0 + num4 * type) * nper + fv;
				}
				else
				{
					num3 = Math.Exp(nper * Math.Log(1.0 + num4));
					num5 = pv * num3 + pmt * (1.0 / num4 + type) * (num3 - 1.0) + fv;
				}
				num6 = num7;
				num7 = num5;
				num9 += 1.0;
			}
			return num4;
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x000107B9 File Offset: 0x0000E9B9
		private static void CheckValue(double result)
		{
			if (double.IsNaN(result) || double.IsInfinity(result))
			{
				throw new EvaluationException(ErrorEval.NUM_ERROR);
			}
		}
	}
}

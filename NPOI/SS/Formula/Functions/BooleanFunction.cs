using System;
using System.Globalization;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000420 RID: 1056
	public abstract class BooleanFunction : Function
	{
		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x06002841 RID: 10305
		protected abstract bool InitialResultValue { get; }

		// Token: 0x06002842 RID: 10306
		protected abstract bool PartialEvaluate(bool cumulativeResult, bool currentValue);

		// Token: 0x06002843 RID: 10307 RVA: 0x00082AC0 File Offset: 0x00080CC0
		private bool Calculate(ValueEval[] args)
		{
			bool flag = this.InitialResultValue;
			bool flag2 = false;
			int i = 0;
			int num = args.Length;
			while (i < num)
			{
				ValueEval valueEval = args[i];
				if (valueEval is TwoDEval)
				{
					TwoDEval twoDEval = (TwoDEval)valueEval;
					int height = twoDEval.Height;
					int width = twoDEval.Width;
					for (int j = 0; j < height; j++)
					{
						for (int k = 0; k < width; k++)
						{
							ValueEval value = twoDEval.GetValue(j, k);
							bool? flag3 = OperandResolver.CoerceValueToBoolean(value, true);
							if (flag3 != null)
							{
								flag = this.PartialEvaluate(flag, Convert.ToBoolean(flag3, CultureInfo.InvariantCulture));
								flag2 = true;
							}
						}
					}
				}
				else if (valueEval is RefEval)
				{
					RefEval refEval = (RefEval)valueEval;
					for (int l = refEval.FirstSheetIndex; l <= refEval.LastSheetIndex; l++)
					{
						ValueEval innerValueEval = refEval.GetInnerValueEval(l);
						bool? flag3 = OperandResolver.CoerceValueToBoolean(innerValueEval, true);
						if (flag3 != null)
						{
							flag = this.PartialEvaluate(flag, flag3.Value);
							flag2 = true;
						}
					}
				}
				else
				{
					bool? flag3;
					if (valueEval == MissingArgEval.instance)
					{
						flag3 = null;
					}
					else
					{
						flag3 = OperandResolver.CoerceValueToBoolean(valueEval, false);
					}
					if (flag3 != null)
					{
						flag = this.PartialEvaluate(flag, Convert.ToBoolean(flag3, CultureInfo.InvariantCulture));
						flag2 = true;
					}
				}
				i++;
			}
			if (!flag2)
			{
				throw new EvaluationException(ErrorEval.VALUE_INVALID);
			}
			return flag;
		}

		// Token: 0x06002844 RID: 10308 RVA: 0x00082C28 File Offset: 0x00080E28
		public ValueEval Evaluate(ValueEval[] args, int srcRow, int srcCol)
		{
			if (args.Length < 1)
			{
				return ErrorEval.VALUE_INVALID;
			}
			bool b;
			try
			{
				b = this.Calculate(args);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return BoolEval.ValueOf(b);
		}
	}
}

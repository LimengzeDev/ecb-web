using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000089 RID: 137
	public abstract class BooleanFunction : Function
	{
		// Token: 0x17000168 RID: 360
		// (get) Token: 0x0600040A RID: 1034
		protected abstract bool InitialResultValue { get; }

		// Token: 0x0600040B RID: 1035
		protected abstract bool PartialEvaluate(bool cumulativeResult, bool currentValue);

		// Token: 0x0600040C RID: 1036 RVA: 0x00009EAC File Offset: 0x000080AC
		private bool Calculate(ValueEval[] args)
		{
			bool flag = this.InitialResultValue;
			bool flag2 = false;
			int i = 0;
			int num = args.Length;
			while (i < num)
			{
				ValueEval valueEval = args[i];
				if (valueEval is AreaEval)
				{
					AreaEval areaEval = (AreaEval)valueEval;
					int height = areaEval.Height;
					int width = areaEval.Width;
					for (int j = 0; j < height; j++)
					{
						for (int k = 0; k < width; k++)
						{
							ValueEval relativeValue = areaEval.GetRelativeValue(j, k);
							bool? flag3 = OperandResolver.CoerceValueToBoolean(relativeValue, true);
							if (flag3 != null)
							{
								flag = this.PartialEvaluate(flag, Convert.ToBoolean(flag3));
								flag2 = true;
							}
						}
					}
				}
				else
				{
					bool? flag3;
					if (valueEval is RefEval)
					{
						ValueEval innerValueEval = ((RefEval)valueEval).InnerValueEval;
						flag3 = OperandResolver.CoerceValueToBoolean(innerValueEval, true);
					}
					else
					{
						if (valueEval == null)
						{
							throw new InvalidOperationException("Unexpected eval (" + valueEval.GetType().Name + ")");
						}
						ValueEval ve = valueEval;
						flag3 = OperandResolver.CoerceValueToBoolean(ve, false);
					}
					if (flag3 != null)
					{
						flag = this.PartialEvaluate(flag, Convert.ToBoolean(flag3));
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

		// Token: 0x0600040D RID: 1037 RVA: 0x00009FE0 File Offset: 0x000081E0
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

using System;
using System.Collections.Generic;
using NPOI.SS.Formula.Eval;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula.Atp
{
	// Token: 0x02000087 RID: 135
	internal class ArgumentsEvaluator
	{
		// Token: 0x06000357 RID: 855 RVA: 0x0000D163 File Offset: 0x0000B363
		private ArgumentsEvaluator()
		{
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0000D16C File Offset: 0x0000B36C
		public double EvaluateDateArg(ValueEval arg, int srcCellRow, int srcCellCol)
		{
			ValueEval singleValue = OperandResolver.GetSingleValue(arg, srcCellRow, (int)((short)srcCellCol));
			if (!(singleValue is StringEval))
			{
				return OperandResolver.CoerceValueToDouble(singleValue);
			}
			string stringValue = ((StringEval)singleValue).StringValue;
			double num = OperandResolver.ParseDouble(stringValue);
			if (!double.IsNaN(num))
			{
				return num;
			}
			DateTime date = DateParser.ParseDate(stringValue);
			return DateUtil.GetExcelDate(date, false);
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0000D1C0 File Offset: 0x0000B3C0
		public double[] EvaluateDatesArg(ValueEval arg, int srcCellRow, int srcCellCol)
		{
			if (arg == null)
			{
				return new double[0];
			}
			if (arg is StringEval)
			{
				return new double[]
				{
					this.EvaluateDateArg(arg, srcCellRow, srcCellCol)
				};
			}
			if (arg is AreaEvalBase)
			{
				List<double> list = new List<double>();
				AreaEvalBase areaEvalBase = (AreaEvalBase)arg;
				for (int i = areaEvalBase.FirstRow; i <= areaEvalBase.LastRow; i++)
				{
					for (int j = areaEvalBase.FirstColumn; j <= areaEvalBase.LastColumn; j++)
					{
						list.Add(this.EvaluateDateArg(areaEvalBase.GetValue(i, j), i, j));
					}
				}
				double[] array = new double[list.Count];
				for (int k = 0; k < list.Count; k++)
				{
					array[k] = list[k];
				}
				return array;
			}
			return new double[]
			{
				OperandResolver.CoerceValueToDouble(arg)
			};
		}

		// Token: 0x0600035A RID: 858 RVA: 0x0000D297 File Offset: 0x0000B497
		public double EvaluateNumberArg(ValueEval arg, int srcCellRow, int srcCellCol)
		{
			if (arg == null)
			{
				return 0.0;
			}
			return OperandResolver.CoerceValueToDouble(arg);
		}

		// Token: 0x040002F6 RID: 758
		public static ArgumentsEvaluator instance = new ArgumentsEvaluator();
	}
}

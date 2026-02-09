using System;
using System.Collections;
using System.Reflection;
using NPOI.HSSF.Record.Formula;
using NPOI.HSSF.Record.Formula.Eval;
using NPOI.HSSF.Record.Formula.Functions;

namespace NPOI.SS.Formula
{
	// Token: 0x0200012A RID: 298
	internal class OperationEvaluatorFactory
	{
		// Token: 0x06000A69 RID: 2665 RVA: 0x000182D3 File Offset: 0x000164D3
		private OperationEvaluatorFactory()
		{
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x000182DC File Offset: 0x000164DC
		private static Hashtable InitialiseInstancesMap()
		{
			return new Hashtable(32)
			{
				{
					EqualPtg.instance,
					RelationalOperationEval.EqualEval
				},
				{
					GreaterEqualPtg.instance,
					RelationalOperationEval.GreaterEqualEval
				},
				{
					GreaterThanPtg.instance,
					RelationalOperationEval.GreaterThanEval
				},
				{
					LessEqualPtg.instance,
					RelationalOperationEval.LessEqualEval
				},
				{
					LessThanPtg.instance,
					RelationalOperationEval.LessThanEval
				},
				{
					NotEqualPtg.instance,
					RelationalOperationEval.NotEqualEval
				},
				{
					AddPtg.instance,
					TwoOperandNumericOperation.AddEval
				},
				{
					DividePtg.instance,
					TwoOperandNumericOperation.DivideEval
				},
				{
					MultiplyPtg.instance,
					TwoOperandNumericOperation.MultiplyEval
				},
				{
					PercentPtg.instance,
					PercentEval.instance
				},
				{
					PowerPtg.instance,
					TwoOperandNumericOperation.PowerEval
				},
				{
					SubtractPtg.instance,
					TwoOperandNumericOperation.SubtractEval
				},
				{
					UnaryMinusPtg.instance,
					UnaryMinusEval.instance
				},
				{
					UnaryPlusPtg.instance,
					UnaryPlusEval.instance
				},
				{
					RangePtg.instance,
					RangeEval.instance
				}
			};
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x000183E4 File Offset: 0x000165E4
		private static void Add(Hashtable m, OperationPtg ptgKey, Function instance)
		{
			ConstructorInfo[] constructors = ptgKey.GetType().GetConstructors();
			if (constructors.Length > 1 || (constructors.Length > 0 && !constructors[0].IsPrivate))
			{
				throw new Exception("Failed to verify instance (" + ptgKey.GetType().Name + ") is a singleton.");
			}
			m[ptgKey] = instance;
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x0001843C File Offset: 0x0001663C
		public static ValueEval Evaluate(OperationPtg ptg, ValueEval[] args, OperationEvaluationContext ec)
		{
			if (ptg == null)
			{
				throw new ArgumentException("ptg must not be null");
			}
			Function function = OperationEvaluatorFactory._instancesByPtgClass[ptg] as Function;
			if (function != null)
			{
				return function.Evaluate(args, ec.RowIndex, (int)((short)ec.ColumnIndex));
			}
			if (!(ptg is AbstractFunctionPtg))
			{
				throw new Exception("Unexpected operation ptg class (" + ptg.GetType().Name + ")");
			}
			AbstractFunctionPtg abstractFunctionPtg = (AbstractFunctionPtg)ptg;
			int functionIndex = (int)abstractFunctionPtg.GetFunctionIndex();
			int num = functionIndex;
			if (num == 148)
			{
				return Indirect.instance.Evaluate(args, ec);
			}
			if (num != 255)
			{
				return FunctionEval.GetBasicFunction(functionIndex).Evaluate(args, ec.RowIndex, ec.ColumnIndex);
			}
			return UserDefinedFunction.instance.Evaluate(args, ec);
		}

		// Token: 0x04000410 RID: 1040
		private static Type[] OPERATION_CONSTRUCTOR_CLASS_ARRAY = new Type[]
		{
			typeof(Ptg)
		};

		// Token: 0x04000411 RID: 1041
		private static Hashtable _instancesByPtgClass = OperationEvaluatorFactory.InitialiseInstancesMap();
	}
}

using System;
using System.Collections;
using System.Reflection;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Formula.Functions;
using NPOI.SS.Formula.PTG;

namespace NPOI.SS.Formula
{
	// Token: 0x020004CD RID: 1229
	internal class OperationEvaluatorFactory
	{
		// Token: 0x06002ACC RID: 10956 RVA: 0x0008ACEC File Offset: 0x00088EEC
		private OperationEvaluatorFactory()
		{
		}

		// Token: 0x06002ACD RID: 10957 RVA: 0x0008ACF4 File Offset: 0x00088EF4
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
					ConcatPtg.instance,
					ConcatEval.instance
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
				},
				{
					IntersectionPtg.instance,
					IntersectionEval.instance
				}
			};
		}

		// Token: 0x06002ACE RID: 10958 RVA: 0x0008AE1C File Offset: 0x0008901C
		private static void Add(Hashtable m, OperationPtg ptgKey, Function instance)
		{
			ConstructorInfo[] constructors = ptgKey.GetType().GetConstructors();
			if (constructors.Length > 1 || (constructors.Length > 0 && !constructors[0].IsPrivate))
			{
				throw new Exception("Failed to verify instance (" + ptgKey.GetType().Name + ") is a singleton.");
			}
			m[ptgKey] = instance;
		}

		// Token: 0x06002ACF RID: 10959 RVA: 0x0008AE74 File Offset: 0x00089074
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
			int functionIndex = (int)abstractFunctionPtg.FunctionIndex;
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

		// Token: 0x040013F9 RID: 5113
		private static Type[] OPERATION_CONSTRUCTOR_CLASS_ARRAY = new Type[]
		{
			typeof(Ptg)
		};

		// Token: 0x040013FA RID: 5114
		private static Hashtable _instancesByPtgClass = OperationEvaluatorFactory.InitialiseInstancesMap();
	}
}

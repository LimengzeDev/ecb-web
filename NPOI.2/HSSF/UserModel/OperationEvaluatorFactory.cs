using System;
using System.Collections;
using System.Reflection;
using NPOI.HSSF.Record.Formula;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000130 RID: 304
	internal class OperationEvaluatorFactory
	{
		// Token: 0x06000A8E RID: 2702 RVA: 0x000189F1 File Offset: 0x00016BF1
		private OperationEvaluatorFactory()
		{
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x000189FC File Offset: 0x00016BFC
		private static Hashtable InitialiseConstructorsMap()
		{
			return new Hashtable(32)
			{
				{
					typeof(AddPtg),
					typeof(AddEval)
				},
				{
					typeof(DividePtg),
					typeof(DivideEval)
				},
				{
					typeof(EqualPtg),
					typeof(EqualEval)
				},
				{
					typeof(MultiplyPtg),
					typeof(MultiplyEval)
				},
				{
					typeof(ConcatPtg),
					typeof(ConcatEval)
				},
				{
					typeof(GreaterEqualPtg),
					typeof(GreaterEqualEval)
				},
				{
					typeof(GreaterThanPtg),
					typeof(GreaterThanEval)
				},
				{
					typeof(LessEqualPtg),
					typeof(LessEqualEval)
				},
				{
					typeof(LessThanPtg),
					typeof(LessThanEval)
				},
				{
					typeof(NotEqualPtg),
					typeof(NotEqualEval)
				},
				{
					typeof(PercentPtg),
					typeof(PercentEval)
				},
				{
					typeof(PowerPtg),
					typeof(PowerEval)
				},
				{
					typeof(SubtractPtg),
					typeof(SubtractEval)
				},
				{
					typeof(UnaryMinusPtg),
					typeof(UnaryMinusEval)
				},
				{
					typeof(UnaryPlusPtg),
					typeof(UnaryPlusEval)
				}
			};
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00018B98 File Offset: 0x00016D98
		private static void Add(Hashtable m, Type ptgClass, Type evalClass)
		{
			if (!typeof(Ptg).IsAssignableFrom(ptgClass))
			{
				throw new ArgumentException("Expected Ptg subclass");
			}
			if (!typeof(OperationEval).IsAssignableFrom(evalClass))
			{
				throw new ArgumentException("Expected OperationEval subclass");
			}
			if (!evalClass.IsPublic)
			{
				throw new Exception("Eval class must be public");
			}
			if (evalClass.IsAbstract)
			{
				throw new Exception("Eval class must not be abstract");
			}
			ConstructorInfo constructor;
			try
			{
				constructor = evalClass.GetConstructor(OperationEvaluatorFactory.OPERATION_CONSTRUCTOR_CLASS_ARRAY);
			}
			catch (Exception)
			{
				throw;
			}
			if (!constructor.IsPublic)
			{
				throw new Exception("Eval constructor must be public");
			}
			m[ptgClass] = constructor;
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00018C44 File Offset: 0x00016E44
		public static OperationEval Create(OperationPtg ptg)
		{
			if (ptg == null)
			{
				throw new ArgumentException("ptg must not be null");
			}
			Type type = ptg.GetType();
			ConstructorInfo constructorInfo = (ConstructorInfo)OperationEvaluatorFactory._constructorsByPtgClass[type];
			if (constructorInfo != null)
			{
				object[] parameters = new object[]
				{
					ptg
				};
				object obj;
				try
				{
					obj = constructorInfo.Invoke(parameters);
				}
				catch (Exception)
				{
					throw;
				}
				return (OperationEval)obj;
			}
			if (type == typeof(ExpPtg))
			{
				throw new Exception("ExpPtg currently not supported");
			}
			throw new Exception("Unexpected operation ptg class (" + type.Name + ")");
		}

		// Token: 0x0400041D RID: 1053
		private static Type[] OPERATION_CONSTRUCTOR_CLASS_ARRAY = new Type[]
		{
			typeof(Ptg)
		};

		// Token: 0x0400041E RID: 1054
		private static Hashtable _constructorsByPtgClass = OperationEvaluatorFactory.InitialiseConstructorsMap();
	}
}

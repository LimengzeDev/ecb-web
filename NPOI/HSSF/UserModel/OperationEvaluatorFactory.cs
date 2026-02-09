using System;
using System.Collections;
using System.Reflection;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Formula.PTG;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020003BB RID: 955
	internal class OperationEvaluatorFactory
	{
		// Token: 0x06002638 RID: 9784 RVA: 0x00079EB0 File Offset: 0x000780B0
		private OperationEvaluatorFactory()
		{
		}

		// Token: 0x06002639 RID: 9785 RVA: 0x00079EB8 File Offset: 0x000780B8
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

		// Token: 0x0600263A RID: 9786 RVA: 0x0007A054 File Offset: 0x00078254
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

		// Token: 0x0600263B RID: 9787 RVA: 0x0007A100 File Offset: 0x00078300
		public static OperationEval Create(OperationPtg ptg)
		{
			if (ptg == null)
			{
				throw new ArgumentException("ptg must not be null");
			}
			Type type = ptg.GetType();
			ConstructorInfo constructorInfo = (ConstructorInfo)OperationEvaluatorFactory._constructorsByPtgClass[type];
			if (!(constructorInfo == null))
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

		// Token: 0x0400128A RID: 4746
		private static Type[] OPERATION_CONSTRUCTOR_CLASS_ARRAY = new Type[]
		{
			typeof(Ptg)
		};

		// Token: 0x0400128B RID: 4747
		private static Hashtable _constructorsByPtgClass = OperationEvaluatorFactory.InitialiseConstructorsMap();
	}
}

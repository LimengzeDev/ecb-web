using System;
using NPOI.HSSF.Record.Formula.Eval;
using NPOI.HSSF.Record.Formula.Functions;

namespace NPOI.SS.Formula
{
	// Token: 0x020001CB RID: 459
	public class UserDefinedFunction : FreeRefFunction
	{
		// Token: 0x06001157 RID: 4439 RVA: 0x0002E2F4 File Offset: 0x0002C4F4
		private UserDefinedFunction()
		{
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x0002E2FC File Offset: 0x0002C4FC
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			int num = args.Length;
			if (num < 1)
			{
				throw new Exception("function name argument missing");
			}
			ValueEval valueEval = args[0];
			string text = string.Empty;
			if (valueEval is NameEval)
			{
				text = ((NameEval)valueEval).FunctionName;
			}
			else
			{
				if (!(valueEval is NameXEval))
				{
					throw new Exception("First argument should be a NameEval, but got (" + valueEval.GetType().Name + ")");
				}
				text = ec.GetWorkbook().ResolveNameXText(((NameXEval)valueEval).Ptg);
			}
			FreeRefFunction freeRefFunction = ec.FindUserDefinedFunction(text);
			if (freeRefFunction == null)
			{
				throw new NotImplementedException(text);
			}
			int num2 = num - 1;
			ValueEval[] array = new ValueEval[num2];
			Array.Copy(args, 1, array, 0, num2);
			return freeRefFunction.Evaluate(array, ec);
		}

		// Token: 0x04000782 RID: 1922
		public static FreeRefFunction instance = new UserDefinedFunction();
	}
}

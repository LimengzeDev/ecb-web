using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Formula.Functions;

namespace NPOI.SS.Formula
{
	// Token: 0x02000513 RID: 1299
	public class UserDefinedFunction : FreeRefFunction
	{
		// Token: 0x06002CA0 RID: 11424 RVA: 0x0008E979 File Offset: 0x0008CB79
		private UserDefinedFunction()
		{
		}

		// Token: 0x06002CA1 RID: 11425 RVA: 0x0008E984 File Offset: 0x0008CB84
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			int num = args.Length;
			if (num < 1)
			{
				throw new Exception("function name argument missing");
			}
			ValueEval valueEval = args[0];
			string functionName = string.Empty;
			if (!(valueEval is FunctionNameEval))
			{
				throw new Exception("First argument should be a NameEval, but got (" + valueEval.GetType().Name + ")");
			}
			functionName = ((FunctionNameEval)valueEval).FunctionName;
			FreeRefFunction freeRefFunction = ec.FindUserDefinedFunction(functionName);
			if (freeRefFunction == null)
			{
				throw new NotImplementedFunctionException(functionName);
			}
			int num2 = num - 1;
			ValueEval[] array = new ValueEval[num2];
			Array.Copy(args, 1, array, 0, num2);
			return freeRefFunction.Evaluate(array, ec);
		}

		// Token: 0x040014D7 RID: 5335
		public static FreeRefFunction instance = new UserDefinedFunction();
	}
}

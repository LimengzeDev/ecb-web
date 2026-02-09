using System;
using System.Collections;
using NPOI.SS.Formula.PTG;

namespace NPOI.SS.Formula
{
	// Token: 0x02000406 RID: 1030
	public class FormulaRenderer
	{
		// Token: 0x06002803 RID: 10243 RVA: 0x00081EBC File Offset: 0x000800BC
		public static string ToFormulaString(IFormulaRenderingWorkbook book, Ptg[] ptgs)
		{
			if (ptgs == null || ptgs.Length == 0)
			{
				throw new ArgumentException("ptgs must not be null");
			}
			Stack stack = new Stack();
			foreach (Ptg ptg in ptgs)
			{
				if (!(ptg is MemAreaPtg) && !(ptg is MemFuncPtg) && !(ptg is MemErrPtg))
				{
					if (ptg is ParenthesisPtg)
					{
						string str = (string)stack.Pop();
						stack.Push("(" + str + ")");
					}
					else if (ptg is AttrPtg)
					{
						AttrPtg attrPtg = (AttrPtg)ptg;
						if (!attrPtg.IsOptimizedIf && !attrPtg.IsOptimizedChoose && !attrPtg.IsSkip && !attrPtg.IsSpace && !attrPtg.IsSemiVolatile)
						{
							if (!attrPtg.IsSum)
							{
								throw new Exception("Unexpected tAttr: " + attrPtg.ToString());
							}
							string[] operands = FormulaRenderer.GetOperands(stack, attrPtg.NumberOfOperands);
							stack.Push(attrPtg.ToFormulaString(operands));
						}
					}
					else if (ptg is WorkbookDependentFormula)
					{
						WorkbookDependentFormula workbookDependentFormula = (WorkbookDependentFormula)ptg;
						stack.Push(workbookDependentFormula.ToFormulaString(book));
					}
					else if (!(ptg is OperationPtg))
					{
						stack.Push(ptg.ToFormulaString());
					}
					else
					{
						OperationPtg operationPtg = (OperationPtg)ptg;
						string[] operands2 = FormulaRenderer.GetOperands(stack, operationPtg.NumberOfOperands);
						stack.Push(operationPtg.ToFormulaString(operands2));
					}
				}
			}
			if (stack.Count == 0)
			{
				throw new InvalidOperationException("Stack underflow");
			}
			string result = (string)stack.Pop();
			if (stack.Count != 0)
			{
				throw new InvalidOperationException("too much stuff left on the stack");
			}
			return result;
		}

		// Token: 0x06002804 RID: 10244 RVA: 0x0008206C File Offset: 0x0008026C
		private static string[] GetOperands(Stack stack, int nOperands)
		{
			string[] array = new string[nOperands];
			for (int i = nOperands - 1; i >= 0; i--)
			{
				if (stack.Count == 0)
				{
					string message = string.Concat(new object[]
					{
						"Too few arguments supplied to operation. Expected (",
						nOperands,
						") operands but got (",
						nOperands - i - 1,
						")"
					});
					throw new InvalidOperationException(message);
				}
				array[i] = (string)stack.Pop();
			}
			return array;
		}
	}
}

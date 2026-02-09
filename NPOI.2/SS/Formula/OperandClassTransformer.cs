using System;
using NPOI.HSSF.Record.Formula;

namespace NPOI.SS.Formula
{
	// Token: 0x02000289 RID: 649
	internal class OperandClassTransformer
	{
		// Token: 0x0600178A RID: 6026 RVA: 0x00041E8E File Offset: 0x0004008E
		public OperandClassTransformer(FormulaType formulaType)
		{
			this._formulaType = formulaType;
		}

		// Token: 0x0600178B RID: 6027 RVA: 0x00041EA0 File Offset: 0x000400A0
		public void TransformFormula(ParseNode rootNode)
		{
			FormulaType formulaType = this._formulaType;
			byte desiredOperandClass;
			if (formulaType != FormulaType.CELL)
			{
				switch (formulaType)
				{
				case FormulaType.NAMEDRANGE:
				case FormulaType.DATAVALIDATION_LIST:
					desiredOperandClass = 0;
					break;
				default:
					throw new Exception("Incomplete code - formula type (" + this._formulaType + ") not supported yet");
				}
			}
			else
			{
				desiredOperandClass = 32;
			}
			this.TransformNode(rootNode, desiredOperandClass, false);
		}

		// Token: 0x0600178C RID: 6028 RVA: 0x00041EFC File Offset: 0x000400FC
		private void TransformNode(ParseNode node, byte desiredOperandClass, bool callerForceArrayFlag)
		{
			Ptg token = node.GetToken();
			ParseNode[] children = node.GetChildren();
			bool flag = OperandClassTransformer.IsSimpleValueFunction(token);
			if (flag)
			{
				bool callerForceArrayFlag2 = desiredOperandClass == 64;
				for (int i = 0; i < children.Length; i++)
				{
					this.TransformNode(children[i], desiredOperandClass, callerForceArrayFlag2);
				}
				this.SetSimpleValueFuncClass((AbstractFunctionPtg)token, desiredOperandClass, callerForceArrayFlag);
				return;
			}
			if (token is ValueOperatorPtg || token is ControlPtg)
			{
				byte desiredOperandClass2 = (desiredOperandClass == 0) ? 32 : desiredOperandClass;
				for (int j = 0; j < children.Length; j++)
				{
					this.TransformNode(children[j], desiredOperandClass2, callerForceArrayFlag);
				}
				return;
			}
			if (token is AbstractFunctionPtg)
			{
				this.TransformFunctionNode((AbstractFunctionPtg)token, children, desiredOperandClass, callerForceArrayFlag);
				return;
			}
			if (children.Length > 0)
			{
				if (token is OperationPtg)
				{
					return;
				}
				throw new InvalidOperationException("Node should not have any children");
			}
			else
			{
				if (token.IsBaseToken)
				{
					return;
				}
				token.PtgClass = this.TransformClass(token.PtgClass, desiredOperandClass, callerForceArrayFlag);
				return;
			}
		}

		// Token: 0x0600178D RID: 6029 RVA: 0x00041FE0 File Offset: 0x000401E0
		private static bool IsSimpleValueFunction(Ptg token)
		{
			if (!(token is AbstractFunctionPtg))
			{
				return false;
			}
			AbstractFunctionPtg abstractFunctionPtg = (AbstractFunctionPtg)token;
			if (abstractFunctionPtg.DefaultOperandClass != 32)
			{
				return false;
			}
			int numberOfOperands = abstractFunctionPtg.NumberOfOperands;
			for (int i = numberOfOperands - 1; i >= 0; i--)
			{
				if (abstractFunctionPtg.GetParameterClass(i) != 32)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600178E RID: 6030 RVA: 0x00042030 File Offset: 0x00040230
		private byte TransformClass(byte currentOperandClass, byte desiredOperandClass, bool callerForceArrayFlag)
		{
			if (desiredOperandClass != 0)
			{
				if (desiredOperandClass != 32)
				{
					if (desiredOperandClass == 64)
					{
						return 64;
					}
				}
				else if (!callerForceArrayFlag)
				{
					return 32;
				}
				throw new InvalidOperationException("Unexpected operand class (" + desiredOperandClass + ")");
			}
			if (!callerForceArrayFlag)
			{
				return currentOperandClass;
			}
			return 0;
		}

		// Token: 0x0600178F RID: 6031 RVA: 0x0004207C File Offset: 0x0004027C
		private void TransformFunctionNode(AbstractFunctionPtg afp, ParseNode[] children, byte desiredOperandClass, bool callerForceArrayFlag)
		{
			byte defaultOperandClass = afp.DefaultOperandClass;
			bool callerForceArrayFlag2;
			if (callerForceArrayFlag)
			{
				byte b = defaultOperandClass;
				if (b != 0)
				{
					if (b != 32)
					{
						if (b != 64)
						{
							throw new InvalidOperationException("Unexpected operand class (" + defaultOperandClass + ")");
						}
						afp.PtgClass = 64;
						callerForceArrayFlag2 = false;
					}
					else
					{
						afp.PtgClass = 64;
						callerForceArrayFlag2 = true;
					}
				}
				else
				{
					if (desiredOperandClass == 0)
					{
						afp.PtgClass = 0;
					}
					else
					{
						afp.PtgClass = 64;
					}
					callerForceArrayFlag2 = false;
				}
			}
			else if (defaultOperandClass == desiredOperandClass)
			{
				callerForceArrayFlag2 = false;
				afp.PtgClass = defaultOperandClass;
			}
			else if (desiredOperandClass != 0)
			{
				if (desiredOperandClass != 32)
				{
					if (desiredOperandClass != 64)
					{
						throw new InvalidOperationException("Unexpected operand class (" + desiredOperandClass + ")");
					}
					byte b2 = defaultOperandClass;
					if (b2 != 0)
					{
						if (b2 != 32)
						{
							throw new InvalidOperationException("Unexpected operand class (" + defaultOperandClass + ")");
						}
						afp.PtgClass = 64;
					}
					else
					{
						afp.PtgClass = 0;
					}
					callerForceArrayFlag2 = (defaultOperandClass == 32);
				}
				else
				{
					afp.PtgClass = 32;
					callerForceArrayFlag2 = false;
				}
			}
			else
			{
				byte b3 = defaultOperandClass;
				if (b3 != 32)
				{
					if (b3 != 64)
					{
						throw new InvalidOperationException("Unexpected operand class (" + defaultOperandClass + ")");
					}
					afp.PtgClass = 64;
				}
				else
				{
					afp.PtgClass = 32;
				}
				callerForceArrayFlag2 = false;
			}
			for (int i = 0; i < children.Length; i++)
			{
				ParseNode node = children[i];
				byte parameterClass = afp.GetParameterClass(i);
				this.TransformNode(node, parameterClass, callerForceArrayFlag2);
			}
		}

		// Token: 0x06001790 RID: 6032 RVA: 0x00042200 File Offset: 0x00040400
		private void SetSimpleValueFuncClass(AbstractFunctionPtg afp, byte desiredOperandClass, bool callerForceArrayFlag)
		{
			if (callerForceArrayFlag || desiredOperandClass == 64)
			{
				afp.PtgClass = 64;
				return;
			}
			afp.PtgClass = 32;
		}

		// Token: 0x04000B49 RID: 2889
		private FormulaType _formulaType;
	}
}

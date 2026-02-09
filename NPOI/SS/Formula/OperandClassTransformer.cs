using System;
using NPOI.SS.Formula.PTG;

namespace NPOI.SS.Formula
{
	// Token: 0x020004CB RID: 1227
	internal class OperandClassTransformer
	{
		// Token: 0x06002AA9 RID: 10921 RVA: 0x00089FFB File Offset: 0x000881FB
		public OperandClassTransformer(FormulaType formulaType)
		{
			this._formulaType = formulaType;
		}

		// Token: 0x06002AAA RID: 10922 RVA: 0x0008A00C File Offset: 0x0008820C
		public void TransformFormula(ParseNode rootNode)
		{
			byte desiredOperandClass;
			switch (this._formulaType)
			{
			case FormulaType.Cell:
				desiredOperandClass = 32;
				goto IL_55;
			case FormulaType.Array:
				desiredOperandClass = 64;
				goto IL_55;
			case FormulaType.NamedRange:
			case FormulaType.DataValidationList:
				desiredOperandClass = 0;
				goto IL_55;
			}
			throw new Exception("Incomplete code - formula type (" + this._formulaType + ") not supported yet");
			IL_55:
			this.TransformNode(rootNode, desiredOperandClass, false);
		}

		// Token: 0x06002AAB RID: 10923 RVA: 0x0008A078 File Offset: 0x00088278
		private void TransformNode(ParseNode node, byte desiredOperandClass, bool callerForceArrayFlag)
		{
			Ptg ptg = node.GetToken();
			ParseNode[] children = node.GetChildren();
			bool flag = OperandClassTransformer.IsSimpleValueFunction(ptg);
			if (flag)
			{
				bool callerForceArrayFlag2 = desiredOperandClass == 64;
				for (int i = 0; i < children.Length; i++)
				{
					this.TransformNode(children[i], desiredOperandClass, callerForceArrayFlag2);
				}
				this.SetSimpleValueFuncClass((AbstractFunctionPtg)ptg, desiredOperandClass, callerForceArrayFlag);
				return;
			}
			if (OperandClassTransformer.IsSingleArgSum(ptg))
			{
				ptg = FuncVarPtg.SUM;
			}
			if (ptg is ValueOperatorPtg || ptg is ControlPtg || ptg is MemFuncPtg || ptg is MemAreaPtg || ptg is UnionPtg)
			{
				byte desiredOperandClass2 = (desiredOperandClass == 0) ? 32 : desiredOperandClass;
				for (int j = 0; j < children.Length; j++)
				{
					this.TransformNode(children[j], desiredOperandClass2, callerForceArrayFlag);
				}
				return;
			}
			if (ptg is AbstractFunctionPtg)
			{
				this.TransformFunctionNode((AbstractFunctionPtg)ptg, children, desiredOperandClass, callerForceArrayFlag);
				return;
			}
			if (children.Length > 0)
			{
				if (ptg is OperationPtg)
				{
					return;
				}
				throw new InvalidOperationException("Node should not have any children");
			}
			else
			{
				if (ptg.IsBaseToken)
				{
					return;
				}
				ptg.PtgClass = this.TransformClass(ptg.PtgClass, desiredOperandClass, callerForceArrayFlag);
				return;
			}
		}

		// Token: 0x06002AAC RID: 10924 RVA: 0x0008A180 File Offset: 0x00088380
		private static bool IsSingleArgSum(Ptg token)
		{
			if (token is AttrPtg)
			{
				AttrPtg attrPtg = (AttrPtg)token;
				return attrPtg.IsSum;
			}
			return false;
		}

		// Token: 0x06002AAD RID: 10925 RVA: 0x0008A1A4 File Offset: 0x000883A4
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

		// Token: 0x06002AAE RID: 10926 RVA: 0x0008A1F4 File Offset: 0x000883F4
		private byte TransformClass(byte currentOperandClass, byte desiredOperandClass, bool callerForceArrayFlag)
		{
			if (desiredOperandClass != 0)
			{
				if (desiredOperandClass != 32)
				{
					if (desiredOperandClass != 64)
					{
						throw new InvalidOperationException("Unexpected operand class (" + desiredOperandClass + ")");
					}
					return 64;
				}
				else
				{
					if (!callerForceArrayFlag)
					{
						return 32;
					}
					return 64;
				}
			}
			else
			{
				if (!callerForceArrayFlag)
				{
					return currentOperandClass;
				}
				return 0;
			}
		}

		// Token: 0x06002AAF RID: 10927 RVA: 0x0008A240 File Offset: 0x00088440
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

		// Token: 0x06002AB0 RID: 10928 RVA: 0x0008A3C4 File Offset: 0x000885C4
		private void SetSimpleValueFuncClass(AbstractFunctionPtg afp, byte desiredOperandClass, bool callerForceArrayFlag)
		{
			if (callerForceArrayFlag || desiredOperandClass == 64)
			{
				afp.PtgClass = 64;
				return;
			}
			afp.PtgClass = 32;
		}

		// Token: 0x040013F1 RID: 5105
		private FormulaType _formulaType;
	}
}

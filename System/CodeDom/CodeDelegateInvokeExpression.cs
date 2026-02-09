using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x0200062C RID: 1580
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeDelegateInvokeExpression : CodeExpression
	{
		// Token: 0x0600399F RID: 14751 RVA: 0x000F24AF File Offset: 0x000F06AF
		public CodeDelegateInvokeExpression()
		{
		}

		// Token: 0x060039A0 RID: 14752 RVA: 0x000F24C2 File Offset: 0x000F06C2
		public CodeDelegateInvokeExpression(CodeExpression targetObject)
		{
			this.TargetObject = targetObject;
		}

		// Token: 0x060039A1 RID: 14753 RVA: 0x000F24DC File Offset: 0x000F06DC
		public CodeDelegateInvokeExpression(CodeExpression targetObject, params CodeExpression[] parameters)
		{
			this.TargetObject = targetObject;
			this.Parameters.AddRange(parameters);
		}

		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x060039A2 RID: 14754 RVA: 0x000F2502 File Offset: 0x000F0702
		// (set) Token: 0x060039A3 RID: 14755 RVA: 0x000F250A File Offset: 0x000F070A
		public CodeExpression TargetObject
		{
			get
			{
				return this.targetObject;
			}
			set
			{
				this.targetObject = value;
			}
		}

		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x060039A4 RID: 14756 RVA: 0x000F2513 File Offset: 0x000F0713
		public CodeExpressionCollection Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x04002BA0 RID: 11168
		private CodeExpression targetObject;

		// Token: 0x04002BA1 RID: 11169
		private CodeExpressionCollection parameters = new CodeExpressionCollection();
	}
}

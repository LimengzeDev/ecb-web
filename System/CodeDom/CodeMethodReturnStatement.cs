using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000641 RID: 1601
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeMethodReturnStatement : CodeStatement
	{
		// Token: 0x06003A30 RID: 14896 RVA: 0x000F2FCE File Offset: 0x000F11CE
		public CodeMethodReturnStatement()
		{
		}

		// Token: 0x06003A31 RID: 14897 RVA: 0x000F2FD6 File Offset: 0x000F11D6
		public CodeMethodReturnStatement(CodeExpression expression)
		{
			this.Expression = expression;
		}

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x06003A32 RID: 14898 RVA: 0x000F2FE5 File Offset: 0x000F11E5
		// (set) Token: 0x06003A33 RID: 14899 RVA: 0x000F2FED File Offset: 0x000F11ED
		public CodeExpression Expression
		{
			get
			{
				return this.expression;
			}
			set
			{
				this.expression = value;
			}
		}

		// Token: 0x04002BD4 RID: 11220
		private CodeExpression expression;
	}
}

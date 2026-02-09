using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000634 RID: 1588
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeExpressionStatement : CodeStatement
	{
		// Token: 0x060039CE RID: 14798 RVA: 0x000F27E0 File Offset: 0x000F09E0
		public CodeExpressionStatement()
		{
		}

		// Token: 0x060039CF RID: 14799 RVA: 0x000F27E8 File Offset: 0x000F09E8
		public CodeExpressionStatement(CodeExpression expression)
		{
			this.expression = expression;
		}

		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x060039D0 RID: 14800 RVA: 0x000F27F7 File Offset: 0x000F09F7
		// (set) Token: 0x060039D1 RID: 14801 RVA: 0x000F27FF File Offset: 0x000F09FF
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

		// Token: 0x04002BA6 RID: 11174
		private CodeExpression expression;
	}
}

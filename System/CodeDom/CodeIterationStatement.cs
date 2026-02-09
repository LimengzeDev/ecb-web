using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000638 RID: 1592
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeIterationStatement : CodeStatement
	{
		// Token: 0x060039E1 RID: 14817 RVA: 0x000F28EB File Offset: 0x000F0AEB
		public CodeIterationStatement()
		{
		}

		// Token: 0x060039E2 RID: 14818 RVA: 0x000F28FE File Offset: 0x000F0AFE
		public CodeIterationStatement(CodeStatement initStatement, CodeExpression testExpression, CodeStatement incrementStatement, params CodeStatement[] statements)
		{
			this.InitStatement = initStatement;
			this.TestExpression = testExpression;
			this.IncrementStatement = incrementStatement;
			this.Statements.AddRange(statements);
		}

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x060039E3 RID: 14819 RVA: 0x000F2933 File Offset: 0x000F0B33
		// (set) Token: 0x060039E4 RID: 14820 RVA: 0x000F293B File Offset: 0x000F0B3B
		public CodeStatement InitStatement
		{
			get
			{
				return this.initStatement;
			}
			set
			{
				this.initStatement = value;
			}
		}

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x060039E5 RID: 14821 RVA: 0x000F2944 File Offset: 0x000F0B44
		// (set) Token: 0x060039E6 RID: 14822 RVA: 0x000F294C File Offset: 0x000F0B4C
		public CodeExpression TestExpression
		{
			get
			{
				return this.testExpression;
			}
			set
			{
				this.testExpression = value;
			}
		}

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x060039E7 RID: 14823 RVA: 0x000F2955 File Offset: 0x000F0B55
		// (set) Token: 0x060039E8 RID: 14824 RVA: 0x000F295D File Offset: 0x000F0B5D
		public CodeStatement IncrementStatement
		{
			get
			{
				return this.incrementStatement;
			}
			set
			{
				this.incrementStatement = value;
			}
		}

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x060039E9 RID: 14825 RVA: 0x000F2966 File Offset: 0x000F0B66
		public CodeStatementCollection Statements
		{
			get
			{
				return this.statements;
			}
		}

		// Token: 0x04002BAC RID: 11180
		private CodeStatement initStatement;

		// Token: 0x04002BAD RID: 11181
		private CodeExpression testExpression;

		// Token: 0x04002BAE RID: 11182
		private CodeStatement incrementStatement;

		// Token: 0x04002BAF RID: 11183
		private CodeStatementCollection statements = new CodeStatementCollection();
	}
}

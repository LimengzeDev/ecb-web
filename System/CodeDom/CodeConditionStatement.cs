using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000628 RID: 1576
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeConditionStatement : CodeStatement
	{
		// Token: 0x06003989 RID: 14729 RVA: 0x000F230B File Offset: 0x000F050B
		public CodeConditionStatement()
		{
		}

		// Token: 0x0600398A RID: 14730 RVA: 0x000F2329 File Offset: 0x000F0529
		public CodeConditionStatement(CodeExpression condition, params CodeStatement[] trueStatements)
		{
			this.Condition = condition;
			this.TrueStatements.AddRange(trueStatements);
		}

		// Token: 0x0600398B RID: 14731 RVA: 0x000F235A File Offset: 0x000F055A
		public CodeConditionStatement(CodeExpression condition, CodeStatement[] trueStatements, CodeStatement[] falseStatements)
		{
			this.Condition = condition;
			this.TrueStatements.AddRange(trueStatements);
			this.FalseStatements.AddRange(falseStatements);
		}

		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x0600398C RID: 14732 RVA: 0x000F2397 File Offset: 0x000F0597
		// (set) Token: 0x0600398D RID: 14733 RVA: 0x000F239F File Offset: 0x000F059F
		public CodeExpression Condition
		{
			get
			{
				return this.condition;
			}
			set
			{
				this.condition = value;
			}
		}

		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x0600398E RID: 14734 RVA: 0x000F23A8 File Offset: 0x000F05A8
		public CodeStatementCollection TrueStatements
		{
			get
			{
				return this.trueStatments;
			}
		}

		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x0600398F RID: 14735 RVA: 0x000F23B0 File Offset: 0x000F05B0
		public CodeStatementCollection FalseStatements
		{
			get
			{
				return this.falseStatments;
			}
		}

		// Token: 0x04002B97 RID: 11159
		private CodeExpression condition;

		// Token: 0x04002B98 RID: 11160
		private CodeStatementCollection trueStatments = new CodeStatementCollection();

		// Token: 0x04002B99 RID: 11161
		private CodeStatementCollection falseStatments = new CodeStatementCollection();
	}
}

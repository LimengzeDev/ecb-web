using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000658 RID: 1624
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeTryCatchFinallyStatement : CodeStatement
	{
		// Token: 0x06003AD2 RID: 15058 RVA: 0x000F3CC8 File Offset: 0x000F1EC8
		public CodeTryCatchFinallyStatement()
		{
		}

		// Token: 0x06003AD3 RID: 15059 RVA: 0x000F3CF4 File Offset: 0x000F1EF4
		public CodeTryCatchFinallyStatement(CodeStatement[] tryStatements, CodeCatchClause[] catchClauses)
		{
			this.TryStatements.AddRange(tryStatements);
			this.CatchClauses.AddRange(catchClauses);
		}

		// Token: 0x06003AD4 RID: 15060 RVA: 0x000F3D40 File Offset: 0x000F1F40
		public CodeTryCatchFinallyStatement(CodeStatement[] tryStatements, CodeCatchClause[] catchClauses, CodeStatement[] finallyStatements)
		{
			this.TryStatements.AddRange(tryStatements);
			this.CatchClauses.AddRange(catchClauses);
			this.FinallyStatements.AddRange(finallyStatements);
		}

		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x06003AD5 RID: 15061 RVA: 0x000F3D98 File Offset: 0x000F1F98
		public CodeStatementCollection TryStatements
		{
			get
			{
				return this.tryStatments;
			}
		}

		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x06003AD6 RID: 15062 RVA: 0x000F3DA0 File Offset: 0x000F1FA0
		public CodeCatchClauseCollection CatchClauses
		{
			get
			{
				return this.catchClauses;
			}
		}

		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x06003AD7 RID: 15063 RVA: 0x000F3DA8 File Offset: 0x000F1FA8
		public CodeStatementCollection FinallyStatements
		{
			get
			{
				return this.finallyStatments;
			}
		}

		// Token: 0x04002C01 RID: 11265
		private CodeStatementCollection tryStatments = new CodeStatementCollection();

		// Token: 0x04002C02 RID: 11266
		private CodeStatementCollection finallyStatments = new CodeStatementCollection();

		// Token: 0x04002C03 RID: 11267
		private CodeCatchClauseCollection catchClauses = new CodeCatchClauseCollection();
	}
}

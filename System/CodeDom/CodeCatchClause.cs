using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000621 RID: 1569
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeCatchClause
	{
		// Token: 0x0600394B RID: 14667 RVA: 0x000F1E9A File Offset: 0x000F009A
		public CodeCatchClause()
		{
		}

		// Token: 0x0600394C RID: 14668 RVA: 0x000F1EA2 File Offset: 0x000F00A2
		public CodeCatchClause(string localName)
		{
			this.localName = localName;
		}

		// Token: 0x0600394D RID: 14669 RVA: 0x000F1EB1 File Offset: 0x000F00B1
		public CodeCatchClause(string localName, CodeTypeReference catchExceptionType)
		{
			this.localName = localName;
			this.catchExceptionType = catchExceptionType;
		}

		// Token: 0x0600394E RID: 14670 RVA: 0x000F1EC7 File Offset: 0x000F00C7
		public CodeCatchClause(string localName, CodeTypeReference catchExceptionType, params CodeStatement[] statements)
		{
			this.localName = localName;
			this.catchExceptionType = catchExceptionType;
			this.Statements.AddRange(statements);
		}

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x0600394F RID: 14671 RVA: 0x000F1EE9 File Offset: 0x000F00E9
		// (set) Token: 0x06003950 RID: 14672 RVA: 0x000F1EFF File Offset: 0x000F00FF
		public string LocalName
		{
			get
			{
				if (this.localName != null)
				{
					return this.localName;
				}
				return string.Empty;
			}
			set
			{
				this.localName = value;
			}
		}

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x06003951 RID: 14673 RVA: 0x000F1F08 File Offset: 0x000F0108
		// (set) Token: 0x06003952 RID: 14674 RVA: 0x000F1F2D File Offset: 0x000F012D
		public CodeTypeReference CatchExceptionType
		{
			get
			{
				if (this.catchExceptionType == null)
				{
					this.catchExceptionType = new CodeTypeReference(typeof(Exception));
				}
				return this.catchExceptionType;
			}
			set
			{
				this.catchExceptionType = value;
			}
		}

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x06003953 RID: 14675 RVA: 0x000F1F36 File Offset: 0x000F0136
		public CodeStatementCollection Statements
		{
			get
			{
				if (this.statements == null)
				{
					this.statements = new CodeStatementCollection();
				}
				return this.statements;
			}
		}

		// Token: 0x04002B89 RID: 11145
		private CodeStatementCollection statements;

		// Token: 0x04002B8A RID: 11146
		private CodeTypeReference catchExceptionType;

		// Token: 0x04002B8B RID: 11147
		private string localName;
	}
}

using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000625 RID: 1573
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeCommentStatement : CodeStatement
	{
		// Token: 0x06003970 RID: 14704 RVA: 0x000F2123 File Offset: 0x000F0323
		public CodeCommentStatement()
		{
		}

		// Token: 0x06003971 RID: 14705 RVA: 0x000F212B File Offset: 0x000F032B
		public CodeCommentStatement(CodeComment comment)
		{
			this.comment = comment;
		}

		// Token: 0x06003972 RID: 14706 RVA: 0x000F213A File Offset: 0x000F033A
		public CodeCommentStatement(string text)
		{
			this.comment = new CodeComment(text);
		}

		// Token: 0x06003973 RID: 14707 RVA: 0x000F214E File Offset: 0x000F034E
		public CodeCommentStatement(string text, bool docComment)
		{
			this.comment = new CodeComment(text, docComment);
		}

		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06003974 RID: 14708 RVA: 0x000F2163 File Offset: 0x000F0363
		// (set) Token: 0x06003975 RID: 14709 RVA: 0x000F216B File Offset: 0x000F036B
		public CodeComment Comment
		{
			get
			{
				return this.comment;
			}
			set
			{
				this.comment = value;
			}
		}

		// Token: 0x04002B91 RID: 11153
		private CodeComment comment;
	}
}

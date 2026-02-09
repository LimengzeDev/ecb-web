using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000624 RID: 1572
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeComment : CodeObject
	{
		// Token: 0x06003969 RID: 14697 RVA: 0x000F20C6 File Offset: 0x000F02C6
		public CodeComment()
		{
		}

		// Token: 0x0600396A RID: 14698 RVA: 0x000F20CE File Offset: 0x000F02CE
		public CodeComment(string text)
		{
			this.Text = text;
		}

		// Token: 0x0600396B RID: 14699 RVA: 0x000F20DD File Offset: 0x000F02DD
		public CodeComment(string text, bool docComment)
		{
			this.Text = text;
			this.docComment = docComment;
		}

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x0600396C RID: 14700 RVA: 0x000F20F3 File Offset: 0x000F02F3
		// (set) Token: 0x0600396D RID: 14701 RVA: 0x000F20FB File Offset: 0x000F02FB
		public bool DocComment
		{
			get
			{
				return this.docComment;
			}
			set
			{
				this.docComment = value;
			}
		}

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x0600396E RID: 14702 RVA: 0x000F2104 File Offset: 0x000F0304
		// (set) Token: 0x0600396F RID: 14703 RVA: 0x000F211A File Offset: 0x000F031A
		public string Text
		{
			get
			{
				if (this.text != null)
				{
					return this.text;
				}
				return string.Empty;
			}
			set
			{
				this.text = value;
			}
		}

		// Token: 0x04002B8F RID: 11151
		private string text;

		// Token: 0x04002B90 RID: 11152
		private bool docComment;
	}
}

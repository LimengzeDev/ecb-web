using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000651 RID: 1617
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeSnippetExpression : CodeExpression
	{
		// Token: 0x06003AAE RID: 15022 RVA: 0x000F3A88 File Offset: 0x000F1C88
		public CodeSnippetExpression()
		{
		}

		// Token: 0x06003AAF RID: 15023 RVA: 0x000F3A90 File Offset: 0x000F1C90
		public CodeSnippetExpression(string value)
		{
			this.Value = value;
		}

		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x06003AB0 RID: 15024 RVA: 0x000F3A9F File Offset: 0x000F1C9F
		// (set) Token: 0x06003AB1 RID: 15025 RVA: 0x000F3AB5 File Offset: 0x000F1CB5
		public string Value
		{
			get
			{
				if (this.value != null)
				{
					return this.value;
				}
				return string.Empty;
			}
			set
			{
				this.value = value;
			}
		}

		// Token: 0x04002BFA RID: 11258
		private string value;
	}
}

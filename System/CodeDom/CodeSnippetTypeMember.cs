using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000653 RID: 1619
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeSnippetTypeMember : CodeTypeMember
	{
		// Token: 0x06003AB6 RID: 15030 RVA: 0x000F3AF4 File Offset: 0x000F1CF4
		public CodeSnippetTypeMember()
		{
		}

		// Token: 0x06003AB7 RID: 15031 RVA: 0x000F3AFC File Offset: 0x000F1CFC
		public CodeSnippetTypeMember(string text)
		{
			this.Text = text;
		}

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x06003AB8 RID: 15032 RVA: 0x000F3B0B File Offset: 0x000F1D0B
		// (set) Token: 0x06003AB9 RID: 15033 RVA: 0x000F3B21 File Offset: 0x000F1D21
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

		// Token: 0x04002BFC RID: 11260
		private string text;
	}
}

using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000652 RID: 1618
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeSnippetStatement : CodeStatement
	{
		// Token: 0x06003AB2 RID: 15026 RVA: 0x000F3ABE File Offset: 0x000F1CBE
		public CodeSnippetStatement()
		{
		}

		// Token: 0x06003AB3 RID: 15027 RVA: 0x000F3AC6 File Offset: 0x000F1CC6
		public CodeSnippetStatement(string value)
		{
			this.Value = value;
		}

		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x06003AB4 RID: 15028 RVA: 0x000F3AD5 File Offset: 0x000F1CD5
		// (set) Token: 0x06003AB5 RID: 15029 RVA: 0x000F3AEB File Offset: 0x000F1CEB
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

		// Token: 0x04002BFB RID: 11259
		private string value;
	}
}

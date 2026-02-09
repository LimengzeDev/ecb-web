using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000650 RID: 1616
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeSnippetCompileUnit : CodeCompileUnit
	{
		// Token: 0x06003AA8 RID: 15016 RVA: 0x000F3A41 File Offset: 0x000F1C41
		public CodeSnippetCompileUnit()
		{
		}

		// Token: 0x06003AA9 RID: 15017 RVA: 0x000F3A49 File Offset: 0x000F1C49
		public CodeSnippetCompileUnit(string value)
		{
			this.Value = value;
		}

		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x06003AAA RID: 15018 RVA: 0x000F3A58 File Offset: 0x000F1C58
		// (set) Token: 0x06003AAB RID: 15019 RVA: 0x000F3A6E File Offset: 0x000F1C6E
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

		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x06003AAC RID: 15020 RVA: 0x000F3A77 File Offset: 0x000F1C77
		// (set) Token: 0x06003AAD RID: 15021 RVA: 0x000F3A7F File Offset: 0x000F1C7F
		public CodeLinePragma LinePragma
		{
			get
			{
				return this.linePragma;
			}
			set
			{
				this.linePragma = value;
			}
		}

		// Token: 0x04002BF8 RID: 11256
		private string value;

		// Token: 0x04002BF9 RID: 11257
		private CodeLinePragma linePragma;
	}
}

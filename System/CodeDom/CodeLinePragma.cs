using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x0200063A RID: 1594
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeLinePragma
	{
		// Token: 0x060039F1 RID: 14833 RVA: 0x000F29CB File Offset: 0x000F0BCB
		public CodeLinePragma()
		{
		}

		// Token: 0x060039F2 RID: 14834 RVA: 0x000F29D3 File Offset: 0x000F0BD3
		public CodeLinePragma(string fileName, int lineNumber)
		{
			this.FileName = fileName;
			this.LineNumber = lineNumber;
		}

		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x060039F3 RID: 14835 RVA: 0x000F29E9 File Offset: 0x000F0BE9
		// (set) Token: 0x060039F4 RID: 14836 RVA: 0x000F29FF File Offset: 0x000F0BFF
		public string FileName
		{
			get
			{
				if (this.fileName != null)
				{
					return this.fileName;
				}
				return string.Empty;
			}
			set
			{
				this.fileName = value;
			}
		}

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x060039F5 RID: 14837 RVA: 0x000F2A08 File Offset: 0x000F0C08
		// (set) Token: 0x060039F6 RID: 14838 RVA: 0x000F2A10 File Offset: 0x000F0C10
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
			set
			{
				this.lineNumber = value;
			}
		}

		// Token: 0x04002BB2 RID: 11186
		private string fileName;

		// Token: 0x04002BB3 RID: 11187
		private int lineNumber;
	}
}

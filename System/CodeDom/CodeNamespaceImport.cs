using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000644 RID: 1604
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeNamespaceImport : CodeObject
	{
		// Token: 0x06003A4F RID: 14927 RVA: 0x000F33C0 File Offset: 0x000F15C0
		public CodeNamespaceImport()
		{
		}

		// Token: 0x06003A50 RID: 14928 RVA: 0x000F33C8 File Offset: 0x000F15C8
		public CodeNamespaceImport(string nameSpace)
		{
			this.Namespace = nameSpace;
		}

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x06003A51 RID: 14929 RVA: 0x000F33D7 File Offset: 0x000F15D7
		// (set) Token: 0x06003A52 RID: 14930 RVA: 0x000F33DF File Offset: 0x000F15DF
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

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x06003A53 RID: 14931 RVA: 0x000F33E8 File Offset: 0x000F15E8
		// (set) Token: 0x06003A54 RID: 14932 RVA: 0x000F33FE File Offset: 0x000F15FE
		public string Namespace
		{
			get
			{
				if (this.nameSpace != null)
				{
					return this.nameSpace;
				}
				return string.Empty;
			}
			set
			{
				this.nameSpace = value;
			}
		}

		// Token: 0x04002BE1 RID: 11233
		private string nameSpace;

		// Token: 0x04002BE2 RID: 11234
		private CodeLinePragma linePragma;
	}
}

using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.CodeDom
{
	// Token: 0x02000654 RID: 1620
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeStatement : CodeObject
	{
		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x06003ABA RID: 15034 RVA: 0x000F3B2A File Offset: 0x000F1D2A
		// (set) Token: 0x06003ABB RID: 15035 RVA: 0x000F3B32 File Offset: 0x000F1D32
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

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x06003ABC RID: 15036 RVA: 0x000F3B3B File Offset: 0x000F1D3B
		public CodeDirectiveCollection StartDirectives
		{
			get
			{
				if (this.startDirectives == null)
				{
					this.startDirectives = new CodeDirectiveCollection();
				}
				return this.startDirectives;
			}
		}

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x06003ABD RID: 15037 RVA: 0x000F3B56 File Offset: 0x000F1D56
		public CodeDirectiveCollection EndDirectives
		{
			get
			{
				if (this.endDirectives == null)
				{
					this.endDirectives = new CodeDirectiveCollection();
				}
				return this.endDirectives;
			}
		}

		// Token: 0x04002BFD RID: 11261
		private CodeLinePragma linePragma;

		// Token: 0x04002BFE RID: 11262
		[OptionalField]
		private CodeDirectiveCollection startDirectives;

		// Token: 0x04002BFF RID: 11263
		[OptionalField]
		private CodeDirectiveCollection endDirectives;
	}
}

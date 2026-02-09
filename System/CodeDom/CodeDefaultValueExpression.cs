using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x0200062A RID: 1578
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeDefaultValueExpression : CodeExpression
	{
		// Token: 0x06003993 RID: 14739 RVA: 0x000F23F1 File Offset: 0x000F05F1
		public CodeDefaultValueExpression()
		{
		}

		// Token: 0x06003994 RID: 14740 RVA: 0x000F23F9 File Offset: 0x000F05F9
		public CodeDefaultValueExpression(CodeTypeReference type)
		{
			this.type = type;
		}

		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x06003995 RID: 14741 RVA: 0x000F2408 File Offset: 0x000F0608
		// (set) Token: 0x06003996 RID: 14742 RVA: 0x000F2428 File Offset: 0x000F0628
		public CodeTypeReference Type
		{
			get
			{
				if (this.type == null)
				{
					this.type = new CodeTypeReference("");
				}
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x04002B9C RID: 11164
		private CodeTypeReference type;
	}
}

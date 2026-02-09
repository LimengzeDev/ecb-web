using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x0200065F RID: 1631
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeTypeOfExpression : CodeExpression
	{
		// Token: 0x06003B19 RID: 15129 RVA: 0x000F442C File Offset: 0x000F262C
		public CodeTypeOfExpression()
		{
		}

		// Token: 0x06003B1A RID: 15130 RVA: 0x000F4434 File Offset: 0x000F2634
		public CodeTypeOfExpression(CodeTypeReference type)
		{
			this.Type = type;
		}

		// Token: 0x06003B1B RID: 15131 RVA: 0x000F4443 File Offset: 0x000F2643
		public CodeTypeOfExpression(string type)
		{
			this.Type = new CodeTypeReference(type);
		}

		// Token: 0x06003B1C RID: 15132 RVA: 0x000F4457 File Offset: 0x000F2657
		public CodeTypeOfExpression(Type type)
		{
			this.Type = new CodeTypeReference(type);
		}

		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x06003B1D RID: 15133 RVA: 0x000F446B File Offset: 0x000F266B
		// (set) Token: 0x06003B1E RID: 15134 RVA: 0x000F448B File Offset: 0x000F268B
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

		// Token: 0x04002C19 RID: 11289
		private CodeTypeReference type;
	}
}

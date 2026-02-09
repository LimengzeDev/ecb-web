using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000665 RID: 1637
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeTypeReferenceExpression : CodeExpression
	{
		// Token: 0x06003B5C RID: 15196 RVA: 0x000F4E08 File Offset: 0x000F3008
		public CodeTypeReferenceExpression()
		{
		}

		// Token: 0x06003B5D RID: 15197 RVA: 0x000F4E10 File Offset: 0x000F3010
		public CodeTypeReferenceExpression(CodeTypeReference type)
		{
			this.Type = type;
		}

		// Token: 0x06003B5E RID: 15198 RVA: 0x000F4E1F File Offset: 0x000F301F
		public CodeTypeReferenceExpression(string type)
		{
			this.Type = new CodeTypeReference(type);
		}

		// Token: 0x06003B5F RID: 15199 RVA: 0x000F4E33 File Offset: 0x000F3033
		public CodeTypeReferenceExpression(Type type)
		{
			this.Type = new CodeTypeReference(type);
		}

		// Token: 0x17000E47 RID: 3655
		// (get) Token: 0x06003B60 RID: 15200 RVA: 0x000F4E47 File Offset: 0x000F3047
		// (set) Token: 0x06003B61 RID: 15201 RVA: 0x000F4E67 File Offset: 0x000F3067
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

		// Token: 0x04002C28 RID: 11304
		private CodeTypeReference type;
	}
}

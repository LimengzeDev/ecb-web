using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000657 RID: 1623
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeThrowExceptionStatement : CodeStatement
	{
		// Token: 0x06003ACE RID: 15054 RVA: 0x000F3CA0 File Offset: 0x000F1EA0
		public CodeThrowExceptionStatement()
		{
		}

		// Token: 0x06003ACF RID: 15055 RVA: 0x000F3CA8 File Offset: 0x000F1EA8
		public CodeThrowExceptionStatement(CodeExpression toThrow)
		{
			this.ToThrow = toThrow;
		}

		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x06003AD0 RID: 15056 RVA: 0x000F3CB7 File Offset: 0x000F1EB7
		// (set) Token: 0x06003AD1 RID: 15057 RVA: 0x000F3CBF File Offset: 0x000F1EBF
		public CodeExpression ToThrow
		{
			get
			{
				return this.toThrow;
			}
			set
			{
				this.toThrow = value;
			}
		}

		// Token: 0x04002C00 RID: 11264
		private CodeExpression toThrow;
	}
}

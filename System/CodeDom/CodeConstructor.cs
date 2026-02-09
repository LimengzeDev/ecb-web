using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000629 RID: 1577
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeConstructor : CodeMemberMethod
	{
		// Token: 0x06003990 RID: 14736 RVA: 0x000F23B8 File Offset: 0x000F05B8
		public CodeConstructor()
		{
			base.Name = ".ctor";
		}

		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x06003991 RID: 14737 RVA: 0x000F23E1 File Offset: 0x000F05E1
		public CodeExpressionCollection BaseConstructorArgs
		{
			get
			{
				return this.baseConstructorArgs;
			}
		}

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x06003992 RID: 14738 RVA: 0x000F23E9 File Offset: 0x000F05E9
		public CodeExpressionCollection ChainedConstructorArgs
		{
			get
			{
				return this.chainedConstructorArgs;
			}
		}

		// Token: 0x04002B9A RID: 11162
		private CodeExpressionCollection baseConstructorArgs = new CodeExpressionCollection();

		// Token: 0x04002B9B RID: 11163
		private CodeExpressionCollection chainedConstructorArgs = new CodeExpressionCollection();
	}
}

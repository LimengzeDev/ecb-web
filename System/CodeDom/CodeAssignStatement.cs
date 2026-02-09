using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000617 RID: 1559
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeAssignStatement : CodeStatement
	{
		// Token: 0x06003903 RID: 14595 RVA: 0x000F19B3 File Offset: 0x000EFBB3
		public CodeAssignStatement()
		{
		}

		// Token: 0x06003904 RID: 14596 RVA: 0x000F19BB File Offset: 0x000EFBBB
		public CodeAssignStatement(CodeExpression left, CodeExpression right)
		{
			this.Left = left;
			this.Right = right;
		}

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x06003905 RID: 14597 RVA: 0x000F19D1 File Offset: 0x000EFBD1
		// (set) Token: 0x06003906 RID: 14598 RVA: 0x000F19D9 File Offset: 0x000EFBD9
		public CodeExpression Left
		{
			get
			{
				return this.left;
			}
			set
			{
				this.left = value;
			}
		}

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x06003907 RID: 14599 RVA: 0x000F19E2 File Offset: 0x000EFBE2
		// (set) Token: 0x06003908 RID: 14600 RVA: 0x000F19EA File Offset: 0x000EFBEA
		public CodeExpression Right
		{
			get
			{
				return this.right;
			}
			set
			{
				this.right = value;
			}
		}

		// Token: 0x04002B69 RID: 11113
		private CodeExpression left;

		// Token: 0x04002B6A RID: 11114
		private CodeExpression right;
	}
}

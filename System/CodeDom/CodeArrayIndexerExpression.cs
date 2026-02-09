using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000616 RID: 1558
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeArrayIndexerExpression : CodeExpression
	{
		// Token: 0x060038FE RID: 14590 RVA: 0x000F1959 File Offset: 0x000EFB59
		public CodeArrayIndexerExpression()
		{
		}

		// Token: 0x060038FF RID: 14591 RVA: 0x000F1961 File Offset: 0x000EFB61
		public CodeArrayIndexerExpression(CodeExpression targetObject, params CodeExpression[] indices)
		{
			this.targetObject = targetObject;
			this.indices = new CodeExpressionCollection();
			this.indices.AddRange(indices);
		}

		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x06003900 RID: 14592 RVA: 0x000F1987 File Offset: 0x000EFB87
		// (set) Token: 0x06003901 RID: 14593 RVA: 0x000F198F File Offset: 0x000EFB8F
		public CodeExpression TargetObject
		{
			get
			{
				return this.targetObject;
			}
			set
			{
				this.targetObject = value;
			}
		}

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x06003902 RID: 14594 RVA: 0x000F1998 File Offset: 0x000EFB98
		public CodeExpressionCollection Indices
		{
			get
			{
				if (this.indices == null)
				{
					this.indices = new CodeExpressionCollection();
				}
				return this.indices;
			}
		}

		// Token: 0x04002B67 RID: 11111
		private CodeExpression targetObject;

		// Token: 0x04002B68 RID: 11112
		private CodeExpressionCollection indices;
	}
}

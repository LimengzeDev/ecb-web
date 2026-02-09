using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000637 RID: 1591
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeIndexerExpression : CodeExpression
	{
		// Token: 0x060039DC RID: 14812 RVA: 0x000F2891 File Offset: 0x000F0A91
		public CodeIndexerExpression()
		{
		}

		// Token: 0x060039DD RID: 14813 RVA: 0x000F2899 File Offset: 0x000F0A99
		public CodeIndexerExpression(CodeExpression targetObject, params CodeExpression[] indices)
		{
			this.targetObject = targetObject;
			this.indices = new CodeExpressionCollection();
			this.indices.AddRange(indices);
		}

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x060039DE RID: 14814 RVA: 0x000F28BF File Offset: 0x000F0ABF
		// (set) Token: 0x060039DF RID: 14815 RVA: 0x000F28C7 File Offset: 0x000F0AC7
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

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x060039E0 RID: 14816 RVA: 0x000F28D0 File Offset: 0x000F0AD0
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

		// Token: 0x04002BAA RID: 11178
		private CodeExpression targetObject;

		// Token: 0x04002BAB RID: 11179
		private CodeExpressionCollection indices;
	}
}

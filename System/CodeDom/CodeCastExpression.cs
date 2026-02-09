using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000620 RID: 1568
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeCastExpression : CodeExpression
	{
		// Token: 0x06003943 RID: 14659 RVA: 0x000F1E0C File Offset: 0x000F000C
		public CodeCastExpression()
		{
		}

		// Token: 0x06003944 RID: 14660 RVA: 0x000F1E14 File Offset: 0x000F0014
		public CodeCastExpression(CodeTypeReference targetType, CodeExpression expression)
		{
			this.TargetType = targetType;
			this.Expression = expression;
		}

		// Token: 0x06003945 RID: 14661 RVA: 0x000F1E2A File Offset: 0x000F002A
		public CodeCastExpression(string targetType, CodeExpression expression)
		{
			this.TargetType = new CodeTypeReference(targetType);
			this.Expression = expression;
		}

		// Token: 0x06003946 RID: 14662 RVA: 0x000F1E45 File Offset: 0x000F0045
		public CodeCastExpression(Type targetType, CodeExpression expression)
		{
			this.TargetType = new CodeTypeReference(targetType);
			this.Expression = expression;
		}

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x06003947 RID: 14663 RVA: 0x000F1E60 File Offset: 0x000F0060
		// (set) Token: 0x06003948 RID: 14664 RVA: 0x000F1E80 File Offset: 0x000F0080
		public CodeTypeReference TargetType
		{
			get
			{
				if (this.targetType == null)
				{
					this.targetType = new CodeTypeReference("");
				}
				return this.targetType;
			}
			set
			{
				this.targetType = value;
			}
		}

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x06003949 RID: 14665 RVA: 0x000F1E89 File Offset: 0x000F0089
		// (set) Token: 0x0600394A RID: 14666 RVA: 0x000F1E91 File Offset: 0x000F0091
		public CodeExpression Expression
		{
			get
			{
				return this.expression;
			}
			set
			{
				this.expression = value;
			}
		}

		// Token: 0x04002B87 RID: 11143
		private CodeTypeReference targetType;

		// Token: 0x04002B88 RID: 11144
		private CodeExpression expression;
	}
}

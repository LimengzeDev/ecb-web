using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x0200062B RID: 1579
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeDelegateCreateExpression : CodeExpression
	{
		// Token: 0x06003997 RID: 14743 RVA: 0x000F2431 File Offset: 0x000F0631
		public CodeDelegateCreateExpression()
		{
		}

		// Token: 0x06003998 RID: 14744 RVA: 0x000F2439 File Offset: 0x000F0639
		public CodeDelegateCreateExpression(CodeTypeReference delegateType, CodeExpression targetObject, string methodName)
		{
			this.delegateType = delegateType;
			this.targetObject = targetObject;
			this.methodName = methodName;
		}

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x06003999 RID: 14745 RVA: 0x000F2456 File Offset: 0x000F0656
		// (set) Token: 0x0600399A RID: 14746 RVA: 0x000F2476 File Offset: 0x000F0676
		public CodeTypeReference DelegateType
		{
			get
			{
				if (this.delegateType == null)
				{
					this.delegateType = new CodeTypeReference("");
				}
				return this.delegateType;
			}
			set
			{
				this.delegateType = value;
			}
		}

		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x0600399B RID: 14747 RVA: 0x000F247F File Offset: 0x000F067F
		// (set) Token: 0x0600399C RID: 14748 RVA: 0x000F2487 File Offset: 0x000F0687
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

		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x0600399D RID: 14749 RVA: 0x000F2490 File Offset: 0x000F0690
		// (set) Token: 0x0600399E RID: 14750 RVA: 0x000F24A6 File Offset: 0x000F06A6
		public string MethodName
		{
			get
			{
				if (this.methodName != null)
				{
					return this.methodName;
				}
				return string.Empty;
			}
			set
			{
				this.methodName = value;
			}
		}

		// Token: 0x04002B9D RID: 11165
		private CodeTypeReference delegateType;

		// Token: 0x04002B9E RID: 11166
		private CodeExpression targetObject;

		// Token: 0x04002B9F RID: 11167
		private string methodName;
	}
}

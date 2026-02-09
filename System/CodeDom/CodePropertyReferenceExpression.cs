using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x0200064B RID: 1611
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodePropertyReferenceExpression : CodeExpression
	{
		// Token: 0x06003A94 RID: 14996 RVA: 0x000F3918 File Offset: 0x000F1B18
		public CodePropertyReferenceExpression()
		{
		}

		// Token: 0x06003A95 RID: 14997 RVA: 0x000F392B File Offset: 0x000F1B2B
		public CodePropertyReferenceExpression(CodeExpression targetObject, string propertyName)
		{
			this.TargetObject = targetObject;
			this.PropertyName = propertyName;
		}

		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x06003A96 RID: 14998 RVA: 0x000F394C File Offset: 0x000F1B4C
		// (set) Token: 0x06003A97 RID: 14999 RVA: 0x000F3954 File Offset: 0x000F1B54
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

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x06003A98 RID: 15000 RVA: 0x000F395D File Offset: 0x000F1B5D
		// (set) Token: 0x06003A99 RID: 15001 RVA: 0x000F3973 File Offset: 0x000F1B73
		public string PropertyName
		{
			get
			{
				if (this.propertyName != null)
				{
					return this.propertyName;
				}
				return string.Empty;
			}
			set
			{
				this.propertyName = value;
			}
		}

		// Token: 0x04002BED RID: 11245
		private CodeExpression targetObject;

		// Token: 0x04002BEE RID: 11246
		private string propertyName;

		// Token: 0x04002BEF RID: 11247
		private CodeExpressionCollection parameters = new CodeExpressionCollection();
	}
}

using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x0200064A RID: 1610
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodePrimitiveExpression : CodeExpression
	{
		// Token: 0x06003A90 RID: 14992 RVA: 0x000F38F0 File Offset: 0x000F1AF0
		public CodePrimitiveExpression()
		{
		}

		// Token: 0x06003A91 RID: 14993 RVA: 0x000F38F8 File Offset: 0x000F1AF8
		public CodePrimitiveExpression(object value)
		{
			this.Value = value;
		}

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x06003A92 RID: 14994 RVA: 0x000F3907 File Offset: 0x000F1B07
		// (set) Token: 0x06003A93 RID: 14995 RVA: 0x000F390F File Offset: 0x000F1B0F
		public object Value
		{
			get
			{
				return this.value;
			}
			set
			{
				this.value = value;
			}
		}

		// Token: 0x04002BEC RID: 11244
		private object value;
	}
}

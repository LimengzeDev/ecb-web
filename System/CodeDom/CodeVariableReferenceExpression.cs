using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000667 RID: 1639
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeVariableReferenceExpression : CodeExpression
	{
		// Token: 0x06003B6F RID: 15215 RVA: 0x000F4F7E File Offset: 0x000F317E
		public CodeVariableReferenceExpression()
		{
		}

		// Token: 0x06003B70 RID: 15216 RVA: 0x000F4F86 File Offset: 0x000F3186
		public CodeVariableReferenceExpression(string variableName)
		{
			this.variableName = variableName;
		}

		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x06003B71 RID: 15217 RVA: 0x000F4F95 File Offset: 0x000F3195
		// (set) Token: 0x06003B72 RID: 15218 RVA: 0x000F4FAB File Offset: 0x000F31AB
		public string VariableName
		{
			get
			{
				if (this.variableName != null)
				{
					return this.variableName;
				}
				return string.Empty;
			}
			set
			{
				this.variableName = value;
			}
		}

		// Token: 0x04002C2C RID: 11308
		private string variableName;
	}
}

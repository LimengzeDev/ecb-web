using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x0200063F RID: 1599
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeMethodInvokeExpression : CodeExpression
	{
		// Token: 0x06003A22 RID: 14882 RVA: 0x000F2EAB File Offset: 0x000F10AB
		public CodeMethodInvokeExpression()
		{
		}

		// Token: 0x06003A23 RID: 14883 RVA: 0x000F2EBE File Offset: 0x000F10BE
		public CodeMethodInvokeExpression(CodeMethodReferenceExpression method, params CodeExpression[] parameters)
		{
			this.method = method;
			this.Parameters.AddRange(parameters);
		}

		// Token: 0x06003A24 RID: 14884 RVA: 0x000F2EE4 File Offset: 0x000F10E4
		public CodeMethodInvokeExpression(CodeExpression targetObject, string methodName, params CodeExpression[] parameters)
		{
			this.method = new CodeMethodReferenceExpression(targetObject, methodName);
			this.Parameters.AddRange(parameters);
		}

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x06003A25 RID: 14885 RVA: 0x000F2F10 File Offset: 0x000F1110
		// (set) Token: 0x06003A26 RID: 14886 RVA: 0x000F2F2B File Offset: 0x000F112B
		public CodeMethodReferenceExpression Method
		{
			get
			{
				if (this.method == null)
				{
					this.method = new CodeMethodReferenceExpression();
				}
				return this.method;
			}
			set
			{
				this.method = value;
			}
		}

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x06003A27 RID: 14887 RVA: 0x000F2F34 File Offset: 0x000F1134
		public CodeExpressionCollection Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x04002BCF RID: 11215
		private CodeMethodReferenceExpression method;

		// Token: 0x04002BD0 RID: 11216
		private CodeExpressionCollection parameters = new CodeExpressionCollection();
	}
}

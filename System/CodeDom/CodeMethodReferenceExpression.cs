using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.CodeDom
{
	// Token: 0x02000640 RID: 1600
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeMethodReferenceExpression : CodeExpression
	{
		// Token: 0x06003A28 RID: 14888 RVA: 0x000F2F3C File Offset: 0x000F113C
		public CodeMethodReferenceExpression()
		{
		}

		// Token: 0x06003A29 RID: 14889 RVA: 0x000F2F44 File Offset: 0x000F1144
		public CodeMethodReferenceExpression(CodeExpression targetObject, string methodName)
		{
			this.TargetObject = targetObject;
			this.MethodName = methodName;
		}

		// Token: 0x06003A2A RID: 14890 RVA: 0x000F2F5A File Offset: 0x000F115A
		public CodeMethodReferenceExpression(CodeExpression targetObject, string methodName, params CodeTypeReference[] typeParameters)
		{
			this.TargetObject = targetObject;
			this.MethodName = methodName;
			if (typeParameters != null && typeParameters.Length != 0)
			{
				this.TypeArguments.AddRange(typeParameters);
			}
		}

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x06003A2B RID: 14891 RVA: 0x000F2F83 File Offset: 0x000F1183
		// (set) Token: 0x06003A2C RID: 14892 RVA: 0x000F2F8B File Offset: 0x000F118B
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

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x06003A2D RID: 14893 RVA: 0x000F2F94 File Offset: 0x000F1194
		// (set) Token: 0x06003A2E RID: 14894 RVA: 0x000F2FAA File Offset: 0x000F11AA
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

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x06003A2F RID: 14895 RVA: 0x000F2FB3 File Offset: 0x000F11B3
		[ComVisible(false)]
		public CodeTypeReferenceCollection TypeArguments
		{
			get
			{
				if (this.typeArguments == null)
				{
					this.typeArguments = new CodeTypeReferenceCollection();
				}
				return this.typeArguments;
			}
		}

		// Token: 0x04002BD1 RID: 11217
		private CodeExpression targetObject;

		// Token: 0x04002BD2 RID: 11218
		private string methodName;

		// Token: 0x04002BD3 RID: 11219
		[OptionalField]
		private CodeTypeReferenceCollection typeArguments;
	}
}

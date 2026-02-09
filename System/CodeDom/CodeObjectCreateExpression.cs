using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000647 RID: 1607
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeObjectCreateExpression : CodeExpression
	{
		// Token: 0x06003A70 RID: 14960 RVA: 0x000F3651 File Offset: 0x000F1851
		public CodeObjectCreateExpression()
		{
		}

		// Token: 0x06003A71 RID: 14961 RVA: 0x000F3664 File Offset: 0x000F1864
		public CodeObjectCreateExpression(CodeTypeReference createType, params CodeExpression[] parameters)
		{
			this.CreateType = createType;
			this.Parameters.AddRange(parameters);
		}

		// Token: 0x06003A72 RID: 14962 RVA: 0x000F368A File Offset: 0x000F188A
		public CodeObjectCreateExpression(string createType, params CodeExpression[] parameters)
		{
			this.CreateType = new CodeTypeReference(createType);
			this.Parameters.AddRange(parameters);
		}

		// Token: 0x06003A73 RID: 14963 RVA: 0x000F36B5 File Offset: 0x000F18B5
		public CodeObjectCreateExpression(Type createType, params CodeExpression[] parameters)
		{
			this.CreateType = new CodeTypeReference(createType);
			this.Parameters.AddRange(parameters);
		}

		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x06003A74 RID: 14964 RVA: 0x000F36E0 File Offset: 0x000F18E0
		// (set) Token: 0x06003A75 RID: 14965 RVA: 0x000F3700 File Offset: 0x000F1900
		public CodeTypeReference CreateType
		{
			get
			{
				if (this.createType == null)
				{
					this.createType = new CodeTypeReference("");
				}
				return this.createType;
			}
			set
			{
				this.createType = value;
			}
		}

		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x06003A76 RID: 14966 RVA: 0x000F3709 File Offset: 0x000F1909
		public CodeExpressionCollection Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x04002BE6 RID: 11238
		private CodeTypeReference createType;

		// Token: 0x04002BE7 RID: 11239
		private CodeExpressionCollection parameters = new CodeExpressionCollection();
	}
}

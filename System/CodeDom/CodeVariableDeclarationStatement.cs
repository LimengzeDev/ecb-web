using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000666 RID: 1638
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeVariableDeclarationStatement : CodeStatement
	{
		// Token: 0x06003B62 RID: 15202 RVA: 0x000F4E70 File Offset: 0x000F3070
		public CodeVariableDeclarationStatement()
		{
		}

		// Token: 0x06003B63 RID: 15203 RVA: 0x000F4E78 File Offset: 0x000F3078
		public CodeVariableDeclarationStatement(CodeTypeReference type, string name)
		{
			this.Type = type;
			this.Name = name;
		}

		// Token: 0x06003B64 RID: 15204 RVA: 0x000F4E8E File Offset: 0x000F308E
		public CodeVariableDeclarationStatement(string type, string name)
		{
			this.Type = new CodeTypeReference(type);
			this.Name = name;
		}

		// Token: 0x06003B65 RID: 15205 RVA: 0x000F4EA9 File Offset: 0x000F30A9
		public CodeVariableDeclarationStatement(Type type, string name)
		{
			this.Type = new CodeTypeReference(type);
			this.Name = name;
		}

		// Token: 0x06003B66 RID: 15206 RVA: 0x000F4EC4 File Offset: 0x000F30C4
		public CodeVariableDeclarationStatement(CodeTypeReference type, string name, CodeExpression initExpression)
		{
			this.Type = type;
			this.Name = name;
			this.InitExpression = initExpression;
		}

		// Token: 0x06003B67 RID: 15207 RVA: 0x000F4EE1 File Offset: 0x000F30E1
		public CodeVariableDeclarationStatement(string type, string name, CodeExpression initExpression)
		{
			this.Type = new CodeTypeReference(type);
			this.Name = name;
			this.InitExpression = initExpression;
		}

		// Token: 0x06003B68 RID: 15208 RVA: 0x000F4F03 File Offset: 0x000F3103
		public CodeVariableDeclarationStatement(Type type, string name, CodeExpression initExpression)
		{
			this.Type = new CodeTypeReference(type);
			this.Name = name;
			this.InitExpression = initExpression;
		}

		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x06003B69 RID: 15209 RVA: 0x000F4F25 File Offset: 0x000F3125
		// (set) Token: 0x06003B6A RID: 15210 RVA: 0x000F4F2D File Offset: 0x000F312D
		public CodeExpression InitExpression
		{
			get
			{
				return this.initExpression;
			}
			set
			{
				this.initExpression = value;
			}
		}

		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x06003B6B RID: 15211 RVA: 0x000F4F36 File Offset: 0x000F3136
		// (set) Token: 0x06003B6C RID: 15212 RVA: 0x000F4F4C File Offset: 0x000F314C
		public string Name
		{
			get
			{
				if (this.name != null)
				{
					return this.name;
				}
				return string.Empty;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x06003B6D RID: 15213 RVA: 0x000F4F55 File Offset: 0x000F3155
		// (set) Token: 0x06003B6E RID: 15214 RVA: 0x000F4F75 File Offset: 0x000F3175
		public CodeTypeReference Type
		{
			get
			{
				if (this.type == null)
				{
					this.type = new CodeTypeReference("");
				}
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x04002C29 RID: 11305
		private CodeTypeReference type;

		// Token: 0x04002C2A RID: 11306
		private string name;

		// Token: 0x04002C2B RID: 11307
		private CodeExpression initExpression;
	}
}

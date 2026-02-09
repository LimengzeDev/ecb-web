using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x0200065C RID: 1628
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeTypeDelegate : CodeTypeDeclaration
	{
		// Token: 0x06003AFB RID: 15099 RVA: 0x000F41C0 File Offset: 0x000F23C0
		public CodeTypeDelegate()
		{
			base.TypeAttributes &= ~TypeAttributes.ClassSemanticsMask;
			base.TypeAttributes |= TypeAttributes.NotPublic;
			base.BaseTypes.Clear();
			base.BaseTypes.Add(new CodeTypeReference("System.Delegate"));
		}

		// Token: 0x06003AFC RID: 15100 RVA: 0x000F421C File Offset: 0x000F241C
		public CodeTypeDelegate(string name) : this()
		{
			base.Name = name;
		}

		// Token: 0x17000E2F RID: 3631
		// (get) Token: 0x06003AFD RID: 15101 RVA: 0x000F422B File Offset: 0x000F242B
		// (set) Token: 0x06003AFE RID: 15102 RVA: 0x000F424B File Offset: 0x000F244B
		public CodeTypeReference ReturnType
		{
			get
			{
				if (this.returnType == null)
				{
					this.returnType = new CodeTypeReference("");
				}
				return this.returnType;
			}
			set
			{
				this.returnType = value;
			}
		}

		// Token: 0x17000E30 RID: 3632
		// (get) Token: 0x06003AFF RID: 15103 RVA: 0x000F4254 File Offset: 0x000F2454
		public CodeParameterDeclarationExpressionCollection Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x04002C10 RID: 11280
		private CodeParameterDeclarationExpressionCollection parameters = new CodeParameterDeclarationExpressionCollection();

		// Token: 0x04002C11 RID: 11281
		private CodeTypeReference returnType;
	}
}

using System;
using System.Collections.Specialized;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.CodeDom
{
	// Token: 0x02000627 RID: 1575
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeCompileUnit : CodeObject
	{
		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x06003984 RID: 14724 RVA: 0x000F2297 File Offset: 0x000F0497
		public CodeNamespaceCollection Namespaces
		{
			get
			{
				return this.namespaces;
			}
		}

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x06003985 RID: 14725 RVA: 0x000F229F File Offset: 0x000F049F
		public StringCollection ReferencedAssemblies
		{
			get
			{
				if (this.assemblies == null)
				{
					this.assemblies = new StringCollection();
				}
				return this.assemblies;
			}
		}

		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x06003986 RID: 14726 RVA: 0x000F22BA File Offset: 0x000F04BA
		public CodeAttributeDeclarationCollection AssemblyCustomAttributes
		{
			get
			{
				if (this.attributes == null)
				{
					this.attributes = new CodeAttributeDeclarationCollection();
				}
				return this.attributes;
			}
		}

		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x06003987 RID: 14727 RVA: 0x000F22D5 File Offset: 0x000F04D5
		public CodeDirectiveCollection StartDirectives
		{
			get
			{
				if (this.startDirectives == null)
				{
					this.startDirectives = new CodeDirectiveCollection();
				}
				return this.startDirectives;
			}
		}

		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x06003988 RID: 14728 RVA: 0x000F22F0 File Offset: 0x000F04F0
		public CodeDirectiveCollection EndDirectives
		{
			get
			{
				if (this.endDirectives == null)
				{
					this.endDirectives = new CodeDirectiveCollection();
				}
				return this.endDirectives;
			}
		}

		// Token: 0x04002B92 RID: 11154
		private CodeNamespaceCollection namespaces = new CodeNamespaceCollection();

		// Token: 0x04002B93 RID: 11155
		private StringCollection assemblies;

		// Token: 0x04002B94 RID: 11156
		private CodeAttributeDeclarationCollection attributes;

		// Token: 0x04002B95 RID: 11157
		[OptionalField]
		private CodeDirectiveCollection startDirectives;

		// Token: 0x04002B96 RID: 11158
		[OptionalField]
		private CodeDirectiveCollection endDirectives;
	}
}

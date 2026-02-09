using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.CodeDom
{
	// Token: 0x0200061B RID: 1563
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeAttributeDeclaration
	{
		// Token: 0x06003924 RID: 14628 RVA: 0x000F1BC8 File Offset: 0x000EFDC8
		public CodeAttributeDeclaration()
		{
		}

		// Token: 0x06003925 RID: 14629 RVA: 0x000F1BDB File Offset: 0x000EFDDB
		public CodeAttributeDeclaration(string name)
		{
			this.Name = name;
		}

		// Token: 0x06003926 RID: 14630 RVA: 0x000F1BF5 File Offset: 0x000EFDF5
		public CodeAttributeDeclaration(string name, params CodeAttributeArgument[] arguments)
		{
			this.Name = name;
			this.Arguments.AddRange(arguments);
		}

		// Token: 0x06003927 RID: 14631 RVA: 0x000F1C1B File Offset: 0x000EFE1B
		public CodeAttributeDeclaration(CodeTypeReference attributeType) : this(attributeType, null)
		{
		}

		// Token: 0x06003928 RID: 14632 RVA: 0x000F1C25 File Offset: 0x000EFE25
		public CodeAttributeDeclaration(CodeTypeReference attributeType, params CodeAttributeArgument[] arguments)
		{
			this.attributeType = attributeType;
			if (attributeType != null)
			{
				this.name = attributeType.BaseType;
			}
			if (arguments != null)
			{
				this.Arguments.AddRange(arguments);
			}
		}

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x06003929 RID: 14633 RVA: 0x000F1C5D File Offset: 0x000EFE5D
		// (set) Token: 0x0600392A RID: 14634 RVA: 0x000F1C73 File Offset: 0x000EFE73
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
				this.attributeType = new CodeTypeReference(this.name);
			}
		}

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x0600392B RID: 14635 RVA: 0x000F1C8D File Offset: 0x000EFE8D
		public CodeAttributeArgumentCollection Arguments
		{
			get
			{
				return this.arguments;
			}
		}

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x0600392C RID: 14636 RVA: 0x000F1C95 File Offset: 0x000EFE95
		public CodeTypeReference AttributeType
		{
			get
			{
				return this.attributeType;
			}
		}

		// Token: 0x04002B6F RID: 11119
		private string name;

		// Token: 0x04002B70 RID: 11120
		private CodeAttributeArgumentCollection arguments = new CodeAttributeArgumentCollection();

		// Token: 0x04002B71 RID: 11121
		[OptionalField]
		private CodeTypeReference attributeType;
	}
}

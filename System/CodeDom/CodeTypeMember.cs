using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.CodeDom
{
	// Token: 0x0200065D RID: 1629
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeTypeMember : CodeObject
	{
		// Token: 0x17000E31 RID: 3633
		// (get) Token: 0x06003B00 RID: 15104 RVA: 0x000F425C File Offset: 0x000F245C
		// (set) Token: 0x06003B01 RID: 15105 RVA: 0x000F4272 File Offset: 0x000F2472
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

		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x06003B02 RID: 15106 RVA: 0x000F427B File Offset: 0x000F247B
		// (set) Token: 0x06003B03 RID: 15107 RVA: 0x000F4283 File Offset: 0x000F2483
		public MemberAttributes Attributes
		{
			get
			{
				return this.attributes;
			}
			set
			{
				this.attributes = value;
			}
		}

		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x06003B04 RID: 15108 RVA: 0x000F428C File Offset: 0x000F248C
		// (set) Token: 0x06003B05 RID: 15109 RVA: 0x000F42A7 File Offset: 0x000F24A7
		public CodeAttributeDeclarationCollection CustomAttributes
		{
			get
			{
				if (this.customAttributes == null)
				{
					this.customAttributes = new CodeAttributeDeclarationCollection();
				}
				return this.customAttributes;
			}
			set
			{
				this.customAttributes = value;
			}
		}

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x06003B06 RID: 15110 RVA: 0x000F42B0 File Offset: 0x000F24B0
		// (set) Token: 0x06003B07 RID: 15111 RVA: 0x000F42B8 File Offset: 0x000F24B8
		public CodeLinePragma LinePragma
		{
			get
			{
				return this.linePragma;
			}
			set
			{
				this.linePragma = value;
			}
		}

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x06003B08 RID: 15112 RVA: 0x000F42C1 File Offset: 0x000F24C1
		public CodeCommentStatementCollection Comments
		{
			get
			{
				return this.comments;
			}
		}

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x06003B09 RID: 15113 RVA: 0x000F42C9 File Offset: 0x000F24C9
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

		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x06003B0A RID: 15114 RVA: 0x000F42E4 File Offset: 0x000F24E4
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

		// Token: 0x04002C12 RID: 11282
		private MemberAttributes attributes = (MemberAttributes)20482;

		// Token: 0x04002C13 RID: 11283
		private string name;

		// Token: 0x04002C14 RID: 11284
		private CodeCommentStatementCollection comments = new CodeCommentStatementCollection();

		// Token: 0x04002C15 RID: 11285
		private CodeAttributeDeclarationCollection customAttributes;

		// Token: 0x04002C16 RID: 11286
		private CodeLinePragma linePragma;

		// Token: 0x04002C17 RID: 11287
		[OptionalField]
		private CodeDirectiveCollection startDirectives;

		// Token: 0x04002C18 RID: 11288
		[OptionalField]
		private CodeDirectiveCollection endDirectives;
	}
}

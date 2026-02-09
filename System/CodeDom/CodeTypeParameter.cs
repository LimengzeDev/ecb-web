using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000660 RID: 1632
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeTypeParameter : CodeObject
	{
		// Token: 0x06003B1F RID: 15135 RVA: 0x000F4494 File Offset: 0x000F2694
		public CodeTypeParameter()
		{
		}

		// Token: 0x06003B20 RID: 15136 RVA: 0x000F449C File Offset: 0x000F269C
		public CodeTypeParameter(string name)
		{
			this.name = name;
		}

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x06003B21 RID: 15137 RVA: 0x000F44AB File Offset: 0x000F26AB
		// (set) Token: 0x06003B22 RID: 15138 RVA: 0x000F44C1 File Offset: 0x000F26C1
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

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x06003B23 RID: 15139 RVA: 0x000F44CA File Offset: 0x000F26CA
		public CodeTypeReferenceCollection Constraints
		{
			get
			{
				if (this.constraints == null)
				{
					this.constraints = new CodeTypeReferenceCollection();
				}
				return this.constraints;
			}
		}

		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x06003B24 RID: 15140 RVA: 0x000F44E5 File Offset: 0x000F26E5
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
		}

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x06003B25 RID: 15141 RVA: 0x000F4500 File Offset: 0x000F2700
		// (set) Token: 0x06003B26 RID: 15142 RVA: 0x000F4508 File Offset: 0x000F2708
		public bool HasConstructorConstraint
		{
			get
			{
				return this.hasConstructorConstraint;
			}
			set
			{
				this.hasConstructorConstraint = value;
			}
		}

		// Token: 0x04002C1A RID: 11290
		private string name;

		// Token: 0x04002C1B RID: 11291
		private CodeAttributeDeclarationCollection customAttributes;

		// Token: 0x04002C1C RID: 11292
		private CodeTypeReferenceCollection constraints;

		// Token: 0x04002C1D RID: 11293
		private bool hasConstructorConstraint;
	}
}

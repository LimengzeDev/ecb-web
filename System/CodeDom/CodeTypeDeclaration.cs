using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.CodeDom
{
	// Token: 0x0200065A RID: 1626
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeTypeDeclaration : CodeTypeMember
	{
		// Token: 0x14000070 RID: 112
		// (add) Token: 0x06003AD9 RID: 15065 RVA: 0x000F3DC4 File Offset: 0x000F1FC4
		// (remove) Token: 0x06003ADA RID: 15066 RVA: 0x000F3DFC File Offset: 0x000F1FFC
		public event EventHandler PopulateBaseTypes;

		// Token: 0x14000071 RID: 113
		// (add) Token: 0x06003ADB RID: 15067 RVA: 0x000F3E34 File Offset: 0x000F2034
		// (remove) Token: 0x06003ADC RID: 15068 RVA: 0x000F3E6C File Offset: 0x000F206C
		public event EventHandler PopulateMembers;

		// Token: 0x06003ADD RID: 15069 RVA: 0x000F3EA1 File Offset: 0x000F20A1
		public CodeTypeDeclaration()
		{
		}

		// Token: 0x06003ADE RID: 15070 RVA: 0x000F3EC6 File Offset: 0x000F20C6
		public CodeTypeDeclaration(string name)
		{
			base.Name = name;
		}

		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x06003ADF RID: 15071 RVA: 0x000F3EF2 File Offset: 0x000F20F2
		// (set) Token: 0x06003AE0 RID: 15072 RVA: 0x000F3EFA File Offset: 0x000F20FA
		public TypeAttributes TypeAttributes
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

		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x06003AE1 RID: 15073 RVA: 0x000F3F03 File Offset: 0x000F2103
		public CodeTypeReferenceCollection BaseTypes
		{
			get
			{
				if ((this.populated & 1) == 0)
				{
					this.populated |= 1;
					if (this.PopulateBaseTypes != null)
					{
						this.PopulateBaseTypes(this, EventArgs.Empty);
					}
				}
				return this.baseTypes;
			}
		}

		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x06003AE2 RID: 15074 RVA: 0x000F3F3C File Offset: 0x000F213C
		// (set) Token: 0x06003AE3 RID: 15075 RVA: 0x000F3F5C File Offset: 0x000F215C
		public bool IsClass
		{
			get
			{
				return (this.attributes & TypeAttributes.ClassSemanticsMask) == TypeAttributes.NotPublic && !this.isEnum && !this.isStruct;
			}
			set
			{
				if (value)
				{
					this.attributes &= ~TypeAttributes.ClassSemanticsMask;
					this.attributes |= TypeAttributes.NotPublic;
					this.isStruct = false;
					this.isEnum = false;
				}
			}
		}

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x06003AE4 RID: 15076 RVA: 0x000F3F8C File Offset: 0x000F218C
		// (set) Token: 0x06003AE5 RID: 15077 RVA: 0x000F3F94 File Offset: 0x000F2194
		public bool IsStruct
		{
			get
			{
				return this.isStruct;
			}
			set
			{
				if (value)
				{
					this.attributes &= ~TypeAttributes.ClassSemanticsMask;
					this.isStruct = true;
					this.isEnum = false;
					return;
				}
				this.isStruct = false;
			}
		}

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x06003AE6 RID: 15078 RVA: 0x000F3FBE File Offset: 0x000F21BE
		// (set) Token: 0x06003AE7 RID: 15079 RVA: 0x000F3FC6 File Offset: 0x000F21C6
		public bool IsEnum
		{
			get
			{
				return this.isEnum;
			}
			set
			{
				if (value)
				{
					this.attributes &= ~TypeAttributes.ClassSemanticsMask;
					this.isStruct = false;
					this.isEnum = true;
					return;
				}
				this.isEnum = false;
			}
		}

		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x06003AE8 RID: 15080 RVA: 0x000F3FF0 File Offset: 0x000F21F0
		// (set) Token: 0x06003AE9 RID: 15081 RVA: 0x000F4000 File Offset: 0x000F2200
		public bool IsInterface
		{
			get
			{
				return (this.attributes & TypeAttributes.ClassSemanticsMask) == TypeAttributes.ClassSemanticsMask;
			}
			set
			{
				if (value)
				{
					this.attributes &= ~TypeAttributes.ClassSemanticsMask;
					this.attributes |= TypeAttributes.ClassSemanticsMask;
					this.isStruct = false;
					this.isEnum = false;
					return;
				}
				this.attributes &= ~TypeAttributes.ClassSemanticsMask;
			}
		}

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x06003AEA RID: 15082 RVA: 0x000F404C File Offset: 0x000F224C
		// (set) Token: 0x06003AEB RID: 15083 RVA: 0x000F4054 File Offset: 0x000F2254
		public bool IsPartial
		{
			get
			{
				return this.isPartial;
			}
			set
			{
				this.isPartial = value;
			}
		}

		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x06003AEC RID: 15084 RVA: 0x000F405D File Offset: 0x000F225D
		public CodeTypeMemberCollection Members
		{
			get
			{
				if ((this.populated & 2) == 0)
				{
					this.populated |= 2;
					if (this.PopulateMembers != null)
					{
						this.PopulateMembers(this, EventArgs.Empty);
					}
				}
				return this.members;
			}
		}

		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x06003AED RID: 15085 RVA: 0x000F4096 File Offset: 0x000F2296
		[ComVisible(false)]
		public CodeTypeParameterCollection TypeParameters
		{
			get
			{
				if (this.typeParameters == null)
				{
					this.typeParameters = new CodeTypeParameterCollection();
				}
				return this.typeParameters;
			}
		}

		// Token: 0x04002C04 RID: 11268
		private TypeAttributes attributes = TypeAttributes.Public;

		// Token: 0x04002C05 RID: 11269
		private CodeTypeReferenceCollection baseTypes = new CodeTypeReferenceCollection();

		// Token: 0x04002C06 RID: 11270
		private CodeTypeMemberCollection members = new CodeTypeMemberCollection();

		// Token: 0x04002C07 RID: 11271
		private bool isEnum;

		// Token: 0x04002C08 RID: 11272
		private bool isStruct;

		// Token: 0x04002C09 RID: 11273
		private int populated;

		// Token: 0x04002C0A RID: 11274
		private const int BaseTypesCollection = 1;

		// Token: 0x04002C0B RID: 11275
		private const int MembersCollection = 2;

		// Token: 0x04002C0C RID: 11276
		[OptionalField]
		private CodeTypeParameterCollection typeParameters;

		// Token: 0x04002C0D RID: 11277
		[OptionalField]
		private bool isPartial;
	}
}

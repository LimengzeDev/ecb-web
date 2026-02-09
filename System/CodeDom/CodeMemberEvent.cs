using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x0200063B RID: 1595
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeMemberEvent : CodeTypeMember
	{
		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x060039F8 RID: 14840 RVA: 0x000F2A21 File Offset: 0x000F0C21
		// (set) Token: 0x060039F9 RID: 14841 RVA: 0x000F2A41 File Offset: 0x000F0C41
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

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x060039FA RID: 14842 RVA: 0x000F2A4A File Offset: 0x000F0C4A
		// (set) Token: 0x060039FB RID: 14843 RVA: 0x000F2A52 File Offset: 0x000F0C52
		public CodeTypeReference PrivateImplementationType
		{
			get
			{
				return this.privateImplements;
			}
			set
			{
				this.privateImplements = value;
			}
		}

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x060039FC RID: 14844 RVA: 0x000F2A5B File Offset: 0x000F0C5B
		public CodeTypeReferenceCollection ImplementationTypes
		{
			get
			{
				if (this.implementationTypes == null)
				{
					this.implementationTypes = new CodeTypeReferenceCollection();
				}
				return this.implementationTypes;
			}
		}

		// Token: 0x04002BB4 RID: 11188
		private CodeTypeReference type;

		// Token: 0x04002BB5 RID: 11189
		private CodeTypeReference privateImplements;

		// Token: 0x04002BB6 RID: 11190
		private CodeTypeReferenceCollection implementationTypes;
	}
}

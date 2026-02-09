using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000619 RID: 1561
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeAttributeArgument
	{
		// Token: 0x06003910 RID: 14608 RVA: 0x000F1A5D File Offset: 0x000EFC5D
		public CodeAttributeArgument()
		{
		}

		// Token: 0x06003911 RID: 14609 RVA: 0x000F1A65 File Offset: 0x000EFC65
		public CodeAttributeArgument(CodeExpression value)
		{
			this.Value = value;
		}

		// Token: 0x06003912 RID: 14610 RVA: 0x000F1A74 File Offset: 0x000EFC74
		public CodeAttributeArgument(string name, CodeExpression value)
		{
			this.Name = name;
			this.Value = value;
		}

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06003913 RID: 14611 RVA: 0x000F1A8A File Offset: 0x000EFC8A
		// (set) Token: 0x06003914 RID: 14612 RVA: 0x000F1AA0 File Offset: 0x000EFCA0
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

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x06003915 RID: 14613 RVA: 0x000F1AA9 File Offset: 0x000EFCA9
		// (set) Token: 0x06003916 RID: 14614 RVA: 0x000F1AB1 File Offset: 0x000EFCB1
		public CodeExpression Value
		{
			get
			{
				return this.value;
			}
			set
			{
				this.value = value;
			}
		}

		// Token: 0x04002B6D RID: 11117
		private string name;

		// Token: 0x04002B6E RID: 11118
		private CodeExpression value;
	}
}

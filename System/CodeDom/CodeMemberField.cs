using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x0200063C RID: 1596
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeMemberField : CodeTypeMember
	{
		// Token: 0x060039FD RID: 14845 RVA: 0x000F2A76 File Offset: 0x000F0C76
		public CodeMemberField()
		{
		}

		// Token: 0x060039FE RID: 14846 RVA: 0x000F2A7E File Offset: 0x000F0C7E
		public CodeMemberField(CodeTypeReference type, string name)
		{
			this.Type = type;
			base.Name = name;
		}

		// Token: 0x060039FF RID: 14847 RVA: 0x000F2A94 File Offset: 0x000F0C94
		public CodeMemberField(string type, string name)
		{
			this.Type = new CodeTypeReference(type);
			base.Name = name;
		}

		// Token: 0x06003A00 RID: 14848 RVA: 0x000F2AAF File Offset: 0x000F0CAF
		public CodeMemberField(Type type, string name)
		{
			this.Type = new CodeTypeReference(type);
			base.Name = name;
		}

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x06003A01 RID: 14849 RVA: 0x000F2ACA File Offset: 0x000F0CCA
		// (set) Token: 0x06003A02 RID: 14850 RVA: 0x000F2AEA File Offset: 0x000F0CEA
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

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x06003A03 RID: 14851 RVA: 0x000F2AF3 File Offset: 0x000F0CF3
		// (set) Token: 0x06003A04 RID: 14852 RVA: 0x000F2AFB File Offset: 0x000F0CFB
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

		// Token: 0x04002BB7 RID: 11191
		private CodeTypeReference type;

		// Token: 0x04002BB8 RID: 11192
		private CodeExpression initExpression;
	}
}

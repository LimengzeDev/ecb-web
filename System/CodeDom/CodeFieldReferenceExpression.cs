using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000635 RID: 1589
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeFieldReferenceExpression : CodeExpression
	{
		// Token: 0x060039D2 RID: 14802 RVA: 0x000F2808 File Offset: 0x000F0A08
		public CodeFieldReferenceExpression()
		{
		}

		// Token: 0x060039D3 RID: 14803 RVA: 0x000F2810 File Offset: 0x000F0A10
		public CodeFieldReferenceExpression(CodeExpression targetObject, string fieldName)
		{
			this.TargetObject = targetObject;
			this.FieldName = fieldName;
		}

		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x060039D4 RID: 14804 RVA: 0x000F2826 File Offset: 0x000F0A26
		// (set) Token: 0x060039D5 RID: 14805 RVA: 0x000F282E File Offset: 0x000F0A2E
		public CodeExpression TargetObject
		{
			get
			{
				return this.targetObject;
			}
			set
			{
				this.targetObject = value;
			}
		}

		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x060039D6 RID: 14806 RVA: 0x000F2837 File Offset: 0x000F0A37
		// (set) Token: 0x060039D7 RID: 14807 RVA: 0x000F284D File Offset: 0x000F0A4D
		public string FieldName
		{
			get
			{
				if (this.fieldName != null)
				{
					return this.fieldName;
				}
				return string.Empty;
			}
			set
			{
				this.fieldName = value;
			}
		}

		// Token: 0x04002BA7 RID: 11175
		private CodeExpression targetObject;

		// Token: 0x04002BA8 RID: 11176
		private string fieldName;
	}
}

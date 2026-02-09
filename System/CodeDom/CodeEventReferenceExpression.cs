using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000631 RID: 1585
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeEventReferenceExpression : CodeExpression
	{
		// Token: 0x060039BA RID: 14778 RVA: 0x000F267C File Offset: 0x000F087C
		public CodeEventReferenceExpression()
		{
		}

		// Token: 0x060039BB RID: 14779 RVA: 0x000F2684 File Offset: 0x000F0884
		public CodeEventReferenceExpression(CodeExpression targetObject, string eventName)
		{
			this.targetObject = targetObject;
			this.eventName = eventName;
		}

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x060039BC RID: 14780 RVA: 0x000F269A File Offset: 0x000F089A
		// (set) Token: 0x060039BD RID: 14781 RVA: 0x000F26A2 File Offset: 0x000F08A2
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

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x060039BE RID: 14782 RVA: 0x000F26AB File Offset: 0x000F08AB
		// (set) Token: 0x060039BF RID: 14783 RVA: 0x000F26C1 File Offset: 0x000F08C1
		public string EventName
		{
			get
			{
				if (this.eventName != null)
				{
					return this.eventName;
				}
				return string.Empty;
			}
			set
			{
				this.eventName = value;
			}
		}

		// Token: 0x04002BA4 RID: 11172
		private CodeExpression targetObject;

		// Token: 0x04002BA5 RID: 11173
		private string eventName;
	}
}

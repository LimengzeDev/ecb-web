using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000618 RID: 1560
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeAttachEventStatement : CodeStatement
	{
		// Token: 0x06003909 RID: 14601 RVA: 0x000F19F3 File Offset: 0x000EFBF3
		public CodeAttachEventStatement()
		{
		}

		// Token: 0x0600390A RID: 14602 RVA: 0x000F19FB File Offset: 0x000EFBFB
		public CodeAttachEventStatement(CodeEventReferenceExpression eventRef, CodeExpression listener)
		{
			this.eventRef = eventRef;
			this.listener = listener;
		}

		// Token: 0x0600390B RID: 14603 RVA: 0x000F1A11 File Offset: 0x000EFC11
		public CodeAttachEventStatement(CodeExpression targetObject, string eventName, CodeExpression listener)
		{
			this.eventRef = new CodeEventReferenceExpression(targetObject, eventName);
			this.listener = listener;
		}

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x0600390C RID: 14604 RVA: 0x000F1A2D File Offset: 0x000EFC2D
		// (set) Token: 0x0600390D RID: 14605 RVA: 0x000F1A43 File Offset: 0x000EFC43
		public CodeEventReferenceExpression Event
		{
			get
			{
				if (this.eventRef == null)
				{
					return new CodeEventReferenceExpression();
				}
				return this.eventRef;
			}
			set
			{
				this.eventRef = value;
			}
		}

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x0600390E RID: 14606 RVA: 0x000F1A4C File Offset: 0x000EFC4C
		// (set) Token: 0x0600390F RID: 14607 RVA: 0x000F1A54 File Offset: 0x000EFC54
		public CodeExpression Listener
		{
			get
			{
				return this.listener;
			}
			set
			{
				this.listener = value;
			}
		}

		// Token: 0x04002B6B RID: 11115
		private CodeEventReferenceExpression eventRef;

		// Token: 0x04002B6C RID: 11116
		private CodeExpression listener;
	}
}

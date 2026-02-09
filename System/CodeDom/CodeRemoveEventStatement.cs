using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x0200064F RID: 1615
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeRemoveEventStatement : CodeStatement
	{
		// Token: 0x06003AA1 RID: 15009 RVA: 0x000F39D2 File Offset: 0x000F1BD2
		public CodeRemoveEventStatement()
		{
		}

		// Token: 0x06003AA2 RID: 15010 RVA: 0x000F39DA File Offset: 0x000F1BDA
		public CodeRemoveEventStatement(CodeEventReferenceExpression eventRef, CodeExpression listener)
		{
			this.eventRef = eventRef;
			this.listener = listener;
		}

		// Token: 0x06003AA3 RID: 15011 RVA: 0x000F39F0 File Offset: 0x000F1BF0
		public CodeRemoveEventStatement(CodeExpression targetObject, string eventName, CodeExpression listener)
		{
			this.eventRef = new CodeEventReferenceExpression(targetObject, eventName);
			this.listener = listener;
		}

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x06003AA4 RID: 15012 RVA: 0x000F3A0C File Offset: 0x000F1C0C
		// (set) Token: 0x06003AA5 RID: 15013 RVA: 0x000F3A27 File Offset: 0x000F1C27
		public CodeEventReferenceExpression Event
		{
			get
			{
				if (this.eventRef == null)
				{
					this.eventRef = new CodeEventReferenceExpression();
				}
				return this.eventRef;
			}
			set
			{
				this.eventRef = value;
			}
		}

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x06003AA6 RID: 15014 RVA: 0x000F3A30 File Offset: 0x000F1C30
		// (set) Token: 0x06003AA7 RID: 15015 RVA: 0x000F3A38 File Offset: 0x000F1C38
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

		// Token: 0x04002BF6 RID: 11254
		private CodeEventReferenceExpression eventRef;

		// Token: 0x04002BF7 RID: 11255
		private CodeExpression listener;
	}
}

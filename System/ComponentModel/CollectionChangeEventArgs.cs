using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000524 RID: 1316
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class CollectionChangeEventArgs : EventArgs
	{
		// Token: 0x060031E5 RID: 12773 RVA: 0x000DFCD0 File Offset: 0x000DDED0
		public CollectionChangeEventArgs(CollectionChangeAction action, object element)
		{
			this.action = action;
			this.element = element;
		}

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x060031E6 RID: 12774 RVA: 0x000DFCE6 File Offset: 0x000DDEE6
		public virtual CollectionChangeAction Action
		{
			get
			{
				return this.action;
			}
		}

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x060031E7 RID: 12775 RVA: 0x000DFCEE File Offset: 0x000DDEEE
		public virtual object Element
		{
			get
			{
				return this.element;
			}
		}

		// Token: 0x04002936 RID: 10550
		private CollectionChangeAction action;

		// Token: 0x04002937 RID: 10551
		private object element;
	}
}

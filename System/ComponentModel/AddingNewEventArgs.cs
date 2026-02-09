using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200050A RID: 1290
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class AddingNewEventArgs : EventArgs
	{
		// Token: 0x060030F7 RID: 12535 RVA: 0x000DE08A File Offset: 0x000DC28A
		public AddingNewEventArgs()
		{
		}

		// Token: 0x060030F8 RID: 12536 RVA: 0x000DE092 File Offset: 0x000DC292
		public AddingNewEventArgs(object newObject)
		{
			this.newObject = newObject;
		}

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x060030F9 RID: 12537 RVA: 0x000DE0A1 File Offset: 0x000DC2A1
		// (set) Token: 0x060030FA RID: 12538 RVA: 0x000DE0A9 File Offset: 0x000DC2A9
		public object NewObject
		{
			get
			{
				return this.newObject;
			}
			set
			{
				this.newObject = value;
			}
		}

		// Token: 0x040028E4 RID: 10468
		private object newObject;
	}
}

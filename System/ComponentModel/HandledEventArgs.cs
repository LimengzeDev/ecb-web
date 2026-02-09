using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000554 RID: 1364
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class HandledEventArgs : EventArgs
	{
		// Token: 0x0600334A RID: 13130 RVA: 0x000E348E File Offset: 0x000E168E
		public HandledEventArgs() : this(false)
		{
		}

		// Token: 0x0600334B RID: 13131 RVA: 0x000E3497 File Offset: 0x000E1697
		public HandledEventArgs(bool defaultHandledValue)
		{
			this.handled = defaultHandledValue;
		}

		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x0600334C RID: 13132 RVA: 0x000E34A6 File Offset: 0x000E16A6
		// (set) Token: 0x0600334D RID: 13133 RVA: 0x000E34AE File Offset: 0x000E16AE
		public bool Handled
		{
			get
			{
				return this.handled;
			}
			set
			{
				this.handled = value;
			}
		}

		// Token: 0x0400299C RID: 10652
		private bool handled;
	}
}

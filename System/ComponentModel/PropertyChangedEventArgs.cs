using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000596 RID: 1430
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class PropertyChangedEventArgs : EventArgs
	{
		// Token: 0x06003519 RID: 13593 RVA: 0x000E713A File Offset: 0x000E533A
		[__DynamicallyInvokable]
		public PropertyChangedEventArgs(string propertyName)
		{
			this.propertyName = propertyName;
		}

		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x0600351A RID: 13594 RVA: 0x000E7149 File Offset: 0x000E5349
		[__DynamicallyInvokable]
		public virtual string PropertyName
		{
			[__DynamicallyInvokable]
			get
			{
				return this.propertyName;
			}
		}

		// Token: 0x04002A1E RID: 10782
		private readonly string propertyName;
	}
}

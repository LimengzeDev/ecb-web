using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000598 RID: 1432
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class PropertyChangingEventArgs : EventArgs
	{
		// Token: 0x0600351F RID: 13599 RVA: 0x000E7151 File Offset: 0x000E5351
		[__DynamicallyInvokable]
		public PropertyChangingEventArgs(string propertyName)
		{
			this.propertyName = propertyName;
		}

		// Token: 0x17000CF6 RID: 3318
		// (get) Token: 0x06003520 RID: 13600 RVA: 0x000E7160 File Offset: 0x000E5360
		[__DynamicallyInvokable]
		public virtual string PropertyName
		{
			[__DynamicallyInvokable]
			get
			{
				return this.propertyName;
			}
		}

		// Token: 0x04002A1F RID: 10783
		private readonly string propertyName;
	}
}

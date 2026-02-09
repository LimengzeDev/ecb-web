using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000531 RID: 1329
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class DataErrorsChangedEventArgs : EventArgs
	{
		// Token: 0x0600323E RID: 12862 RVA: 0x000E0E28 File Offset: 0x000DF028
		[__DynamicallyInvokable]
		public DataErrorsChangedEventArgs(string propertyName)
		{
			this.propertyName = propertyName;
		}

		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x0600323F RID: 12863 RVA: 0x000E0E37 File Offset: 0x000DF037
		[__DynamicallyInvokable]
		public virtual string PropertyName
		{
			[__DynamicallyInvokable]
			get
			{
				return this.propertyName;
			}
		}

		// Token: 0x0400294A RID: 10570
		private readonly string propertyName;
	}
}

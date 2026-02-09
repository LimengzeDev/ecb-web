using System;
using System.Collections.Generic;
using System.Security.Authentication.ExtendedProtection;

namespace System.Net
{
	// Token: 0x02000157 RID: 343
	[__DynamicallyInvokable]
	public abstract class TransportContext
	{
		// Token: 0x06000C0A RID: 3082
		[__DynamicallyInvokable]
		public abstract ChannelBinding GetChannelBinding(ChannelBindingKind kind);

		// Token: 0x06000C0B RID: 3083 RVA: 0x00040FBB File Offset: 0x0003F1BB
		public virtual IEnumerable<TokenBinding> GetTlsTokenBindings()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x00040FC2 File Offset: 0x0003F1C2
		[__DynamicallyInvokable]
		protected TransportContext()
		{
		}
	}
}

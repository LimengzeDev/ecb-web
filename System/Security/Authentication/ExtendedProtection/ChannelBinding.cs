using System;
using Microsoft.Win32.SafeHandles;

namespace System.Security.Authentication.ExtendedProtection
{
	// Token: 0x0200043F RID: 1087
	[__DynamicallyInvokable]
	public abstract class ChannelBinding : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06002876 RID: 10358 RVA: 0x000B9AC4 File Offset: 0x000B7CC4
		[__DynamicallyInvokable]
		protected ChannelBinding() : base(true)
		{
		}

		// Token: 0x06002877 RID: 10359 RVA: 0x000B9ACD File Offset: 0x000B7CCD
		[__DynamicallyInvokable]
		protected ChannelBinding(bool ownsHandle) : base(ownsHandle)
		{
		}

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x06002878 RID: 10360
		[__DynamicallyInvokable]
		public abstract int Size { [__DynamicallyInvokable] get; }
	}
}

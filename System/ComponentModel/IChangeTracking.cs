using System;

namespace System.ComponentModel
{
	// Token: 0x02000559 RID: 1369
	[__DynamicallyInvokable]
	public interface IChangeTracking
	{
		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x0600336C RID: 13164
		[__DynamicallyInvokable]
		bool IsChanged { [__DynamicallyInvokable] get; }

		// Token: 0x0600336D RID: 13165
		[__DynamicallyInvokable]
		void AcceptChanges();
	}
}

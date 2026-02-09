using System;

namespace System.ComponentModel
{
	// Token: 0x02000573 RID: 1395
	[__DynamicallyInvokable]
	public interface IRevertibleChangeTracking : IChangeTracking
	{
		// Token: 0x060033D0 RID: 13264
		[__DynamicallyInvokable]
		void RejectChanges();
	}
}

using System;

namespace System.ComponentModel
{
	// Token: 0x02000564 RID: 1380
	public interface INestedContainer : IContainer, IDisposable
	{
		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x0600339E RID: 13214
		IComponent Owner { get; }
	}
}

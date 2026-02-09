using System;
using System.Runtime.CompilerServices;

namespace System.Collections.Specialized
{
	// Token: 0x020003AA RID: 938
	[TypeForwardedFrom("WindowsBase, Version=3.0.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	[__DynamicallyInvokable]
	public interface INotifyCollectionChanged
	{
		// Token: 0x1400002A RID: 42
		// (add) Token: 0x06002305 RID: 8965
		// (remove) Token: 0x06002306 RID: 8966
		[__DynamicallyInvokable]
		event NotifyCollectionChangedEventHandler CollectionChanged;
	}
}

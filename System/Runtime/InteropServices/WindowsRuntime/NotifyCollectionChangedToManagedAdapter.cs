using System;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003F0 RID: 1008
	internal sealed class NotifyCollectionChangedToManagedAdapter
	{
		// Token: 0x06002627 RID: 9767 RVA: 0x000B02F9 File Offset: 0x000AE4F9
		private NotifyCollectionChangedToManagedAdapter()
		{
		}

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x06002628 RID: 9768 RVA: 0x000B0304 File Offset: 0x000AE504
		// (remove) Token: 0x06002629 RID: 9769 RVA: 0x000B033C File Offset: 0x000AE53C
		internal event NotifyCollectionChangedEventHandler CollectionChanged
		{
			[SecurityCritical]
			add
			{
				INotifyCollectionChanged_WinRT @object = JitHelpers.UnsafeCast<INotifyCollectionChanged_WinRT>(this);
				Func<NotifyCollectionChangedEventHandler, EventRegistrationToken> addMethod = new Func<NotifyCollectionChangedEventHandler, EventRegistrationToken>(@object.add_CollectionChanged);
				Action<EventRegistrationToken> removeMethod = new Action<EventRegistrationToken>(@object.remove_CollectionChanged);
				WindowsRuntimeMarshal.AddEventHandler<NotifyCollectionChangedEventHandler>(addMethod, removeMethod, value);
			}
			[SecurityCritical]
			remove
			{
				INotifyCollectionChanged_WinRT @object = JitHelpers.UnsafeCast<INotifyCollectionChanged_WinRT>(this);
				Action<EventRegistrationToken> removeMethod = new Action<EventRegistrationToken>(@object.remove_CollectionChanged);
				WindowsRuntimeMarshal.RemoveEventHandler<NotifyCollectionChangedEventHandler>(removeMethod, value);
			}
		}
	}
}

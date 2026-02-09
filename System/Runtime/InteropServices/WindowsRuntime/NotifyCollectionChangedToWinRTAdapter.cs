using System;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003F1 RID: 1009
	internal sealed class NotifyCollectionChangedToWinRTAdapter
	{
		// Token: 0x0600262A RID: 9770 RVA: 0x000B0365 File Offset: 0x000AE565
		private NotifyCollectionChangedToWinRTAdapter()
		{
		}

		// Token: 0x0600262B RID: 9771 RVA: 0x000B0370 File Offset: 0x000AE570
		[SecurityCritical]
		internal EventRegistrationToken add_CollectionChanged(NotifyCollectionChangedEventHandler value)
		{
			INotifyCollectionChanged notifyCollectionChanged = JitHelpers.UnsafeCast<INotifyCollectionChanged>(this);
			EventRegistrationTokenTable<NotifyCollectionChangedEventHandler> orCreateValue = NotifyCollectionChangedToWinRTAdapter.m_weakTable.GetOrCreateValue(notifyCollectionChanged);
			EventRegistrationToken result = orCreateValue.AddEventHandler(value);
			notifyCollectionChanged.CollectionChanged += value;
			return result;
		}

		// Token: 0x0600262C RID: 9772 RVA: 0x000B03A0 File Offset: 0x000AE5A0
		[SecurityCritical]
		internal void remove_CollectionChanged(EventRegistrationToken token)
		{
			INotifyCollectionChanged notifyCollectionChanged = JitHelpers.UnsafeCast<INotifyCollectionChanged>(this);
			EventRegistrationTokenTable<NotifyCollectionChangedEventHandler> orCreateValue = NotifyCollectionChangedToWinRTAdapter.m_weakTable.GetOrCreateValue(notifyCollectionChanged);
			NotifyCollectionChangedEventHandler notifyCollectionChangedEventHandler = orCreateValue.ExtractHandler(token);
			if (notifyCollectionChangedEventHandler != null)
			{
				notifyCollectionChanged.CollectionChanged -= notifyCollectionChangedEventHandler;
			}
		}

		// Token: 0x0400208C RID: 8332
		private static ConditionalWeakTable<INotifyCollectionChanged, EventRegistrationTokenTable<NotifyCollectionChangedEventHandler>> m_weakTable = new ConditionalWeakTable<INotifyCollectionChanged, EventRegistrationTokenTable<NotifyCollectionChangedEventHandler>>();
	}
}

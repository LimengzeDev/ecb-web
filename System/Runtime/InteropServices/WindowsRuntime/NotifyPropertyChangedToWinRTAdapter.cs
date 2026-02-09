using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003F3 RID: 1011
	internal sealed class NotifyPropertyChangedToWinRTAdapter
	{
		// Token: 0x06002631 RID: 9777 RVA: 0x000B0449 File Offset: 0x000AE649
		private NotifyPropertyChangedToWinRTAdapter()
		{
		}

		// Token: 0x06002632 RID: 9778 RVA: 0x000B0454 File Offset: 0x000AE654
		[SecurityCritical]
		internal EventRegistrationToken add_PropertyChanged(PropertyChangedEventHandler value)
		{
			INotifyPropertyChanged notifyPropertyChanged = JitHelpers.UnsafeCast<INotifyPropertyChanged>(this);
			EventRegistrationTokenTable<PropertyChangedEventHandler> orCreateValue = NotifyPropertyChangedToWinRTAdapter.m_weakTable.GetOrCreateValue(notifyPropertyChanged);
			EventRegistrationToken result = orCreateValue.AddEventHandler(value);
			notifyPropertyChanged.PropertyChanged += value;
			return result;
		}

		// Token: 0x06002633 RID: 9779 RVA: 0x000B0484 File Offset: 0x000AE684
		[SecurityCritical]
		internal void remove_PropertyChanged(EventRegistrationToken token)
		{
			INotifyPropertyChanged notifyPropertyChanged = JitHelpers.UnsafeCast<INotifyPropertyChanged>(this);
			EventRegistrationTokenTable<PropertyChangedEventHandler> orCreateValue = NotifyPropertyChangedToWinRTAdapter.m_weakTable.GetOrCreateValue(notifyPropertyChanged);
			PropertyChangedEventHandler propertyChangedEventHandler = orCreateValue.ExtractHandler(token);
			if (propertyChangedEventHandler != null)
			{
				notifyPropertyChanged.PropertyChanged -= propertyChangedEventHandler;
			}
		}

		// Token: 0x0400208D RID: 8333
		private static ConditionalWeakTable<INotifyPropertyChanged, EventRegistrationTokenTable<PropertyChangedEventHandler>> m_weakTable = new ConditionalWeakTable<INotifyPropertyChanged, EventRegistrationTokenTable<PropertyChangedEventHandler>>();
	}
}

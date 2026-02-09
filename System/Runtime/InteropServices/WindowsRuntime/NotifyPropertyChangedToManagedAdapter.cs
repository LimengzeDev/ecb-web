using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003F2 RID: 1010
	internal sealed class NotifyPropertyChangedToManagedAdapter
	{
		// Token: 0x0600262E RID: 9774 RVA: 0x000B03DE File Offset: 0x000AE5DE
		private NotifyPropertyChangedToManagedAdapter()
		{
		}

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x0600262F RID: 9775 RVA: 0x000B03E8 File Offset: 0x000AE5E8
		// (remove) Token: 0x06002630 RID: 9776 RVA: 0x000B0420 File Offset: 0x000AE620
		internal event PropertyChangedEventHandler PropertyChanged
		{
			[SecurityCritical]
			add
			{
				INotifyPropertyChanged_WinRT @object = JitHelpers.UnsafeCast<INotifyPropertyChanged_WinRT>(this);
				Func<PropertyChangedEventHandler, EventRegistrationToken> addMethod = new Func<PropertyChangedEventHandler, EventRegistrationToken>(@object.add_PropertyChanged);
				Action<EventRegistrationToken> removeMethod = new Action<EventRegistrationToken>(@object.remove_PropertyChanged);
				WindowsRuntimeMarshal.AddEventHandler<PropertyChangedEventHandler>(addMethod, removeMethod, value);
			}
			[SecurityCritical]
			remove
			{
				INotifyPropertyChanged_WinRT @object = JitHelpers.UnsafeCast<INotifyPropertyChanged_WinRT>(this);
				Action<EventRegistrationToken> removeMethod = new Action<EventRegistrationToken>(@object.remove_PropertyChanged);
				WindowsRuntimeMarshal.RemoveEventHandler<PropertyChangedEventHandler>(removeMethod, value);
			}
		}
	}
}

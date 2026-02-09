using System;
using System.ComponentModel;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003EA RID: 1002
	[Guid("cf75d69c-f2f4-486b-b302-bb4c09baebfa")]
	[ComImport]
	internal interface INotifyPropertyChanged_WinRT
	{
		// Token: 0x06002615 RID: 9749
		EventRegistrationToken add_PropertyChanged(PropertyChangedEventHandler value);

		// Token: 0x06002616 RID: 9750
		void remove_PropertyChanged(EventRegistrationToken token);
	}
}

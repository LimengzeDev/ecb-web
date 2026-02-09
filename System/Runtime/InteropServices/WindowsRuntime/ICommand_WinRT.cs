using System;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003EB RID: 1003
	[Guid("e5af3542-ca67-4081-995b-709dd13792df")]
	[ComImport]
	internal interface ICommand_WinRT
	{
		// Token: 0x06002617 RID: 9751
		EventRegistrationToken add_CanExecuteChanged(EventHandler<object> value);

		// Token: 0x06002618 RID: 9752
		void remove_CanExecuteChanged(EventRegistrationToken token);

		// Token: 0x06002619 RID: 9753
		bool CanExecute(object parameter);

		// Token: 0x0600261A RID: 9754
		void Execute(object parameter);
	}
}

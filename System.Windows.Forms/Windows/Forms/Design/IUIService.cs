using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000499 RID: 1177
	[Guid("06A9C74B-5E32-4561-BE73-381B37869F4F")]
	public interface IUIService
	{
		// Token: 0x170013CA RID: 5066
		// (get) Token: 0x0600500F RID: 20495
		IDictionary Styles { get; }

		// Token: 0x06005010 RID: 20496
		bool CanShowComponentEditor(object component);

		// Token: 0x06005011 RID: 20497
		IWin32Window GetDialogOwnerWindow();

		// Token: 0x06005012 RID: 20498
		void SetUIDirty();

		// Token: 0x06005013 RID: 20499
		bool ShowComponentEditor(object component, IWin32Window parent);

		// Token: 0x06005014 RID: 20500
		DialogResult ShowDialog(Form form);

		// Token: 0x06005015 RID: 20501
		void ShowError(string message);

		// Token: 0x06005016 RID: 20502
		void ShowError(Exception ex);

		// Token: 0x06005017 RID: 20503
		void ShowError(Exception ex, string message);

		// Token: 0x06005018 RID: 20504
		void ShowMessage(string message);

		// Token: 0x06005019 RID: 20505
		void ShowMessage(string message, string caption);

		// Token: 0x0600501A RID: 20506
		DialogResult ShowMessage(string message, string caption, MessageBoxButtons buttons);

		// Token: 0x0600501B RID: 20507
		bool ShowToolWindow(Guid toolWindow);
	}
}

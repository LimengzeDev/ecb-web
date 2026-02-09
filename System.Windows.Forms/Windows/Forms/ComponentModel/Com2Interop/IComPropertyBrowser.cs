using System;
using System.ComponentModel.Design;
using Microsoft.Win32;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x020004C4 RID: 1220
	public interface IComPropertyBrowser
	{
		// Token: 0x06005167 RID: 20839
		void DropDownDone();

		// Token: 0x1700140A RID: 5130
		// (get) Token: 0x06005168 RID: 20840
		bool InPropertySet { get; }

		// Token: 0x14000413 RID: 1043
		// (add) Token: 0x06005169 RID: 20841
		// (remove) Token: 0x0600516A RID: 20842
		event ComponentRenameEventHandler ComComponentNameChanged;

		// Token: 0x0600516B RID: 20843
		bool EnsurePendingChangesCommitted();

		// Token: 0x0600516C RID: 20844
		void HandleF4();

		// Token: 0x0600516D RID: 20845
		void LoadState(RegistryKey key);

		// Token: 0x0600516E RID: 20846
		void SaveState(RegistryKey key);
	}
}

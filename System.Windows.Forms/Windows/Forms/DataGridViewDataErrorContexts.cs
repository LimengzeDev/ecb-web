using System;

namespace System.Windows.Forms
{
	// Token: 0x020001BD RID: 445
	[Flags]
	public enum DataGridViewDataErrorContexts
	{
		// Token: 0x04000CED RID: 3309
		Formatting = 1,
		// Token: 0x04000CEE RID: 3310
		Display = 2,
		// Token: 0x04000CEF RID: 3311
		PreferredSize = 4,
		// Token: 0x04000CF0 RID: 3312
		RowDeletion = 8,
		// Token: 0x04000CF1 RID: 3313
		Parsing = 256,
		// Token: 0x04000CF2 RID: 3314
		Commit = 512,
		// Token: 0x04000CF3 RID: 3315
		InitialValueRestoration = 1024,
		// Token: 0x04000CF4 RID: 3316
		LeaveControl = 2048,
		// Token: 0x04000CF5 RID: 3317
		CurrentCellChange = 4096,
		// Token: 0x04000CF6 RID: 3318
		Scroll = 8192,
		// Token: 0x04000CF7 RID: 3319
		ClipboardContent = 16384
	}
}

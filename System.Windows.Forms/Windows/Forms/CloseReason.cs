using System;

namespace System.Windows.Forms
{
	// Token: 0x02000140 RID: 320
	public enum CloseReason
	{
		// Token: 0x040006CF RID: 1743
		None,
		// Token: 0x040006D0 RID: 1744
		WindowsShutDown,
		// Token: 0x040006D1 RID: 1745
		MdiFormClosing,
		// Token: 0x040006D2 RID: 1746
		UserClosing,
		// Token: 0x040006D3 RID: 1747
		TaskManagerClosing,
		// Token: 0x040006D4 RID: 1748
		FormOwnerClosing,
		// Token: 0x040006D5 RID: 1749
		ApplicationExitCall
	}
}

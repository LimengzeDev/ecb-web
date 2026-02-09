using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x020001C5 RID: 453
	[Flags]
	[ComVisible(true)]
	public enum DataGridViewElementStates
	{
		// Token: 0x04000D06 RID: 3334
		None = 0,
		// Token: 0x04000D07 RID: 3335
		Displayed = 1,
		// Token: 0x04000D08 RID: 3336
		Frozen = 2,
		// Token: 0x04000D09 RID: 3337
		ReadOnly = 4,
		// Token: 0x04000D0A RID: 3338
		Resizable = 8,
		// Token: 0x04000D0B RID: 3339
		ResizableSet = 16,
		// Token: 0x04000D0C RID: 3340
		Selected = 32,
		// Token: 0x04000D0D RID: 3341
		Visible = 64
	}
}

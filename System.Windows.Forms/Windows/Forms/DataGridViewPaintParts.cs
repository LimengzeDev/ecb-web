using System;

namespace System.Windows.Forms
{
	// Token: 0x020001F6 RID: 502
	[Flags]
	public enum DataGridViewPaintParts
	{
		// Token: 0x04000D61 RID: 3425
		None = 0,
		// Token: 0x04000D62 RID: 3426
		All = 127,
		// Token: 0x04000D63 RID: 3427
		Background = 1,
		// Token: 0x04000D64 RID: 3428
		Border = 2,
		// Token: 0x04000D65 RID: 3429
		ContentBackground = 4,
		// Token: 0x04000D66 RID: 3430
		ContentForeground = 8,
		// Token: 0x04000D67 RID: 3431
		ErrorIcon = 16,
		// Token: 0x04000D68 RID: 3432
		Focus = 32,
		// Token: 0x04000D69 RID: 3433
		SelectionBackground = 64
	}
}

using System;

namespace System.Windows.Forms
{
	// Token: 0x0200010B RID: 267
	[Flags]
	public enum AccessibleSelection
	{
		// Token: 0x040004E9 RID: 1257
		None = 0,
		// Token: 0x040004EA RID: 1258
		TakeFocus = 1,
		// Token: 0x040004EB RID: 1259
		TakeSelection = 2,
		// Token: 0x040004EC RID: 1260
		ExtendSelection = 4,
		// Token: 0x040004ED RID: 1261
		AddSelection = 8,
		// Token: 0x040004EE RID: 1262
		RemoveSelection = 16
	}
}

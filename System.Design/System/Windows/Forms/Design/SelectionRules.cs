using System;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200032B RID: 811
	[Flags]
	public enum SelectionRules
	{
		// Token: 0x0400189B RID: 6299
		None = 0,
		// Token: 0x0400189C RID: 6300
		Moveable = 268435456,
		// Token: 0x0400189D RID: 6301
		Visible = 1073741824,
		// Token: 0x0400189E RID: 6302
		Locked = -2147483648,
		// Token: 0x0400189F RID: 6303
		TopSizeable = 1,
		// Token: 0x040018A0 RID: 6304
		BottomSizeable = 2,
		// Token: 0x040018A1 RID: 6305
		LeftSizeable = 4,
		// Token: 0x040018A2 RID: 6306
		RightSizeable = 8,
		// Token: 0x040018A3 RID: 6307
		AllSizeable = 15
	}
}

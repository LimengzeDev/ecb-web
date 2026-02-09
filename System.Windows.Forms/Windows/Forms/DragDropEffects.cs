using System;

namespace System.Windows.Forms
{
	// Token: 0x02000226 RID: 550
	[Flags]
	public enum DragDropEffects
	{
		// Token: 0x04000E62 RID: 3682
		None = 0,
		// Token: 0x04000E63 RID: 3683
		Copy = 1,
		// Token: 0x04000E64 RID: 3684
		Move = 2,
		// Token: 0x04000E65 RID: 3685
		Link = 4,
		// Token: 0x04000E66 RID: 3686
		Scroll = -2147483648,
		// Token: 0x04000E67 RID: 3687
		All = -2147483645
	}
}

using System;

namespace Microsoft.Office.Core
{
	// Token: 0x0200002F RID: 47
	public enum MsoBarProtection
	{
		// Token: 0x040002D7 RID: 727
		msoBarNoProtection,
		// Token: 0x040002D8 RID: 728
		msoBarNoCustomize,
		// Token: 0x040002D9 RID: 729
		msoBarNoResize,
		// Token: 0x040002DA RID: 730
		msoBarNoMove = 4,
		// Token: 0x040002DB RID: 731
		msoBarNoChangeVisible = 8,
		// Token: 0x040002DC RID: 732
		msoBarNoChangeDock = 16,
		// Token: 0x040002DD RID: 733
		msoBarNoVerticalDock = 32,
		// Token: 0x040002DE RID: 734
		msoBarNoHorizontalDock = 64
	}
}

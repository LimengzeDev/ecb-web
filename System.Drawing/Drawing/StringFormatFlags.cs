using System;

namespace System.Drawing
{
	// Token: 0x02000048 RID: 72
	[Flags]
	public enum StringFormatFlags
	{
		// Token: 0x04000585 RID: 1413
		DirectionRightToLeft = 1,
		// Token: 0x04000586 RID: 1414
		DirectionVertical = 2,
		// Token: 0x04000587 RID: 1415
		FitBlackBox = 4,
		// Token: 0x04000588 RID: 1416
		DisplayFormatControl = 32,
		// Token: 0x04000589 RID: 1417
		NoFontFallback = 1024,
		// Token: 0x0400058A RID: 1418
		MeasureTrailingSpaces = 2048,
		// Token: 0x0400058B RID: 1419
		NoWrap = 4096,
		// Token: 0x0400058C RID: 1420
		LineLimit = 8192,
		// Token: 0x0400058D RID: 1421
		NoClip = 16384
	}
}

using System;

namespace System.Drawing.Drawing2D
{
	// Token: 0x020000CE RID: 206
	public enum PathPointType
	{
		// Token: 0x040009F4 RID: 2548
		Start,
		// Token: 0x040009F5 RID: 2549
		Line,
		// Token: 0x040009F6 RID: 2550
		Bezier = 3,
		// Token: 0x040009F7 RID: 2551
		PathTypeMask = 7,
		// Token: 0x040009F8 RID: 2552
		DashMode = 16,
		// Token: 0x040009F9 RID: 2553
		PathMarker = 32,
		// Token: 0x040009FA RID: 2554
		CloseSubpath = 128,
		// Token: 0x040009FB RID: 2555
		Bezier3 = 3
	}
}

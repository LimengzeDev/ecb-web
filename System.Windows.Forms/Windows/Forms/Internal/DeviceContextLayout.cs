using System;

namespace System.Windows.Forms.Internal
{
	// Token: 0x020004EC RID: 1260
	[Flags]
	internal enum DeviceContextLayout
	{
		// Token: 0x0400354A RID: 13642
		Normal = 0,
		// Token: 0x0400354B RID: 13643
		RightToLeft = 1,
		// Token: 0x0400354C RID: 13644
		BottomToTop = 2,
		// Token: 0x0400354D RID: 13645
		VerticalBeforeHorizontal = 4,
		// Token: 0x0400354E RID: 13646
		BitmapOrientationPreserved = 8
	}
}

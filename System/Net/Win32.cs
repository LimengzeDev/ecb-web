using System;

namespace System.Net
{
	// Token: 0x0200021E RID: 542
	internal static class Win32
	{
		// Token: 0x040015E6 RID: 5606
		internal const int OverlappedInternalOffset = 0;

		// Token: 0x040015E7 RID: 5607
		internal static int OverlappedInternalHighOffset = IntPtr.Size;

		// Token: 0x040015E8 RID: 5608
		internal static int OverlappedOffsetOffset = IntPtr.Size * 2;

		// Token: 0x040015E9 RID: 5609
		internal static int OverlappedOffsetHighOffset = IntPtr.Size * 2 + 4;

		// Token: 0x040015EA RID: 5610
		internal static int OverlappedhEventOffset = IntPtr.Size * 2 + 8;

		// Token: 0x040015EB RID: 5611
		internal static int OverlappedSize = IntPtr.Size * 3 + 8;
	}
}

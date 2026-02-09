using System;

namespace System.Net
{
	// Token: 0x02000113 RID: 275
	internal static class IntPtrHelper
	{
		// Token: 0x06000B00 RID: 2816 RVA: 0x0003CBD4 File Offset: 0x0003ADD4
		internal static IntPtr Add(IntPtr a, int b)
		{
			return (IntPtr)((long)a + (long)b);
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x0003CBE4 File Offset: 0x0003ADE4
		internal static long Subtract(IntPtr a, IntPtr b)
		{
			return (long)a - (long)b;
		}
	}
}

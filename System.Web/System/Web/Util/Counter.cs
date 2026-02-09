using System;

namespace System.Web.Util
{
	// Token: 0x020001EF RID: 495
	internal sealed class Counter
	{
		// Token: 0x060018B6 RID: 6326 RVA: 0x000031C1 File Offset: 0x000013C1
		private Counter()
		{
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x060018B7 RID: 6327 RVA: 0x0004C938 File Offset: 0x0004AB38
		internal static long Value
		{
			get
			{
				long result = 0L;
				SafeNativeMethods.QueryPerformanceCounter(ref result);
				return result;
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x060018B8 RID: 6328 RVA: 0x0004C954 File Offset: 0x0004AB54
		internal static long Frequency
		{
			get
			{
				long result = 0L;
				SafeNativeMethods.QueryPerformanceFrequency(ref result);
				return result;
			}
		}
	}
}

using System;

namespace System.Web.Util
{
	// Token: 0x020001D1 RID: 465
	internal interface IPerfCounters
	{
		// Token: 0x0600177C RID: 6012
		void IncrementCounter(AppPerfCounter counter);

		// Token: 0x0600177D RID: 6013
		void IncrementCounter(AppPerfCounter counter, int value);

		// Token: 0x0600177E RID: 6014
		void DecrementCounter(AppPerfCounter counter);

		// Token: 0x0600177F RID: 6015
		void SetCounter(AppPerfCounter counter, int value);
	}
}

using System;

namespace System.Net
{
	// Token: 0x020001E5 RID: 485
	internal class RequestLifetimeSetter
	{
		// Token: 0x060012D2 RID: 4818 RVA: 0x00063B9E File Offset: 0x00061D9E
		internal RequestLifetimeSetter(long requestStartTimestamp)
		{
			this.m_RequestStartTimestamp = requestStartTimestamp;
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x00063BAD File Offset: 0x00061DAD
		internal static void Report(RequestLifetimeSetter tracker)
		{
			if (tracker != null)
			{
				NetworkingPerfCounters.Instance.IncrementAverage(NetworkingPerfCounterName.HttpWebRequestAvgLifeTime, tracker.m_RequestStartTimestamp);
			}
		}

		// Token: 0x04001516 RID: 5398
		private long m_RequestStartTimestamp;
	}
}

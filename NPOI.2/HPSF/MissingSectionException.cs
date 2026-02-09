using System;

namespace NPOI.HPSF
{
	// Token: 0x0200011B RID: 283
	public class MissingSectionException : HPSFRuntimeException
	{
		// Token: 0x060009E3 RID: 2531 RVA: 0x000174F2 File Offset: 0x000156F2
		public MissingSectionException()
		{
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x000174FA File Offset: 0x000156FA
		public MissingSectionException(string msg) : base(msg)
		{
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x00017503 File Offset: 0x00015703
		public MissingSectionException(Exception reason) : base(reason)
		{
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x0001750C File Offset: 0x0001570C
		public MissingSectionException(string msg, Exception reason) : base(msg, reason)
		{
		}
	}
}

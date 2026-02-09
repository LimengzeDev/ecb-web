using System;

namespace NPOI.HPSF
{
	// Token: 0x02000158 RID: 344
	[Serializable]
	public class NoSingleSectionException : HPSFRuntimeException
	{
		// Token: 0x060009E5 RID: 2533 RVA: 0x000270C0 File Offset: 0x000252C0
		public NoSingleSectionException()
		{
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x000270C8 File Offset: 0x000252C8
		public NoSingleSectionException(string msg) : base(msg)
		{
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x000270D1 File Offset: 0x000252D1
		public NoSingleSectionException(Exception reason) : base(reason)
		{
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x000270DA File Offset: 0x000252DA
		public NoSingleSectionException(string msg, Exception reason) : base(msg, reason)
		{
		}
	}
}

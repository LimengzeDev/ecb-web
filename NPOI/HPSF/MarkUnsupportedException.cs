using System;

namespace NPOI.HPSF
{
	// Token: 0x02000150 RID: 336
	[Serializable]
	public class MarkUnsupportedException : HPSFException
	{
		// Token: 0x060009A2 RID: 2466 RVA: 0x00026019 File Offset: 0x00024219
		public MarkUnsupportedException()
		{
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x00026021 File Offset: 0x00024221
		public MarkUnsupportedException(string msg) : base(msg)
		{
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x0002602A File Offset: 0x0002422A
		public MarkUnsupportedException(Exception reason) : base(reason)
		{
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00026033 File Offset: 0x00024233
		public MarkUnsupportedException(string msg, Exception reason) : base(msg, reason)
		{
		}
	}
}

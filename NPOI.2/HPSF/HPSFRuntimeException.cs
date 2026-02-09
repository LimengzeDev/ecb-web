using System;

namespace NPOI.HPSF
{
	// Token: 0x0200004C RID: 76
	public class HPSFRuntimeException : Exception
	{
		// Token: 0x0600025D RID: 605 RVA: 0x00006C5B File Offset: 0x00004E5B
		public HPSFRuntimeException()
		{
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00006C63 File Offset: 0x00004E63
		public HPSFRuntimeException(string msg) : base(msg)
		{
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00006C6C File Offset: 0x00004E6C
		public HPSFRuntimeException(Exception reason) : base(reason.Message, reason)
		{
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00006C7B File Offset: 0x00004E7B
		public HPSFRuntimeException(string msg, Exception reason) : base(msg, reason)
		{
		}
	}
}

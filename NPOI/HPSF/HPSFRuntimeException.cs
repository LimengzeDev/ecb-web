using System;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x0200014C RID: 332
	[Serializable]
	public class HPSFRuntimeException : RuntimeException
	{
		// Token: 0x06000995 RID: 2453 RVA: 0x00025F3B File Offset: 0x0002413B
		public HPSFRuntimeException()
		{
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x00025F43 File Offset: 0x00024143
		public HPSFRuntimeException(string msg) : base(msg)
		{
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x00025F4C File Offset: 0x0002414C
		public HPSFRuntimeException(Exception reason) : base(reason.Message, reason)
		{
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x00025F5B File Offset: 0x0002415B
		public HPSFRuntimeException(string msg, Exception reason) : base(msg, reason)
		{
		}
	}
}

using System;

namespace NPOI.HPSF
{
	// Token: 0x020000A7 RID: 167
	public class NoFormatIDException : HPSFRuntimeException
	{
		// Token: 0x06000527 RID: 1319 RVA: 0x0000D1EA File Offset: 0x0000B3EA
		public NoFormatIDException()
		{
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0000D1F2 File Offset: 0x0000B3F2
		public NoFormatIDException(string msg) : base(msg)
		{
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0000D1FB File Offset: 0x0000B3FB
		public NoFormatIDException(Exception reason) : base(reason)
		{
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0000D204 File Offset: 0x0000B404
		public NoFormatIDException(string msg, Exception reason) : base(msg, reason)
		{
		}
	}
}

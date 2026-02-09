using System;

namespace NPOI.HPSF
{
	// Token: 0x0200022E RID: 558
	public class NoSingleSectionException : HPSFRuntimeException
	{
		// Token: 0x0600146B RID: 5227 RVA: 0x0003716A File Offset: 0x0003536A
		public NoSingleSectionException()
		{
		}

		// Token: 0x0600146C RID: 5228 RVA: 0x00037172 File Offset: 0x00035372
		public NoSingleSectionException(string msg) : base(msg)
		{
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x0003717B File Offset: 0x0003537B
		public NoSingleSectionException(Exception reason) : base(reason)
		{
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x00037184 File Offset: 0x00035384
		public NoSingleSectionException(string msg, Exception reason) : base(msg, reason)
		{
		}
	}
}

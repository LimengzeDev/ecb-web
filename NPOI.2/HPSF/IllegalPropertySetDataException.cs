using System;

namespace NPOI.HPSF
{
	// Token: 0x0200011C RID: 284
	public class IllegalPropertySetDataException : HPSFRuntimeException
	{
		// Token: 0x060009E7 RID: 2535 RVA: 0x00017516 File Offset: 0x00015716
		public IllegalPropertySetDataException()
		{
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x0001751E File Offset: 0x0001571E
		public IllegalPropertySetDataException(string msg) : base(msg)
		{
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x00017527 File Offset: 0x00015727
		public IllegalPropertySetDataException(Exception reason) : base(reason)
		{
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x00017530 File Offset: 0x00015730
		public IllegalPropertySetDataException(string msg, Exception reason) : base(msg, reason)
		{
		}
	}
}

using System;

namespace NPOI.HPSF
{
	// Token: 0x0200027D RID: 637
	public class NoPropertySetStreamException : HPSFException
	{
		// Token: 0x0600170E RID: 5902 RVA: 0x0003ED60 File Offset: 0x0003CF60
		public NoPropertySetStreamException()
		{
		}

		// Token: 0x0600170F RID: 5903 RVA: 0x0003ED68 File Offset: 0x0003CF68
		public NoPropertySetStreamException(string msg) : base(msg)
		{
		}

		// Token: 0x06001710 RID: 5904 RVA: 0x0003ED71 File Offset: 0x0003CF71
		public NoPropertySetStreamException(Exception reason) : base(reason)
		{
		}

		// Token: 0x06001711 RID: 5905 RVA: 0x0003ED7A File Offset: 0x0003CF7A
		public NoPropertySetStreamException(string msg, Exception reason) : base(msg, reason)
		{
		}
	}
}

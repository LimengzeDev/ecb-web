using System;

namespace NPOI.HPSF
{
	// Token: 0x020000E0 RID: 224
	public class MarkUnsupportedException : HPSFException
	{
		// Token: 0x0600073C RID: 1852 RVA: 0x00010FCF File Offset: 0x0000F1CF
		public MarkUnsupportedException()
		{
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x00010FD7 File Offset: 0x0000F1D7
		public MarkUnsupportedException(string msg) : base(msg)
		{
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x00010FE0 File Offset: 0x0000F1E0
		public MarkUnsupportedException(Exception reason) : base(reason)
		{
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00010FE9 File Offset: 0x0000F1E9
		public MarkUnsupportedException(string msg, Exception reason) : base(msg, reason)
		{
		}
	}
}

using System;

namespace NPOI.HPSF
{
	// Token: 0x02000048 RID: 72
	public class HPSFException : Exception
	{
		// Token: 0x06000253 RID: 595 RVA: 0x00006B99 File Offset: 0x00004D99
		public HPSFException()
		{
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00006BA1 File Offset: 0x00004DA1
		public HPSFException(string msg) : base(msg)
		{
		}

		// Token: 0x06000255 RID: 597 RVA: 0x00006BAA File Offset: 0x00004DAA
		public HPSFException(Exception reason) : base("", reason)
		{
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00006BB8 File Offset: 0x00004DB8
		public HPSFException(string msg, Exception reason) : base(msg, reason)
		{
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000257 RID: 599 RVA: 0x00006BC2 File Offset: 0x00004DC2
		public Exception Reason
		{
			get
			{
				return base.InnerException;
			}
		}
	}
}

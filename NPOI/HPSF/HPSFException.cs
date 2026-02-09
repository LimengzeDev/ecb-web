using System;

namespace NPOI.HPSF
{
	// Token: 0x0200014A RID: 330
	[Serializable]
	public class HPSFException : Exception
	{
		// Token: 0x0600098C RID: 2444 RVA: 0x00025EE1 File Offset: 0x000240E1
		public HPSFException()
		{
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x00025EE9 File Offset: 0x000240E9
		public HPSFException(string msg) : base(msg)
		{
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x00025EF2 File Offset: 0x000240F2
		public HPSFException(Exception reason) : base("", reason)
		{
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x00025F00 File Offset: 0x00024100
		public HPSFException(string msg, Exception reason) : base(msg, reason)
		{
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000990 RID: 2448 RVA: 0x00025F0A File Offset: 0x0002410A
		public Exception Reason
		{
			get
			{
				return base.InnerException;
			}
		}
	}
}

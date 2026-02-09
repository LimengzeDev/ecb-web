using System;

namespace NPOI.HSSF.EventUserModel
{
	// Token: 0x02000341 RID: 833
	public class HSSFUserException : Exception
	{
		// Token: 0x06001F76 RID: 8054 RVA: 0x0005B426 File Offset: 0x00059626
		public HSSFUserException()
		{
		}

		// Token: 0x06001F77 RID: 8055 RVA: 0x0005B42E File Offset: 0x0005962E
		public HSSFUserException(string msg) : base(msg)
		{
		}

		// Token: 0x06001F78 RID: 8056 RVA: 0x0005B437 File Offset: 0x00059637
		public HSSFUserException(Exception reason)
		{
		}

		// Token: 0x06001F79 RID: 8057 RVA: 0x0005B43F File Offset: 0x0005963F
		public HSSFUserException(string msg, Exception reason) : base(msg, reason)
		{
		}
	}
}

using System;

namespace NPOI.HPSF
{
	// Token: 0x0200015F RID: 351
	[Serializable]
	public class UnexpectedPropertySetTypeException : HPSFException
	{
		// Token: 0x06000A39 RID: 2617 RVA: 0x00027B2E File Offset: 0x00025D2E
		public UnexpectedPropertySetTypeException()
		{
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x00027B36 File Offset: 0x00025D36
		public UnexpectedPropertySetTypeException(string msg) : base(msg)
		{
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x00027B3F File Offset: 0x00025D3F
		public UnexpectedPropertySetTypeException(Exception reason) : base(reason)
		{
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x00027B48 File Offset: 0x00025D48
		public UnexpectedPropertySetTypeException(string msg, Exception reason) : base(msg, reason)
		{
		}
	}
}

using System;

namespace NPOI.HPSF
{
	// Token: 0x02000156 RID: 342
	[Serializable]
	public class NoFormatIDException : HPSFRuntimeException
	{
		// Token: 0x060009DD RID: 2525 RVA: 0x00027078 File Offset: 0x00025278
		public NoFormatIDException()
		{
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x00027080 File Offset: 0x00025280
		public NoFormatIDException(string msg) : base(msg)
		{
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x00027089 File Offset: 0x00025289
		public NoFormatIDException(Exception reason) : base(reason)
		{
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x00027092 File Offset: 0x00025292
		public NoFormatIDException(string msg, Exception reason) : base(msg, reason)
		{
		}
	}
}

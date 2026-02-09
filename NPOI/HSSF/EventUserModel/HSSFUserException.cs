using System;

namespace NPOI.HSSF.EventUserModel
{
	// Token: 0x02000177 RID: 375
	[Serializable]
	public class HSSFUserException : Exception
	{
		// Token: 0x06000B4F RID: 2895 RVA: 0x0002B404 File Offset: 0x00029604
		public HSSFUserException()
		{
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x0002B40C File Offset: 0x0002960C
		public HSSFUserException(string msg) : base(msg)
		{
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x0002B415 File Offset: 0x00029615
		public HSSFUserException(Exception reason)
		{
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x0002B41D File Offset: 0x0002961D
		public HSSFUserException(string msg, Exception reason) : base(msg, reason)
		{
		}
	}
}

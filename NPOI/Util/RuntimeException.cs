using System;

namespace NPOI.Util
{
	// Token: 0x0200014B RID: 331
	[Serializable]
	public class RuntimeException : Exception
	{
		// Token: 0x06000991 RID: 2449 RVA: 0x00025F12 File Offset: 0x00024112
		public RuntimeException()
		{
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x00025F1A File Offset: 0x0002411A
		public RuntimeException(string message) : base(message)
		{
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x00025F23 File Offset: 0x00024123
		public RuntimeException(Exception e) : base("", e)
		{
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x00025F31 File Offset: 0x00024131
		public RuntimeException(string exception, Exception ex) : base(exception, ex)
		{
		}
	}
}

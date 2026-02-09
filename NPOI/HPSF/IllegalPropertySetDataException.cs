using System;

namespace NPOI.HPSF
{
	// Token: 0x0200014D RID: 333
	[Serializable]
	public class IllegalPropertySetDataException : HPSFRuntimeException
	{
		// Token: 0x06000999 RID: 2457 RVA: 0x00025F65 File Offset: 0x00024165
		public IllegalPropertySetDataException()
		{
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x00025F6D File Offset: 0x0002416D
		public IllegalPropertySetDataException(string msg) : base(msg)
		{
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00025F76 File Offset: 0x00024176
		public IllegalPropertySetDataException(Exception reason) : base(reason)
		{
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x00025F7F File Offset: 0x0002417F
		public IllegalPropertySetDataException(string msg, Exception reason) : base(msg, reason)
		{
		}
	}
}

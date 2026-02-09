using System;

namespace NPOI.HPSF
{
	// Token: 0x02000151 RID: 337
	[Serializable]
	public class MissingSectionException : HPSFRuntimeException
	{
		// Token: 0x060009A6 RID: 2470 RVA: 0x0002603D File Offset: 0x0002423D
		public MissingSectionException()
		{
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x00026045 File Offset: 0x00024245
		public MissingSectionException(string msg) : base(msg)
		{
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x0002604E File Offset: 0x0002424E
		public MissingSectionException(Exception reason) : base(reason)
		{
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x00026057 File Offset: 0x00024257
		public MissingSectionException(string msg, Exception reason) : base(msg, reason)
		{
		}
	}
}

using System;

namespace NPOI.HPSF
{
	// Token: 0x020000A6 RID: 166
	public class UnexpectedPropertySetTypeException : HPSFException
	{
		// Token: 0x06000523 RID: 1315 RVA: 0x0000D1C6 File Offset: 0x0000B3C6
		public UnexpectedPropertySetTypeException()
		{
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0000D1CE File Offset: 0x0000B3CE
		public UnexpectedPropertySetTypeException(string msg) : base(msg)
		{
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0000D1D7 File Offset: 0x0000B3D7
		public UnexpectedPropertySetTypeException(Exception reason) : base(reason)
		{
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0000D1E0 File Offset: 0x0000B3E0
		public UnexpectedPropertySetTypeException(string msg, Exception reason) : base(msg, reason)
		{
		}
	}
}

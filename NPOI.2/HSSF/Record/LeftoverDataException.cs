using System;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000248 RID: 584
	public class LeftoverDataException : Exception
	{
		// Token: 0x0600157F RID: 5503 RVA: 0x0003A37C File Offset: 0x0003857C
		public LeftoverDataException(int sid, int remainingByteCount) : base(string.Concat(new object[]
		{
			"Initialisation of record 0x",
			StringUtil.ToHexString(sid).ToUpper(),
			" left ",
			remainingByteCount,
			" bytes remaining still to be read."
		}))
		{
		}
	}
}

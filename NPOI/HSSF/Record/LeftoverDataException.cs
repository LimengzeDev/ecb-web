using System;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002A3 RID: 675
	[Serializable]
	public class LeftoverDataException : Exception
	{
		// Token: 0x06001943 RID: 6467 RVA: 0x00059E1C File Offset: 0x0005801C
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

using System;

namespace NPOI.SS.Format
{
	// Token: 0x02000228 RID: 552
	internal class NumberCellFormatType : CellFormatType
	{
		// Token: 0x06001414 RID: 5140 RVA: 0x00049303 File Offset: 0x00047503
		public override CellFormatter Formatter(string pattern)
		{
			return new CellNumberFormatter(pattern);
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x0004930B File Offset: 0x0004750B
		public override bool IsSpecial(char ch)
		{
			return false;
		}
	}
}

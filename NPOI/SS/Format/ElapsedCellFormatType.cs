using System;

namespace NPOI.SS.Format
{
	// Token: 0x0200022A RID: 554
	internal class ElapsedCellFormatType : CellFormatType
	{
		// Token: 0x0600141A RID: 5146 RVA: 0x0004933C File Offset: 0x0004753C
		public override bool IsSpecial(char ch)
		{
			return false;
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x0004933F File Offset: 0x0004753F
		public override CellFormatter Formatter(string pattern)
		{
			return new CellElapsedFormatter(pattern);
		}
	}
}

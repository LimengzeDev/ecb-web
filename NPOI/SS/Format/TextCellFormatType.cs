using System;

namespace NPOI.SS.Format
{
	// Token: 0x0200022B RID: 555
	internal class TextCellFormatType : CellFormatType
	{
		// Token: 0x0600141D RID: 5149 RVA: 0x0004934F File Offset: 0x0004754F
		public override bool IsSpecial(char ch)
		{
			return false;
		}

		// Token: 0x0600141E RID: 5150 RVA: 0x00049352 File Offset: 0x00047552
		public override CellFormatter Formatter(string pattern)
		{
			return new CellTextFormatter(pattern);
		}
	}
}

using System;

namespace NPOI.SS.Format
{
	// Token: 0x02000229 RID: 553
	internal class DateCellFormatType : CellFormatType
	{
		// Token: 0x06001417 RID: 5143 RVA: 0x00049316 File Offset: 0x00047516
		public override bool IsSpecial(char ch)
		{
			return ch == '\'' || (ch <= '\u007f' && char.IsLetter(ch));
		}

		// Token: 0x06001418 RID: 5144 RVA: 0x0004932C File Offset: 0x0004752C
		public override CellFormatter Formatter(string pattern)
		{
			return new CellDateFormatter(pattern);
		}
	}
}

using System;

namespace NPOI.SS.Format
{
	// Token: 0x02000226 RID: 550
	public abstract class CellFormatType
	{
		// Token: 0x0600140D RID: 5133
		public abstract bool IsSpecial(char ch);

		// Token: 0x0600140E RID: 5134
		public abstract CellFormatter Formatter(string pattern);

		// Token: 0x04000B4A RID: 2890
		public static readonly CellFormatType GENERAL = new GeneralCellFormatType();

		// Token: 0x04000B4B RID: 2891
		public static readonly CellFormatType NUMBER = new NumberCellFormatType();

		// Token: 0x04000B4C RID: 2892
		public static readonly CellFormatType DATE = new DateCellFormatType();

		// Token: 0x04000B4D RID: 2893
		public static readonly CellFormatType ELAPSED = new ElapsedCellFormatType();

		// Token: 0x04000B4E RID: 2894
		public static readonly CellFormatType TEXT = new TextCellFormatType();
	}
}

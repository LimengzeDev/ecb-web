using System;

namespace NPOI.SS.Format
{
	// Token: 0x02000227 RID: 551
	internal class GeneralCellFormatType : CellFormatType
	{
		// Token: 0x06001411 RID: 5137 RVA: 0x000492F1 File Offset: 0x000474F1
		public override CellFormatter Formatter(string pattern)
		{
			return new CellGeneralFormatter();
		}

		// Token: 0x06001412 RID: 5138 RVA: 0x000492F8 File Offset: 0x000474F8
		public override bool IsSpecial(char ch)
		{
			return false;
		}
	}
}

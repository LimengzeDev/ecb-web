using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000234 RID: 564
	public class PrintCellComments
	{
		// Token: 0x060014A3 RID: 5283 RVA: 0x00037A38 File Offset: 0x00035C38
		private PrintCellComments(int comments)
		{
			this.comments = comments;
			PrintCellComments._table[this.Value] = this;
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x060014A4 RID: 5284 RVA: 0x00037A54 File Offset: 0x00035C54
		public int Value
		{
			get
			{
				return this.comments;
			}
		}

		// Token: 0x060014A5 RID: 5285 RVA: 0x00037A5C File Offset: 0x00035C5C
		public static PrintCellComments ValueOf(int value)
		{
			return PrintCellComments._table[value];
		}

		// Token: 0x04000928 RID: 2344
		public static PrintCellComments NONE = new PrintCellComments(1);

		// Token: 0x04000929 RID: 2345
		public static PrintCellComments AS_DISPLAYED = new PrintCellComments(2);

		// Token: 0x0400092A RID: 2346
		public static PrintCellComments AT_END = new PrintCellComments(3);

		// Token: 0x0400092B RID: 2347
		private int comments;

		// Token: 0x0400092C RID: 2348
		private static PrintCellComments[] _table = new PrintCellComments[4];
	}
}

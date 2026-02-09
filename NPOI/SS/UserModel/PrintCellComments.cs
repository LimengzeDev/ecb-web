using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000543 RID: 1347
	public class PrintCellComments
	{
		// Token: 0x06002D61 RID: 11617 RVA: 0x00090CA4 File Offset: 0x0008EEA4
		static PrintCellComments()
		{
			PrintCellComments.NONE = new PrintCellComments(1);
			PrintCellComments.AS_DISPLAYED = new PrintCellComments(2);
			PrintCellComments.AT_END = new PrintCellComments(3);
		}

		// Token: 0x06002D62 RID: 11618 RVA: 0x00090CD2 File Offset: 0x0008EED2
		private PrintCellComments(int comments)
		{
			this.comments = comments;
			PrintCellComments._table[this.Value] = this;
		}

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x06002D63 RID: 11619 RVA: 0x00090CEE File Offset: 0x0008EEEE
		public int Value
		{
			get
			{
				return this.comments;
			}
		}

		// Token: 0x06002D64 RID: 11620 RVA: 0x00090CF6 File Offset: 0x0008EEF6
		public static PrintCellComments ValueOf(int value)
		{
			return PrintCellComments._table[value];
		}

		// Token: 0x040015FD RID: 5629
		public static PrintCellComments NONE;

		// Token: 0x040015FE RID: 5630
		public static PrintCellComments AS_DISPLAYED;

		// Token: 0x040015FF RID: 5631
		public static PrintCellComments AT_END;

		// Token: 0x04001600 RID: 5632
		private int comments;

		// Token: 0x04001601 RID: 5633
		private static PrintCellComments[] _table = new PrintCellComments[4];
	}
}

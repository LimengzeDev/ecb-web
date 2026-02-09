using System;

namespace NPOI.HSSF.EventUserModel.DummyRecord
{
	// Token: 0x0200016B RID: 363
	public class MissingCellDummyRecord : DummyRecordBase
	{
		// Token: 0x06000A72 RID: 2674 RVA: 0x00028E08 File Offset: 0x00027008
		public MissingCellDummyRecord(int row, int column)
		{
			this.row = row;
			this.column = column;
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000A73 RID: 2675 RVA: 0x00028E1E File Offset: 0x0002701E
		public int Row
		{
			get
			{
				return this.row;
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000A74 RID: 2676 RVA: 0x00028E26 File Offset: 0x00027026
		public int Column
		{
			get
			{
				return this.column;
			}
		}

		// Token: 0x04000776 RID: 1910
		private int row;

		// Token: 0x04000777 RID: 1911
		private int column;
	}
}

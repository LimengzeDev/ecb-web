using System;

namespace NPOI.HSSF.EventUserModel.DummyRecord
{
	// Token: 0x0200016A RID: 362
	public class LastCellOfRowDummyRecord : DummyRecordBase
	{
		// Token: 0x06000A6F RID: 2671 RVA: 0x00028DE2 File Offset: 0x00026FE2
		public LastCellOfRowDummyRecord(int row, int lastColumnNumber)
		{
			this.row = row;
			this.lastColumnNumber = lastColumnNumber;
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000A70 RID: 2672 RVA: 0x00028DF8 File Offset: 0x00026FF8
		public int Row
		{
			get
			{
				return this.row;
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000A71 RID: 2673 RVA: 0x00028E00 File Offset: 0x00027000
		public int LastColumnNumber
		{
			get
			{
				return this.lastColumnNumber;
			}
		}

		// Token: 0x04000774 RID: 1908
		private int row;

		// Token: 0x04000775 RID: 1909
		private int lastColumnNumber;
	}
}

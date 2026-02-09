using System;

namespace NPOI.HSSF.EventUserModel.DummyRecord
{
	// Token: 0x0200016C RID: 364
	public class MissingRowDummyRecord : DummyRecordBase
	{
		// Token: 0x06000A75 RID: 2677 RVA: 0x00028E2E File Offset: 0x0002702E
		public MissingRowDummyRecord(int rowNumber)
		{
			this.rowNumber = rowNumber;
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000A76 RID: 2678 RVA: 0x00028E3D File Offset: 0x0002703D
		public int RowNumber
		{
			get
			{
				return this.rowNumber;
			}
		}

		// Token: 0x04000778 RID: 1912
		private int rowNumber;
	}
}

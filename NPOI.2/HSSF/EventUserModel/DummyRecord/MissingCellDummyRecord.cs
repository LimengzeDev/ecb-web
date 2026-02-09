using System;
using NPOI.HSSF.Record;

namespace NPOI.HSSF.EventUserModel.DummyRecord
{
	// Token: 0x020002DB RID: 731
	public class MissingCellDummyRecord : Record
	{
		// Token: 0x06001AA7 RID: 6823 RVA: 0x0004B161 File Offset: 0x00049361
		public MissingCellDummyRecord(int row, int column)
		{
			this.row = row;
			this.column = column;
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06001AA8 RID: 6824 RVA: 0x0004B177 File Offset: 0x00049377
		public override short Sid
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x0004B17A File Offset: 0x0004937A
		public override int Serialize(int offset, byte[] data)
		{
			return -1;
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06001AAA RID: 6826 RVA: 0x0004B17D File Offset: 0x0004937D
		public int Row
		{
			get
			{
				return this.row;
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06001AAB RID: 6827 RVA: 0x0004B185 File Offset: 0x00049385
		public int Column
		{
			get
			{
				return this.column;
			}
		}

		// Token: 0x04000CA6 RID: 3238
		private int row;

		// Token: 0x04000CA7 RID: 3239
		private int column;
	}
}

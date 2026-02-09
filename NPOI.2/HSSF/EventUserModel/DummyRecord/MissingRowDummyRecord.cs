using System;
using NPOI.HSSF.Record;

namespace NPOI.HSSF.EventUserModel.DummyRecord
{
	// Token: 0x020000DE RID: 222
	public class MissingRowDummyRecord : Record
	{
		// Token: 0x06000737 RID: 1847 RVA: 0x00010FB2 File Offset: 0x0000F1B2
		public MissingRowDummyRecord(int rowNumber)
		{
			this.rowNumber = rowNumber;
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x00010FC1 File Offset: 0x0000F1C1
		public override short Sid
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x00010FC4 File Offset: 0x0000F1C4
		public override int Serialize(int offset, byte[] data)
		{
			return -1;
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x00010FC7 File Offset: 0x0000F1C7
		public int RowNumber
		{
			get
			{
				return this.rowNumber;
			}
		}

		// Token: 0x04000332 RID: 818
		private int rowNumber;
	}
}

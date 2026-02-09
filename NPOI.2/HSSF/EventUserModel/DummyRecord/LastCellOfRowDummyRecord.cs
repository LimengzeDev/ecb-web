using System;
using NPOI.HSSF.Record;

namespace NPOI.HSSF.EventUserModel.DummyRecord
{
	// Token: 0x020002DC RID: 732
	public class LastCellOfRowDummyRecord : Record
	{
		// Token: 0x06001AAC RID: 6828 RVA: 0x0004B18D File Offset: 0x0004938D
		public LastCellOfRowDummyRecord(int row, int lastColumnNumber)
		{
			this.row = row;
			this.lastColumnNumber = lastColumnNumber;
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06001AAD RID: 6829 RVA: 0x0004B1A3 File Offset: 0x000493A3
		public int Row
		{
			get
			{
				return this.row;
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06001AAE RID: 6830 RVA: 0x0004B1AB File Offset: 0x000493AB
		public int LastColumnNumber
		{
			get
			{
				return this.lastColumnNumber;
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06001AAF RID: 6831 RVA: 0x0004B1B3 File Offset: 0x000493B3
		public override short Sid
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x0004B1B6 File Offset: 0x000493B6
		public override int Serialize(int offset, byte[] data)
		{
			return -1;
		}

		// Token: 0x04000CA8 RID: 3240
		private int row;

		// Token: 0x04000CA9 RID: 3241
		private int lastColumnNumber;
	}
}

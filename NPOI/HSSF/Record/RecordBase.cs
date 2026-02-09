using System;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200001F RID: 31
	public abstract class RecordBase
	{
		// Token: 0x060000AA RID: 170
		public abstract int Serialize(int offset, byte[] data);

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000AB RID: 171
		public abstract int RecordSize { get; }
	}
}

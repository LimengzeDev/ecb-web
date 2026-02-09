using System;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200001B RID: 27
	public interface RecordBase
	{
		// Token: 0x060000E9 RID: 233
		int Serialize(int offset, byte[] data);

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000EA RID: 234
		int RecordSize { get; }

		// Token: 0x060000EB RID: 235
		Record CloneViaReserialise();
	}
}

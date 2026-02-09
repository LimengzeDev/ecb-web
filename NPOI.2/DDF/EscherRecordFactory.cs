using System;

namespace NPOI.DDF
{
	// Token: 0x020000E5 RID: 229
	public interface EscherRecordFactory
	{
		// Token: 0x060007C0 RID: 1984
		EscherRecord CreateRecord(byte[] data, int offset);
	}
}

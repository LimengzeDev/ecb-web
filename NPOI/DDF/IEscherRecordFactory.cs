using System;

namespace NPOI.DDF
{
	// Token: 0x0200011A RID: 282
	public interface IEscherRecordFactory
	{
		// Token: 0x06000748 RID: 1864
		EscherRecord CreateRecord(byte[] data, int offset);
	}
}

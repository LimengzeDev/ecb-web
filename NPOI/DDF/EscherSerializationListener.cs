using System;

namespace NPOI.DDF
{
	// Token: 0x02000136 RID: 310
	public interface EscherSerializationListener
	{
		// Token: 0x06000883 RID: 2179
		void BeforeRecordSerialize(int offset, short recordId, EscherRecord record);

		// Token: 0x06000884 RID: 2180
		void AfterRecordSerialize(int offset, short recordId, int size, EscherRecord record);
	}
}

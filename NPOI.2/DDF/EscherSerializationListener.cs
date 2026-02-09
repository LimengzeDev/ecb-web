using System;

namespace NPOI.DDF
{
	// Token: 0x02000053 RID: 83
	public interface EscherSerializationListener
	{
		// Token: 0x060002A0 RID: 672
		void BeforeRecordSerialize(int offset, short recordId, EscherRecord record);

		// Token: 0x060002A1 RID: 673
		void AfterRecordSerialize(int offset, short recordId, int size, EscherRecord record);
	}
}

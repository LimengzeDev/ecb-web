using System;

namespace NPOI.DDF
{
	// Token: 0x0200013C RID: 316
	public class NullEscherSerializationListener : EscherSerializationListener
	{
		// Token: 0x060008C0 RID: 2240 RVA: 0x00023930 File Offset: 0x00021B30
		public void BeforeRecordSerialize(int offset, short recordId, EscherRecord record)
		{
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x00023932 File Offset: 0x00021B32
		public void AfterRecordSerialize(int offset, short recordId, int size, EscherRecord record)
		{
		}
	}
}

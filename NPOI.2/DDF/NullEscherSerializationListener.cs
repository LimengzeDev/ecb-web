using System;

namespace NPOI.DDF
{
	// Token: 0x020003D8 RID: 984
	public class NullEscherSerializationListener : EscherSerializationListener
	{
		// Token: 0x060023AD RID: 9133 RVA: 0x00068E14 File Offset: 0x00067014
		public void BeforeRecordSerialize(int offset, short recordId, EscherRecord record)
		{
		}

		// Token: 0x060023AE RID: 9134 RVA: 0x00068E16 File Offset: 0x00067016
		public void AfterRecordSerialize(int offset, short recordId, int size, EscherRecord record)
		{
		}
	}
}

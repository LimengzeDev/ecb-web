using System;
using System.Collections.Generic;
using NPOI.DDF;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000254 RID: 596
	internal class SerializationListener : EscherSerializationListener
	{
		// Token: 0x06001590 RID: 5520 RVA: 0x0004DD4C File Offset: 0x0004BF4C
		public SerializationListener(IList<int> spEndingOffsets, IList<EscherRecord> records, EscherRecord e)
		{
			this.spEndingOffsets = spEndingOffsets;
			this.records = records;
			this.record = e;
		}

		// Token: 0x06001591 RID: 5521 RVA: 0x0004DD69 File Offset: 0x0004BF69
		void EscherSerializationListener.BeforeRecordSerialize(int offset, short recordId, EscherRecord record)
		{
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x0004DD6B File Offset: 0x0004BF6B
		void EscherSerializationListener.AfterRecordSerialize(int offset, short recordId, int size, EscherRecord record)
		{
			if (recordId == -4079 || recordId == -4083)
			{
				this.spEndingOffsets.Add(offset);
				this.records.Add(record);
			}
		}

		// Token: 0x04000BF7 RID: 3063
		private IList<int> spEndingOffsets;

		// Token: 0x04000BF8 RID: 3064
		private IList<EscherRecord> records;

		// Token: 0x04000BF9 RID: 3065
		private EscherRecord record;
	}
}

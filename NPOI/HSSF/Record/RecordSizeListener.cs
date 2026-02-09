using System;
using System.Collections.Generic;
using NPOI.DDF;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000255 RID: 597
	internal class RecordSizeListener : EscherSerializationListener
	{
		// Token: 0x06001593 RID: 5523 RVA: 0x0004DD96 File Offset: 0x0004BF96
		public RecordSizeListener(IList<int> spEndingOffsets, EscherRecord e)
		{
			this.spEndingOffsets = spEndingOffsets;
			this.record = e;
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x0004DDAC File Offset: 0x0004BFAC
		void EscherSerializationListener.BeforeRecordSerialize(int offset, short recordId, EscherRecord record)
		{
		}

		// Token: 0x06001595 RID: 5525 RVA: 0x0004DDAE File Offset: 0x0004BFAE
		void EscherSerializationListener.AfterRecordSerialize(int offset, short recordId, int size, EscherRecord record)
		{
			if (recordId == -4079 || recordId == -4083)
			{
				this.spEndingOffsets.Add(offset);
			}
		}

		// Token: 0x04000BFA RID: 3066
		private IList<int> spEndingOffsets;

		// Token: 0x04000BFB RID: 3067
		private EscherRecord record;
	}
}

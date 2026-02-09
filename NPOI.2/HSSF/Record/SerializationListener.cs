using System;
using System.Collections;
using NPOI.DDF;

namespace NPOI.HSSF.Record
{
	// Token: 0x020003F9 RID: 1017
	internal class SerializationListener : EscherSerializationListener
	{
		// Token: 0x0600248A RID: 9354 RVA: 0x0006D9EB File Offset: 0x0006BBEB
		public SerializationListener(ref IList spEndingOffsets, ref IList shapes)
		{
			this.spEndingOffsets = spEndingOffsets;
			this.shapes = shapes;
		}

		// Token: 0x0600248B RID: 9355 RVA: 0x0006DA03 File Offset: 0x0006BC03
		void EscherSerializationListener.BeforeRecordSerialize(int Offset, short recordId, EscherRecord record)
		{
		}

		// Token: 0x0600248C RID: 9356 RVA: 0x0006DA05 File Offset: 0x0006BC05
		void EscherSerializationListener.AfterRecordSerialize(int Offset, short recordId, int size, EscherRecord record)
		{
			if (recordId == -4079 || recordId == EscherTextboxRecord.RECORD_ID)
			{
				this.spEndingOffsets.Add(Offset);
				this.shapes.Add(record);
			}
		}

		// Token: 0x04001154 RID: 4436
		private IList spEndingOffsets;

		// Token: 0x04001155 RID: 4437
		private IList shapes;
	}
}

using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Cont
{
	// Token: 0x02000238 RID: 568
	public abstract class ContinuableRecord : Record
	{
		// Token: 0x06001471 RID: 5233
		protected abstract void Serialize(ContinuableRecordOutput out1);

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06001472 RID: 5234 RVA: 0x0004B69C File Offset: 0x0004989C
		public override int RecordSize
		{
			get
			{
				ContinuableRecordOutput continuableRecordOutput = ContinuableRecordOutput.CreateForCountingOnly();
				this.Serialize(continuableRecordOutput);
				continuableRecordOutput.Terminate();
				return continuableRecordOutput.TotalSize;
			}
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x0004B6C4 File Offset: 0x000498C4
		public override int Serialize(int offset, byte[] data)
		{
			ILittleEndianOutput @out = new LittleEndianByteArrayOutputStream(data, offset);
			ContinuableRecordOutput continuableRecordOutput = new ContinuableRecordOutput(@out, (int)this.Sid);
			this.Serialize(continuableRecordOutput);
			continuableRecordOutput.Terminate();
			return continuableRecordOutput.TotalSize;
		}
	}
}

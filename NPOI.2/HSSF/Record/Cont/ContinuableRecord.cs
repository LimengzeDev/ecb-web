using System;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Cont
{
	// Token: 0x0200030B RID: 779
	public abstract class ContinuableRecord : Record
	{
		// Token: 0x06001CB2 RID: 7346
		protected abstract void Serialize(ContinuableRecordOutput out1);

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x06001CB3 RID: 7347 RVA: 0x00051ED4 File Offset: 0x000500D4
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

		// Token: 0x06001CB4 RID: 7348 RVA: 0x00051EFC File Offset: 0x000500FC
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndianOutput @out = new LittleEndianByteArrayOutputStream(data, offset);
			ContinuableRecordOutput continuableRecordOutput = new ContinuableRecordOutput(@out, (int)this.Sid);
			this.Serialize(continuableRecordOutput);
			continuableRecordOutput.Terminate();
			return continuableRecordOutput.TotalSize;
		}
	}
}

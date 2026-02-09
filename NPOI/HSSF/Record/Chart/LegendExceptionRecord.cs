using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200005E RID: 94
	public class LegendExceptionRecord : RowDataRecord
	{
		// Token: 0x06000209 RID: 521 RVA: 0x00009D79 File Offset: 0x00007F79
		public LegendExceptionRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600020A RID: 522 RVA: 0x00009D82 File Offset: 0x00007F82
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00009D8A File Offset: 0x00007F8A
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600020C RID: 524 RVA: 0x00009D93 File Offset: 0x00007F93
		public override short Sid
		{
			get
			{
				return 4163;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600020D RID: 525 RVA: 0x00009D9A File Offset: 0x00007F9A
		// (set) Token: 0x0600020E RID: 526 RVA: 0x00009DA1 File Offset: 0x00007FA1
		public short LegendEntry
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0400018B RID: 395
		public const short sid = 4163;
	}
}

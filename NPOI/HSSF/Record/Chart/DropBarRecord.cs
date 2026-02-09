using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000056 RID: 86
	public class DropBarRecord : RowDataRecord
	{
		// Token: 0x060001CC RID: 460 RVA: 0x00009631 File Offset: 0x00007831
		public DropBarRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001CD RID: 461 RVA: 0x0000963A File Offset: 0x0000783A
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00009642 File Offset: 0x00007842
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001CF RID: 463 RVA: 0x0000964B File Offset: 0x0000784B
		public override short Sid
		{
			get
			{
				return 4157;
			}
		}

		// Token: 0x04000178 RID: 376
		public const short sid = 4157;
	}
}

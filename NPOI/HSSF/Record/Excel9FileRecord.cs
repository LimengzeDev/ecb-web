using System;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000258 RID: 600
	public class Excel9FileRecord : StandardRecord
	{
		// Token: 0x060015B6 RID: 5558 RVA: 0x0004EAC1 File Offset: 0x0004CCC1
		public Excel9FileRecord()
		{
		}

		// Token: 0x060015B7 RID: 5559 RVA: 0x0004EAC9 File Offset: 0x0004CCC9
		public Excel9FileRecord(RecordInputStream in1)
		{
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x060015B8 RID: 5560 RVA: 0x0004EAD1 File Offset: 0x0004CCD1
		public override short Sid
		{
			get
			{
				return 448;
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x060015B9 RID: 5561 RVA: 0x0004EAD8 File Offset: 0x0004CCD8
		protected override int DataSize
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060015BA RID: 5562 RVA: 0x0004EADB File Offset: 0x0004CCDB
		public override void Serialize(ILittleEndianOutput out1)
		{
		}

		// Token: 0x04000CD0 RID: 3280
		public const short sid = 448;
	}
}

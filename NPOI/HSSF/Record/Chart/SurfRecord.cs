using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200006C RID: 108
	public class SurfRecord : RowDataRecord
	{
		// Token: 0x06000269 RID: 617 RVA: 0x0000A660 File Offset: 0x00008860
		public SurfRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600026A RID: 618 RVA: 0x0000A669 File Offset: 0x00008869
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000A671 File Offset: 0x00008871
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0000A67A File Offset: 0x0000887A
		public override short Sid
		{
			get
			{
				return 4159;
			}
		}

		// Token: 0x040001AB RID: 427
		public const short sid = 4159;
	}
}

using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200005C RID: 92
	public class GelFrameRecord : RowDataRecord
	{
		// Token: 0x060001FC RID: 508 RVA: 0x00009C6E File Offset: 0x00007E6E
		public GelFrameRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060001FD RID: 509 RVA: 0x00009C77 File Offset: 0x00007E77
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00009C7F File Offset: 0x00007E7F
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060001FF RID: 511 RVA: 0x00009C88 File Offset: 0x00007E88
		public override short Sid
		{
			get
			{
				return 4198;
			}
		}

		// Token: 0x04000188 RID: 392
		public const short sid = 4198;
	}
}

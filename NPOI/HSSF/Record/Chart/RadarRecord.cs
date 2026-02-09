using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000061 RID: 97
	public class RadarRecord : RowDataRecord
	{
		// Token: 0x06000217 RID: 535 RVA: 0x00009DEA File Offset: 0x00007FEA
		public RadarRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000218 RID: 536 RVA: 0x00009DF3 File Offset: 0x00007FF3
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00009DFB File Offset: 0x00007FFB
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600021A RID: 538 RVA: 0x00009E04 File Offset: 0x00008004
		public override short Sid
		{
			get
			{
				return 4158;
			}
		}

		// Token: 0x0400018E RID: 398
		public const short sid = 4158;
	}
}

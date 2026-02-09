using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020000E9 RID: 233
	public class CrtMlFrtRecord : RowDataRecord
	{
		// Token: 0x060005BC RID: 1468 RVA: 0x00014F6B File Offset: 0x0001316B
		public CrtMlFrtRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x00014F74 File Offset: 0x00013174
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00014F7C File Offset: 0x0001317C
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x00014F85 File Offset: 0x00013185
		public override short Sid
		{
			get
			{
				return 2206;
			}
		}

		// Token: 0x040003FC RID: 1020
		public const short sid = 2206;
	}
}

using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000060 RID: 96
	public class RadarAreaRecord : RowDataRecord
	{
		// Token: 0x06000213 RID: 531 RVA: 0x00009DC9 File Offset: 0x00007FC9
		public RadarAreaRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000214 RID: 532 RVA: 0x00009DD2 File Offset: 0x00007FD2
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00009DDA File Offset: 0x00007FDA
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000216 RID: 534 RVA: 0x00009DE3 File Offset: 0x00007FE3
		public override short Sid
		{
			get
			{
				return 4160;
			}
		}

		// Token: 0x0400018D RID: 397
		public const short sid = 4160;
	}
}

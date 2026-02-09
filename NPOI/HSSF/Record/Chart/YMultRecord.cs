using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200006E RID: 110
	public class YMultRecord : RowDataRecord
	{
		// Token: 0x06000271 RID: 625 RVA: 0x0000A6A2 File Offset: 0x000088A2
		public YMultRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0000A6AB File Offset: 0x000088AB
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000A6B3 File Offset: 0x000088B3
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0000A6BC File Offset: 0x000088BC
		public override short Sid
		{
			get
			{
				return 2135;
			}
		}

		// Token: 0x040001AD RID: 429
		public const short sid = 2135;
	}
}

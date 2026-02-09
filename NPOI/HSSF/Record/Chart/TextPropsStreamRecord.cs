using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200006D RID: 109
	public class TextPropsStreamRecord : RowDataRecord
	{
		// Token: 0x0600026D RID: 621 RVA: 0x0000A681 File Offset: 0x00008881
		public TextPropsStreamRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0000A68A File Offset: 0x0000888A
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000A692 File Offset: 0x00008892
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0000A69B File Offset: 0x0000889B
		public override short Sid
		{
			get
			{
				return 2213;
			}
		}

		// Token: 0x040001AC RID: 428
		public const short sid = 2213;
	}
}

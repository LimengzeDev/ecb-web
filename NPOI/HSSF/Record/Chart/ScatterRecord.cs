using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000063 RID: 99
	public class ScatterRecord : RowDataRecord
	{
		// Token: 0x0600021F RID: 543 RVA: 0x00009E2C File Offset: 0x0000802C
		public ScatterRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000220 RID: 544 RVA: 0x00009E35 File Offset: 0x00008035
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00009E3D File Offset: 0x0000803D
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000222 RID: 546 RVA: 0x00009E46 File Offset: 0x00008046
		public override short Sid
		{
			get
			{
				return 4123;
			}
		}

		// Token: 0x04000190 RID: 400
		public const short sid = 4123;
	}
}

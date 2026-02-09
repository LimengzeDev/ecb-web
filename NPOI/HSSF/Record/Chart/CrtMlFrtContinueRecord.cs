using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000051 RID: 81
	public class CrtMlFrtContinueRecord : RowDataRecord
	{
		// Token: 0x060001B6 RID: 438 RVA: 0x000093FA File Offset: 0x000075FA
		public CrtMlFrtContinueRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x00009403 File Offset: 0x00007603
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000940B File Offset: 0x0000760B
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x00009414 File Offset: 0x00007614
		public override short Sid
		{
			get
			{
				return 2207;
			}
		}

		// Token: 0x0400016B RID: 363
		public const short sid = 2207;
	}
}

using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000058 RID: 88
	public class Fbi2Record : RowDataRecord
	{
		// Token: 0x060001DA RID: 474 RVA: 0x00009833 File Offset: 0x00007A33
		public Fbi2Record(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001DB RID: 475 RVA: 0x0000983C File Offset: 0x00007A3C
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00009844 File Offset: 0x00007A44
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0000984D File Offset: 0x00007A4D
		public override short Sid
		{
			get
			{
				return 4200;
			}
		}

		// Token: 0x0400017E RID: 382
		public const short sid = 4200;
	}
}

using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000050 RID: 80
	public class CrtLineRecord : RowDataRecord
	{
		// Token: 0x060001B2 RID: 434 RVA: 0x000093D9 File Offset: 0x000075D9
		public CrtLineRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x000093E2 File Offset: 0x000075E2
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x000093EA File Offset: 0x000075EA
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x000093F3 File Offset: 0x000075F3
		public override short Sid
		{
			get
			{
				return 4124;
			}
		}

		// Token: 0x0400016A RID: 362
		public const short sid = 4124;
	}
}

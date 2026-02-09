using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200005B RID: 91
	public class FrtFontListRecord : RowDataRecord
	{
		// Token: 0x060001F8 RID: 504 RVA: 0x00009C4D File Offset: 0x00007E4D
		public FrtFontListRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x00009C56 File Offset: 0x00007E56
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00009C5E File Offset: 0x00007E5E
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060001FB RID: 507 RVA: 0x00009C67 File Offset: 0x00007E67
		public override short Sid
		{
			get
			{
				return 2138;
			}
		}

		// Token: 0x04000187 RID: 391
		public const short sid = 2138;
	}
}

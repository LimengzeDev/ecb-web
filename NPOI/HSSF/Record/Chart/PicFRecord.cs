using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200005F RID: 95
	public class PicFRecord : RowDataRecord
	{
		// Token: 0x0600020F RID: 527 RVA: 0x00009DA8 File Offset: 0x00007FA8
		public PicFRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000210 RID: 528 RVA: 0x00009DB1 File Offset: 0x00007FB1
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00009DB9 File Offset: 0x00007FB9
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000212 RID: 530 RVA: 0x00009DC2 File Offset: 0x00007FC2
		public override short Sid
		{
			get
			{
				return 4156;
			}
		}

		// Token: 0x0400018C RID: 396
		public const short sid = 4156;
	}
}

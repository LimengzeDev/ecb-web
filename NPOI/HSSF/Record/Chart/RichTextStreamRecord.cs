using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000062 RID: 98
	public class RichTextStreamRecord : RowDataRecord
	{
		// Token: 0x0600021B RID: 539 RVA: 0x00009E0B File Offset: 0x0000800B
		public RichTextStreamRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600021C RID: 540 RVA: 0x00009E14 File Offset: 0x00008014
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00009E1C File Offset: 0x0000801C
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600021E RID: 542 RVA: 0x00009E25 File Offset: 0x00008025
		public override short Sid
		{
			get
			{
				return 2214;
			}
		}

		// Token: 0x0400018F RID: 399
		public const short sid = 2214;
	}
}

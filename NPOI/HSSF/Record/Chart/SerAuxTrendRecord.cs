using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000065 RID: 101
	public class SerAuxTrendRecord : RowDataRecord
	{
		// Token: 0x06000227 RID: 551 RVA: 0x00009E6E File Offset: 0x0000806E
		public SerAuxTrendRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000228 RID: 552 RVA: 0x00009E77 File Offset: 0x00008077
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00009E7F File Offset: 0x0000807F
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600022A RID: 554 RVA: 0x00009E88 File Offset: 0x00008088
		public override short Sid
		{
			get
			{
				return 4171;
			}
		}

		// Token: 0x04000192 RID: 402
		public const short sid = 4171;
	}
}

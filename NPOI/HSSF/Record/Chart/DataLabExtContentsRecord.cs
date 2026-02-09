using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000052 RID: 82
	public class DataLabExtContentsRecord : RowDataRecord
	{
		// Token: 0x060001BA RID: 442 RVA: 0x0000941B File Offset: 0x0000761B
		public DataLabExtContentsRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00009424 File Offset: 0x00007624
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000942C File Offset: 0x0000762C
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001BD RID: 445 RVA: 0x00009435 File Offset: 0x00007635
		public override short Sid
		{
			get
			{
				return 2155;
			}
		}

		// Token: 0x0400016C RID: 364
		public const short sid = 2155;
	}
}

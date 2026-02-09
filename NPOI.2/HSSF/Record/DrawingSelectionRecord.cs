using System;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000096 RID: 150
	public class DrawingSelectionRecord : AbstractEscherHolderRecord
	{
		// Token: 0x0600046D RID: 1133 RVA: 0x0000B251 File Offset: 0x00009451
		public DrawingSelectionRecord()
		{
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0000B259 File Offset: 0x00009459
		public DrawingSelectionRecord(RecordInputStream in1) : base(in1)
		{
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x0000B262 File Offset: 0x00009462
		protected override string RecordName
		{
			get
			{
				return "MSODRAWINGSELECTION";
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x0000B269 File Offset: 0x00009469
		public override short Sid
		{
			get
			{
				return 237;
			}
		}

		// Token: 0x040001FB RID: 507
		public const short sid = 237;
	}
}

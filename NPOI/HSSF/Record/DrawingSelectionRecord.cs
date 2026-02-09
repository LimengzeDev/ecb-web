using System;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200024F RID: 591
	public class DrawingSelectionRecord : AbstractEscherHolderRecord
	{
		// Token: 0x06001545 RID: 5445 RVA: 0x0004D33E File Offset: 0x0004B53E
		public DrawingSelectionRecord()
		{
		}

		// Token: 0x06001546 RID: 5446 RVA: 0x0004D346 File Offset: 0x0004B546
		public DrawingSelectionRecord(RecordInputStream in1) : base(in1)
		{
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06001547 RID: 5447 RVA: 0x0004D34F File Offset: 0x0004B54F
		protected override string RecordName
		{
			get
			{
				return "MSODRAWINGSELECTION";
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06001548 RID: 5448 RVA: 0x0004D356 File Offset: 0x0004B556
		public override short Sid
		{
			get
			{
				return 237;
			}
		}

		// Token: 0x04000BD2 RID: 3026
		public const short sid = 237;
	}
}

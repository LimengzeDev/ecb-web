using System;
using System.Collections.Generic;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002CB RID: 715
	public class VerticalPageBreakRecord : PageBreakRecord
	{
		// Token: 0x06001B3B RID: 6971 RVA: 0x0005FED0 File Offset: 0x0005E0D0
		public VerticalPageBreakRecord()
		{
		}

		// Token: 0x06001B3C RID: 6972 RVA: 0x0005FED8 File Offset: 0x0005E0D8
		public VerticalPageBreakRecord(RecordInputStream in1) : base(in1)
		{
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06001B3D RID: 6973 RVA: 0x0005FEE1 File Offset: 0x0005E0E1
		public override short Sid
		{
			get
			{
				return 26;
			}
		}

		// Token: 0x06001B3E RID: 6974 RVA: 0x0005FEE8 File Offset: 0x0005E0E8
		public override object Clone()
		{
			PageBreakRecord pageBreakRecord = new VerticalPageBreakRecord();
			IEnumerator<PageBreakRecord.Break> breaksEnumerator = base.GetBreaksEnumerator();
			while (breaksEnumerator.MoveNext())
			{
				PageBreakRecord.Break @break = breaksEnumerator.Current;
				pageBreakRecord.AddBreak(@break.main, @break.subFrom, @break.subTo);
			}
			return pageBreakRecord;
		}

		// Token: 0x04000FCD RID: 4045
		public new const short sid = 26;
	}
}

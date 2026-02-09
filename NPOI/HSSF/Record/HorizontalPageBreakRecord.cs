using System;
using System.Collections.Generic;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000271 RID: 625
	public class HorizontalPageBreakRecord : PageBreakRecord
	{
		// Token: 0x06001743 RID: 5955 RVA: 0x00052B48 File Offset: 0x00050D48
		public HorizontalPageBreakRecord()
		{
		}

		// Token: 0x06001744 RID: 5956 RVA: 0x00052B50 File Offset: 0x00050D50
		public HorizontalPageBreakRecord(RecordInputStream in1) : base(in1)
		{
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06001745 RID: 5957 RVA: 0x00052B59 File Offset: 0x00050D59
		public override short Sid
		{
			get
			{
				return 27;
			}
		}

		// Token: 0x06001746 RID: 5958 RVA: 0x00052B60 File Offset: 0x00050D60
		public override object Clone()
		{
			PageBreakRecord pageBreakRecord = new HorizontalPageBreakRecord();
			IEnumerator<PageBreakRecord.Break> breaksEnumerator = base.GetBreaksEnumerator();
			while (breaksEnumerator.MoveNext())
			{
				PageBreakRecord.Break @break = breaksEnumerator.Current;
				pageBreakRecord.AddBreak(@break.main, @break.subFrom, @break.subTo);
			}
			return pageBreakRecord;
		}

		// Token: 0x04000DA4 RID: 3492
		public new const short sid = 27;
	}
}

using System;
using System.Collections;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200029C RID: 668
	public class HorizontalPageBreakRecord : PageBreakRecord
	{
		// Token: 0x06001803 RID: 6147 RVA: 0x00043586 File Offset: 0x00041786
		public HorizontalPageBreakRecord()
		{
		}

		// Token: 0x06001804 RID: 6148 RVA: 0x0004358E File Offset: 0x0004178E
		public HorizontalPageBreakRecord(RecordInputStream in1) : base(in1)
		{
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06001805 RID: 6149 RVA: 0x00043597 File Offset: 0x00041797
		public override short Sid
		{
			get
			{
				return 27;
			}
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x0004359C File Offset: 0x0004179C
		public override object Clone()
		{
			PageBreakRecord pageBreakRecord = new HorizontalPageBreakRecord();
			IEnumerator breaksEnumerator = base.GetBreaksEnumerator();
			while (breaksEnumerator.MoveNext())
			{
				object obj = breaksEnumerator.Current;
				PageBreakRecord.Break @break = (PageBreakRecord.Break)obj;
				pageBreakRecord.AddBreak(@break.main, @break.subFrom, @break.subTo);
			}
			return pageBreakRecord;
		}

		// Token: 0x04000B73 RID: 2931
		public new const short sid = 27;
	}
}

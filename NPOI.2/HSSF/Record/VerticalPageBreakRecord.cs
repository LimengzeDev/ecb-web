using System;
using System.Collections;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000207 RID: 519
	public class VerticalPageBreakRecord : PageBreakRecord
	{
		// Token: 0x060012B0 RID: 4784 RVA: 0x000306B6 File Offset: 0x0002E8B6
		public VerticalPageBreakRecord()
		{
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x000306BE File Offset: 0x0002E8BE
		public VerticalPageBreakRecord(RecordInputStream in1) : base(in1)
		{
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x060012B2 RID: 4786 RVA: 0x000306C7 File Offset: 0x0002E8C7
		public override short Sid
		{
			get
			{
				return 26;
			}
		}

		// Token: 0x060012B3 RID: 4787 RVA: 0x000306CC File Offset: 0x0002E8CC
		public override object Clone()
		{
			PageBreakRecord pageBreakRecord = new VerticalPageBreakRecord();
			IEnumerator breaksEnumerator = base.GetBreaksEnumerator();
			while (breaksEnumerator.MoveNext())
			{
				object obj = breaksEnumerator.Current;
				PageBreakRecord.Break @break = (PageBreakRecord.Break)obj;
				pageBreakRecord.AddBreak(@break.main, @break.subFrom, @break.subTo);
			}
			return pageBreakRecord;
		}

		// Token: 0x04000856 RID: 2134
		public new const short sid = 26;
	}
}

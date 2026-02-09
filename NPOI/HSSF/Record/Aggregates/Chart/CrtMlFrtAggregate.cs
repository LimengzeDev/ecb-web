using System;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x0200002F RID: 47
	public class CrtMlFrtAggregate : ChartRecordAggregate
	{
		// Token: 0x060000E3 RID: 227 RVA: 0x0000648C File Offset: 0x0000468C
		public CrtMlFrtAggregate(RecordStream rs, ChartRecordAggregate container) : base("CRTMLFRT", container)
		{
			this.crtmlFrt = (CrtMlFrtRecord)rs.GetNext();
			if (rs.PeekNextChartSid() == 2207)
			{
				while (rs.PeekNextChartSid() == 2207)
				{
					this.continues.Add((CrtMlFrtContinueRecord)rs.GetNext());
				}
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000064F4 File Offset: 0x000046F4
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			base.WriteStartBlock(rv);
			rv.VisitRecord(this.crtmlFrt);
			foreach (CrtMlFrtContinueRecord r in this.continues)
			{
				rv.VisitRecord(r);
			}
		}

		// Token: 0x040000CC RID: 204
		private CrtMlFrtRecord crtmlFrt;

		// Token: 0x040000CD RID: 205
		private List<CrtMlFrtContinueRecord> continues = new List<CrtMlFrtContinueRecord>();
	}
}

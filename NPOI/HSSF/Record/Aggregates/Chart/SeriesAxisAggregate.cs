using System;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x02000039 RID: 57
	public class SeriesAxisAggregate : ChartRecordAggregate
	{
		// Token: 0x060000FA RID: 250 RVA: 0x00006F78 File Offset: 0x00005178
		public SeriesAxisAggregate(RecordStream rs, ChartRecordAggregate container) : base("SERIESAXIS", container)
		{
			this.axis = (AxisRecord)rs.GetNext();
			rs.GetNext();
			if (rs.PeekNextChartSid() == 4128)
			{
				this.catSerRange = (CatSerRangeRecord)rs.GetNext();
			}
			this.axs = new AXSAggregate(rs, this);
			if (rs.PeekNextChartSid() == 2206)
			{
				this.crtmlfrt = new CrtMlFrtAggregate(rs, this);
			}
			rs.GetNext();
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00006FF8 File Offset: 0x000051F8
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			rv.VisitRecord(this.axis);
			rv.VisitRecord(BeginRecord.instance);
			if (this.catSerRange != null)
			{
				rv.VisitRecord(this.catSerRange);
			}
			this.axs.VisitContainedRecords(rv);
			if (this.crtmlfrt != null)
			{
				this.crtmlfrt.VisitContainedRecords(rv);
			}
			base.WriteEndBlock(rv);
			rv.VisitRecord(EndRecord.instance);
		}

		// Token: 0x040000F9 RID: 249
		private AxisRecord axis;

		// Token: 0x040000FA RID: 250
		private CatSerRangeRecord catSerRange;

		// Token: 0x040000FB RID: 251
		private AXSAggregate axs;

		// Token: 0x040000FC RID: 252
		private CrtMlFrtAggregate crtmlfrt;
	}
}

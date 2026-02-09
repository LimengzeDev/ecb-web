using System;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x0200003D RID: 61
	public class ShapePropsAggregate : ChartRecordAggregate
	{
		// Token: 0x06000105 RID: 261 RVA: 0x0000756C File Offset: 0x0000576C
		public ShapePropsAggregate(RecordStream rs, ChartRecordAggregate container) : base("SHAPEPROPS", container)
		{
			this.shapProps = (ShapePropsStreamRecord)rs.GetNext();
			if (rs.PeekNextChartSid() == 2207)
			{
				while (rs.PeekNextChartSid() == 2207)
				{
					this.continues.Add((ContinueFrt12Record)rs.GetNext());
				}
			}
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000075D4 File Offset: 0x000057D4
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			base.WriteStartBlock(rv);
			rv.VisitRecord(this.shapProps);
			foreach (ContinueFrt12Record r in this.continues)
			{
				rv.VisitRecord(r);
			}
		}

		// Token: 0x0400010B RID: 267
		private ShapePropsStreamRecord shapProps;

		// Token: 0x0400010C RID: 268
		private List<ContinueFrt12Record> continues = new List<ContinueFrt12Record>();
	}
}

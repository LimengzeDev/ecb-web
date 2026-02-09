using System;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x02000032 RID: 50
	public class DropBarAggregate : ChartRecordAggregate
	{
		// Token: 0x060000EA RID: 234 RVA: 0x000066C0 File Offset: 0x000048C0
		public DropBarAggregate(RecordStream rs, ChartRecordAggregate container) : base("DROPBAR", container)
		{
			this.dropBar = (DropBarRecord)rs.GetNext();
			rs.GetNext();
			this.lineFormat = (LineFormatRecord)rs.GetNext();
			this.areaFormat = (AreaFormatRecord)rs.GetNext();
			if (rs.PeekNextChartSid() == 4198)
			{
				this.gelFrame = new GelFrameAggregate(rs, this);
			}
			if (rs.PeekNextChartSid() == 2212)
			{
				this.shapProps = new ShapePropsAggregate(rs, this);
			}
			rs.GetNext();
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00006750 File Offset: 0x00004950
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			rv.VisitRecord(this.dropBar);
			rv.VisitRecord(BeginRecord.instance);
			rv.VisitRecord(this.lineFormat);
			rv.VisitRecord(this.areaFormat);
			if (this.gelFrame != null)
			{
				this.gelFrame.VisitContainedRecords(rv);
			}
			if (this.shapProps != null)
			{
				this.shapProps.VisitContainedRecords(rv);
			}
			base.WriteEndBlock(rv);
			rv.VisitRecord(EndRecord.instance);
		}

		// Token: 0x040000D5 RID: 213
		private DropBarRecord dropBar;

		// Token: 0x040000D6 RID: 214
		private LineFormatRecord lineFormat;

		// Token: 0x040000D7 RID: 215
		private AreaFormatRecord areaFormat;

		// Token: 0x040000D8 RID: 216
		private GelFrameAggregate gelFrame;

		// Token: 0x040000D9 RID: 217
		private ShapePropsAggregate shapProps;
	}
}

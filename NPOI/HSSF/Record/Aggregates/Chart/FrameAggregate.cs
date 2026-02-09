using System;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x02000035 RID: 53
	public class FrameAggregate : ChartRecordAggregate
	{
		// Token: 0x060000F1 RID: 241 RVA: 0x00006A3C File Offset: 0x00004C3C
		public FrameAggregate(RecordStream rs, ChartRecordAggregate container) : base("FRAME", container)
		{
			this.frame = (FrameRecord)rs.GetNext();
			rs.GetNext();
			this.lineFormat = (LineFormatRecord)rs.GetNext();
			this.areaFormat = (AreaFormatRecord)rs.GetNext();
			if (rs.PeekNextChartSid() == 4198)
			{
				this.gelFrame = new GelFrameAggregate(rs, this);
			}
			if (rs.PeekNextChartSid() == 2212)
			{
				this.shapeProps = new ShapePropsAggregate(rs, this);
			}
			rs.GetNext();
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00006ACC File Offset: 0x00004CCC
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			rv.VisitRecord(this.frame);
			rv.VisitRecord(BeginRecord.instance);
			rv.VisitRecord(this.lineFormat);
			rv.VisitRecord(this.areaFormat);
			if (this.gelFrame != null)
			{
				this.gelFrame.VisitContainedRecords(rv);
			}
			if (this.shapeProps != null)
			{
				this.shapeProps.VisitContainedRecords(rv);
			}
			base.WriteEndBlock(rv);
			rv.VisitRecord(EndRecord.instance);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00006B42 File Offset: 0x00004D42
		protected override bool ShoudWriteStartBlock()
		{
			return base.IsInStartObject && false;
		}

		// Token: 0x040000E3 RID: 227
		private FrameRecord frame;

		// Token: 0x040000E4 RID: 228
		private LineFormatRecord lineFormat;

		// Token: 0x040000E5 RID: 229
		private AreaFormatRecord areaFormat;

		// Token: 0x040000E6 RID: 230
		private GelFrameAggregate gelFrame;

		// Token: 0x040000E7 RID: 231
		private ShapePropsAggregate shapeProps;
	}
}

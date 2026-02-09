using System;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x02000038 RID: 56
	public class LDAggregate : ChartRecordAggregate
	{
		// Token: 0x060000F8 RID: 248 RVA: 0x00006E14 File Offset: 0x00005014
		public LDAggregate(RecordStream rs, ChartRecordAggregate container) : base("LD", container)
		{
			this.legend = (LegendRecord)rs.GetNext();
			rs.GetNext();
			this.pos = (PosRecord)rs.GetNext();
			this.attachedLabel = new AttachedLabelAggregate(rs, this);
			if (rs.PeekNextChartSid() == 4146)
			{
				this.frame = new FrameAggregate(rs, this);
			}
			if (rs.PeekNextChartSid() == 2205)
			{
				this.crtLayout = (CrtLayout12Record)rs.GetNext();
			}
			if (rs.PeekNextChartSid() == 2213)
			{
				this.textProps = new TextPropsAggregate(rs, this);
			}
			if (rs.PeekNextChartSid() == 2206)
			{
				this.crtMlFrt = new CrtMlFrtAggregate(rs, this);
			}
			rs.GetNext();
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00006ED8 File Offset: 0x000050D8
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			rv.VisitRecord(this.legend);
			rv.VisitRecord(BeginRecord.instance);
			rv.VisitRecord(this.pos);
			this.attachedLabel.VisitContainedRecords(rv);
			if (this.frame != null)
			{
				this.frame.VisitContainedRecords(rv);
			}
			if (this.crtLayout != null)
			{
				rv.VisitRecord(this.crtLayout);
			}
			if (this.textProps != null)
			{
				this.textProps.VisitContainedRecords(rv);
			}
			if (this.crtMlFrt != null)
			{
				this.crtMlFrt.VisitContainedRecords(rv);
			}
			base.WriteEndBlock(rv);
			rv.VisitRecord(EndRecord.instance);
		}

		// Token: 0x040000F2 RID: 242
		private LegendRecord legend;

		// Token: 0x040000F3 RID: 243
		private PosRecord pos;

		// Token: 0x040000F4 RID: 244
		private AttachedLabelAggregate attachedLabel;

		// Token: 0x040000F5 RID: 245
		private FrameAggregate frame;

		// Token: 0x040000F6 RID: 246
		private CrtLayout12Record crtLayout;

		// Token: 0x040000F7 RID: 247
		private TextPropsAggregate textProps;

		// Token: 0x040000F8 RID: 248
		private CrtMlFrtAggregate crtMlFrt;
	}
}

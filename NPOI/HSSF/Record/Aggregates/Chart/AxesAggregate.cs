using System;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x02000027 RID: 39
	public class AxesAggregate : ChartRecordAggregate
	{
		// Token: 0x060000D2 RID: 210 RVA: 0x00005274 File Offset: 0x00003474
		public AxesAggregate(RecordStream rs, ChartRecordAggregate container) : base("AXES", container)
		{
			if (rs.PeekNextChartSid() == 4125)
			{
				AxisRecord axis = (AxisRecord)rs.GetNext();
				rs.GetNext();
				int num = rs.PeekNextChartSid();
				if (num == 4128)
				{
					this.ivaxis = new IVAxisAggregate(rs, this, axis);
				}
				else
				{
					if (num != 4127)
					{
						throw new InvalidOperationException(string.Format("Invalid record sid=0x{0:X}. Shoud be CatSerRangeRecord or ValueRangeRecord", num));
					}
					this.dvaxis = new DVAxisAggregate(rs, this, axis);
				}
				this.dvaxisSecond = new DVAxisAggregate(rs, this, null);
				if (rs.PeekNextChartSid() == 4125)
				{
					this.seriesAxis = new SeriesAxisAggregate(rs, this);
				}
				while (rs.PeekNextChartSid() == 4133)
				{
					this.attachedLabelList.Add(new AttachedLabelAggregate(rs, this));
				}
				if (rs.PeekNextChartSid() == 4149)
				{
					this.plotArea = (PlotAreaRecord)rs.GetNext();
					if (rs.PeekNextChartSid() == 4146)
					{
						this.frame = new FrameAggregate(rs, this);
					}
				}
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000538C File Offset: 0x0000358C
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			if (this.ivaxis != null)
			{
				this.ivaxis.VisitContainedRecords(rv);
			}
			if (this.dvaxis != null)
			{
				this.dvaxis.VisitContainedRecords(rv);
			}
			this.dvaxisSecond.VisitContainedRecords(rv);
			if (this.seriesAxis != null)
			{
				this.seriesAxis.VisitContainedRecords(rv);
			}
			foreach (AttachedLabelAggregate attachedLabelAggregate in this.attachedLabelList)
			{
				attachedLabelAggregate.VisitContainedRecords(rv);
			}
			if (this.plotArea != null)
			{
				rv.VisitRecord(this.plotArea);
				if (this.frame != null)
				{
					this.frame.VisitContainedRecords(rv);
				}
			}
		}

		// Token: 0x04000087 RID: 135
		private IVAxisAggregate ivaxis;

		// Token: 0x04000088 RID: 136
		private DVAxisAggregate dvaxis;

		// Token: 0x04000089 RID: 137
		private DVAxisAggregate dvaxisSecond;

		// Token: 0x0400008A RID: 138
		private SeriesAxisAggregate seriesAxis;

		// Token: 0x0400008B RID: 139
		private List<AttachedLabelAggregate> attachedLabelList = new List<AttachedLabelAggregate>();

		// Token: 0x0400008C RID: 140
		private PlotAreaRecord plotArea;

		// Token: 0x0400008D RID: 141
		private FrameAggregate frame;
	}
}

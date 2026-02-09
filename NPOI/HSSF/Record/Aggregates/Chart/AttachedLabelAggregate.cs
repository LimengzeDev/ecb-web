using System;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x02000026 RID: 38
	public class AttachedLabelAggregate : ChartRecordAggregate
	{
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00004FCE File Offset: 0x000031CE
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00004FD6 File Offset: 0x000031D6
		public bool IsFirst
		{
			get
			{
				return this._isFirst;
			}
			set
			{
				this._isFirst = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00004FDF File Offset: 0x000031DF
		public ObjectLinkRecord ObjectLink
		{
			get
			{
				return this.objectLink;
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00004FE8 File Offset: 0x000031E8
		public AttachedLabelAggregate(RecordStream rs, ChartRecordAggregate container) : base("ATTACHEDLABEL", container)
		{
			ChartSheetAggregate container2 = base.GetContainer<ChartSheetAggregate>("CHARTSHEET");
			this._isFirst = (container2.AttachLabelCount == 0);
			container2.AttachLabelCount++;
			this.text = (TextRecord)rs.GetNext();
			rs.GetNext();
			this.pos = (PosRecord)rs.GetNext();
			if (rs.PeekNextChartSid() == 4134)
			{
				this.fontX = (FontXRecord)rs.GetNext();
			}
			if (rs.PeekNextChartSid() == 4176)
			{
				this.alRuns = (AlRunsRecord)rs.GetNext();
			}
			this.brai = (BRAIRecord)rs.GetNext();
			if (rs.PeekNextChartSid() == 4109)
			{
				this.seriesText = (SeriesTextRecord)rs.GetNext();
			}
			if (rs.PeekNextChartSid() == 4146)
			{
				this.frame = new FrameAggregate(rs, this);
			}
			if (rs.PeekNextChartSid() == 4135)
			{
				this.objectLink = (ObjectLinkRecord)rs.GetNext();
			}
			if (rs.PeekNextChartSid() == 2155)
			{
				this.dataLab = (DataLabExtContentsRecord)rs.GetNext();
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

		// Token: 0x060000D1 RID: 209 RVA: 0x00005170 File Offset: 0x00003370
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			rv.VisitRecord(this.text);
			rv.VisitRecord(BeginRecord.instance);
			rv.VisitRecord(this.pos);
			if (this.fontX != null)
			{
				rv.VisitRecord(this.fontX);
			}
			if (this.alRuns != null)
			{
				rv.VisitRecord(this.alRuns);
			}
			rv.VisitRecord(this.brai);
			if (this.seriesText != null)
			{
				rv.VisitRecord(this.seriesText);
			}
			if (this.frame != null)
			{
				this.frame.VisitContainedRecords(rv);
			}
			if (this.objectLink != null)
			{
				rv.VisitRecord(this.objectLink);
			}
			if (this.dataLab != null)
			{
				rv.VisitRecord(this.dataLab);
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

		// Token: 0x0400007A RID: 122
		private TextRecord text;

		// Token: 0x0400007B RID: 123
		private PosRecord pos;

		// Token: 0x0400007C RID: 124
		private FontXRecord fontX;

		// Token: 0x0400007D RID: 125
		private AlRunsRecord alRuns;

		// Token: 0x0400007E RID: 126
		private BRAIRecord brai;

		// Token: 0x0400007F RID: 127
		private SeriesTextRecord seriesText;

		// Token: 0x04000080 RID: 128
		private FrameAggregate frame;

		// Token: 0x04000081 RID: 129
		private ObjectLinkRecord objectLink;

		// Token: 0x04000082 RID: 130
		private DataLabExtContentsRecord dataLab;

		// Token: 0x04000083 RID: 131
		private CrtLayout12Record crtLayout;

		// Token: 0x04000084 RID: 132
		private TextPropsAggregate textProps;

		// Token: 0x04000085 RID: 133
		private CrtMlFrtAggregate crtMlFrt;

		// Token: 0x04000086 RID: 134
		private bool _isFirst;
	}
}

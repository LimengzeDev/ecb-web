using System;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x0200002A RID: 42
	public class AXSAggregate : ChartRecordAggregate
	{
		// Token: 0x060000D9 RID: 217 RVA: 0x00005650 File Offset: 0x00003850
		public AXSAggregate(RecordStream rs, ChartRecordAggregate container) : base("AXS", container)
		{
			if (rs.PeekNextChartSid() == 4174)
			{
				this.ifmt = (IFmtRecordRecord)rs.GetNext();
			}
			if (rs.PeekNextChartSid() == 4126)
			{
				this.tick = (TickRecord)rs.GetNext();
			}
			if (rs.PeekNextChartSid() == 4134)
			{
				this.fontx = (FontXRecord)rs.GetNext();
			}
			if (rs.PeekNextChartSid() == 4129)
			{
				while (rs.PeekNextChartSid() == 4129)
				{
					this.axisLines.Add((AxisLineRecord)rs.GetNext());
					this.lineFormats.Add((LineFormatRecord)rs.GetNext());
				}
			}
			if (rs.PeekNextChartSid() == 4106)
			{
				this.areaFormat = (AreaFormatRecord)rs.GetNext();
			}
			if (rs.PeekNextChartSid() == 4198)
			{
				this.gelFrame = new GelFrameAggregate(rs, this);
			}
			if (rs.PeekNextChartSid() == 2212)
			{
				while (rs.PeekNextChartSid() == 2212)
				{
					this.shapes.Add(new ShapePropsAggregate(rs, this));
				}
			}
			if (rs.PeekNextChartSid() == 2213)
			{
				this.textProps = (TextPropsStreamRecord)rs.GetNext();
				while (rs.PeekNextChartSid() == 2175)
				{
					this.continues.Add((ContinueFrt12Record)rs.GetNext());
				}
			}
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000057E0 File Offset: 0x000039E0
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			if (this.ifmt != null)
			{
				rv.VisitRecord(this.ifmt);
			}
			if (this.tick != null)
			{
				rv.VisitRecord(this.tick);
			}
			if (this.fontx != null)
			{
				rv.VisitRecord(this.fontx);
			}
			for (int i = 0; i < this.axisLines.Count; i++)
			{
				rv.VisitRecord(this.axisLines[i]);
				rv.VisitRecord(this.lineFormats[i]);
			}
			if (this.areaFormat != null)
			{
				rv.VisitRecord(this.areaFormat);
			}
			if (this.gelFrame != null)
			{
				this.gelFrame.VisitContainedRecords(rv);
			}
			foreach (ShapePropsAggregate shapePropsAggregate in this.shapes)
			{
				shapePropsAggregate.VisitContainedRecords(rv);
			}
			if (this.textProps != null)
			{
				rv.VisitRecord(this.textProps);
				foreach (ContinueFrt12Record r in this.continues)
				{
					rv.VisitRecord(r);
				}
			}
		}

		// Token: 0x04000096 RID: 150
		private IFmtRecordRecord ifmt;

		// Token: 0x04000097 RID: 151
		private TickRecord tick;

		// Token: 0x04000098 RID: 152
		private FontXRecord fontx;

		// Token: 0x04000099 RID: 153
		private List<AxisLineRecord> axisLines = new List<AxisLineRecord>();

		// Token: 0x0400009A RID: 154
		private List<LineFormatRecord> lineFormats = new List<LineFormatRecord>();

		// Token: 0x0400009B RID: 155
		private AreaFormatRecord areaFormat;

		// Token: 0x0400009C RID: 156
		private GelFrameAggregate gelFrame;

		// Token: 0x0400009D RID: 157
		private List<ShapePropsAggregate> shapes = new List<ShapePropsAggregate>();

		// Token: 0x0400009E RID: 158
		private TextPropsStreamRecord textProps;

		// Token: 0x0400009F RID: 159
		private List<ContinueFrt12Record> continues = new List<ContinueFrt12Record>();
	}
}

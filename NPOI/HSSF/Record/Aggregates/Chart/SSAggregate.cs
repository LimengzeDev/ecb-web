using System;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x0200003E RID: 62
	public class SSAggregate : ChartRecordAggregate
	{
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000107 RID: 263 RVA: 0x0000763C File Offset: 0x0000583C
		public DataFormatRecord DataFormat
		{
			get
			{
				return this.dataFormat;
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00007644 File Offset: 0x00005844
		public SSAggregate(RecordStream rs, ChartRecordAggregate container) : base("SS", container)
		{
			this.dataFormat = (DataFormatRecord)rs.GetNext();
			rs.GetNext();
			if (rs.PeekNextChartSid() == 4191)
			{
				this.chart3DBarShape = (Chart3DBarShapeRecord)rs.GetNext();
			}
			if (rs.PeekNextChartSid() == 4103)
			{
				this.lineFormat = (LineFormatRecord)rs.GetNext();
				this.areaFormat = (AreaFormatRecord)rs.GetNext();
				this.pieFormat = (PieFormatRecord)rs.GetNext();
			}
			if (rs.PeekNextChartSid() == 4189)
			{
				this.serFmt = (SerFmtRecord)rs.GetNext();
			}
			if (rs.PeekNextChartSid() == 4198)
			{
				this.gelFrame = new GelFrameAggregate(rs, this);
			}
			if (rs.PeekNextChartSid() == 4105)
			{
				this.markerFormat = (MarkerFormatRecord)rs.GetNext();
			}
			if (rs.PeekNextChartSid() == 4108)
			{
				this.attachedLabel = (AttachedLabelRecord)rs.GetNext();
			}
			if (rs.PeekNextChartSid() == 2212)
			{
				this.shapeProps1 = new ShapePropsAggregate(rs, this);
			}
			if (rs.PeekNextChartSid() == 2212)
			{
				this.shapeProps2 = new ShapePropsAggregate(rs, this);
			}
			if (rs.PeekNextChartSid() == 2206)
			{
				this.crtMlFrt = new CrtMlFrtAggregate(rs, this);
			}
			rs.GetNext();
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000779C File Offset: 0x0000599C
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			rv.VisitRecord(this.dataFormat);
			rv.VisitRecord(BeginRecord.instance);
			if (this.chart3DBarShape != null)
			{
				rv.VisitRecord(this.chart3DBarShape);
			}
			if (this.lineFormat != null)
			{
				rv.VisitRecord(this.lineFormat);
				rv.VisitRecord(this.areaFormat);
				rv.VisitRecord(this.pieFormat);
			}
			if (this.serFmt != null)
			{
				rv.VisitRecord(this.serFmt);
			}
			if (this.gelFrame != null)
			{
				this.gelFrame.VisitContainedRecords(rv);
			}
			if (this.markerFormat != null)
			{
				rv.VisitRecord(this.markerFormat);
			}
			if (this.attachedLabel != null)
			{
				rv.VisitRecord(this.attachedLabel);
			}
			if (this.shapeProps1 != null)
			{
				this.shapeProps1.VisitContainedRecords(rv);
			}
			if (this.shapeProps2 != null)
			{
				this.shapeProps2.VisitContainedRecords(rv);
			}
			if (this.crtMlFrt != null)
			{
				this.crtMlFrt.VisitContainedRecords(rv);
			}
			base.WriteEndBlock(rv);
			rv.VisitRecord(EndRecord.instance);
		}

		// Token: 0x0400010D RID: 269
		private DataFormatRecord dataFormat;

		// Token: 0x0400010E RID: 270
		private Chart3DBarShapeRecord chart3DBarShape;

		// Token: 0x0400010F RID: 271
		private LineFormatRecord lineFormat;

		// Token: 0x04000110 RID: 272
		private AreaFormatRecord areaFormat;

		// Token: 0x04000111 RID: 273
		private PieFormatRecord pieFormat;

		// Token: 0x04000112 RID: 274
		private SerFmtRecord serFmt;

		// Token: 0x04000113 RID: 275
		private GelFrameAggregate gelFrame;

		// Token: 0x04000114 RID: 276
		private MarkerFormatRecord markerFormat;

		// Token: 0x04000115 RID: 277
		private AttachedLabelRecord attachedLabel;

		// Token: 0x04000116 RID: 278
		private ShapePropsAggregate shapeProps1;

		// Token: 0x04000117 RID: 279
		private ShapePropsAggregate shapeProps2;

		// Token: 0x04000118 RID: 280
		private CrtMlFrtAggregate crtMlFrt;
	}
}

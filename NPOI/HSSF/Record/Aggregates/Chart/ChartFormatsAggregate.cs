using System;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x0200002B RID: 43
	public class ChartFormatsAggregate : ChartRecordAggregate
	{
		// Token: 0x060000DB RID: 219 RVA: 0x00005928 File Offset: 0x00003B28
		public ChartFormatsAggregate(RecordStream rs, ChartRecordAggregate container) : base("CHARTFOMATS", container)
		{
			this.chart = (ChartRecord)rs.GetNext();
			rs.GetNext();
			while (rs.PeekNextChartSid() == 2138)
			{
				this.fontList.Add(new FontListAggregate(rs, this));
			}
			this.scl = (SCLRecord)rs.GetNext();
			this.plotGrowth = (PlotGrowthRecord)rs.GetNext();
			if (rs.PeekNextChartSid() == 4146)
			{
				this.frame = new FrameAggregate(rs, this);
			}
			while (rs.PeekNextChartSid() == 4099)
			{
				this.seriesFormatList.Add(new SeriesFormatAggregate(rs, this));
			}
			while (rs.PeekNextChartSid() == 4102)
			{
				this.ssList.Add(new SSAggregate(rs, this));
			}
			this.shtProps = (ShtPropsRecord)rs.GetNext();
			while (rs.PeekNextChartSid() == 4132 || rs.PeekNextChartSid() == 2154)
			{
				this.dftTextList.Add(new DFTTextAggregate(rs, this));
			}
			this.axesUsed = (AxesUsedRecord)rs.GetNext();
			this.axisParent1 = new AxisParentAggregate(rs, this);
			if (rs.PeekNextChartSid() == 4161)
			{
				this.axisParent2 = new AxisParentAggregate(rs, this);
			}
			if (rs.PeekNextChartSid() == 2215)
			{
				this.crt12A = (CrtLayout12ARecord)rs.GetNext();
			}
			if (rs.PeekNextChartSid() == 4195)
			{
				this.dat = new DatAggregate(rs, container);
			}
			if (rs.PeekNextChartSid() == 4133)
			{
				while (rs.PeekNextChartSid() == 4133)
				{
					this.attachedLabelList.Add(new AttachedLabelAggregate(rs, this));
				}
			}
			if (rs.PeekNextChartSid() == 2206)
			{
				this.crtMlFrt = new CrtMlFrtAggregate(rs, container);
			}
			while (rs.PeekNextChartSid() == 2154 || rs.PeekNextChartSid() == 4133)
			{
				this.cfalList.Add(new ChartFormatsAggregate.ChartFormatsAttachedLabelAggregate(rs, this));
			}
			if (rs.PeekNextChartSid() == 2213)
			{
				this.textProps = new TextPropsAggregate(rs, container);
			}
			while (rs.PeekNextChartSid() == 2206)
			{
				this.mlfrtList.Add(new CrtMlFrtAggregate(rs, container));
			}
			rs.GetNext();
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00005BAC File Offset: 0x00003DAC
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			rv.VisitRecord(this.chart);
			rv.VisitRecord(BeginRecord.instance);
			foreach (FontListAggregate fontListAggregate in this.fontList)
			{
				fontListAggregate.VisitContainedRecords(rv);
			}
			rv.VisitRecord(this.scl);
			rv.VisitRecord(this.plotGrowth);
			if (this.frame != null)
			{
				this.frame.VisitContainedRecords(rv);
			}
			short num = 0;
			foreach (SeriesFormatAggregate seriesFormatAggregate in this.seriesFormatList)
			{
				seriesFormatAggregate.VisitContainedRecords(rv);
				SeriesFormatAggregate seriesFormatAggregate2 = seriesFormatAggregate;
				short num2 = num;
				num = num2 + 1;
				seriesFormatAggregate2.SeriesIndex = num2;
			}
			foreach (SSAggregate ssaggregate in this.ssList)
			{
				ssaggregate.VisitContainedRecords(rv);
			}
			rv.VisitRecord(this.shtProps);
			foreach (DFTTextAggregate dfttextAggregate in this.dftTextList)
			{
				dfttextAggregate.VisitContainedRecords(rv);
			}
			rv.VisitRecord(this.axesUsed);
			this.axisParent1.VisitContainedRecords(rv);
			if (this.axisParent2 != null)
			{
				this.axisParent2.VisitContainedRecords(rv);
			}
			if (this.crt12A != null)
			{
				rv.VisitRecord(this.crt12A);
			}
			if (this.dat != null)
			{
				this.dat.VisitContainedRecords(rv);
			}
			foreach (AttachedLabelAggregate attachedLabelAggregate in this.attachedLabelList)
			{
				attachedLabelAggregate.VisitContainedRecords(rv);
			}
			if (this.crtMlFrt != null)
			{
				this.crtMlFrt.VisitContainedRecords(rv);
			}
			foreach (ChartFormatsAggregate.ChartFormatsAttachedLabelAggregate chartFormatsAttachedLabelAggregate in this.cfalList)
			{
				chartFormatsAttachedLabelAggregate.VisitContainedRecords(rv);
			}
			if (this.textProps != null)
			{
				this.textProps.VisitContainedRecords(rv);
			}
			foreach (CrtMlFrtAggregate crtMlFrtAggregate in this.mlfrtList)
			{
				crtMlFrtAggregate.VisitContainedRecords(rv);
			}
			base.WriteEndBlock(rv);
			rv.VisitRecord(EndRecord.instance);
		}

		// Token: 0x040000A0 RID: 160
		private ChartRecord chart;

		// Token: 0x040000A1 RID: 161
		private List<FontListAggregate> fontList = new List<FontListAggregate>();

		// Token: 0x040000A2 RID: 162
		private SCLRecord scl;

		// Token: 0x040000A3 RID: 163
		private PlotGrowthRecord plotGrowth;

		// Token: 0x040000A4 RID: 164
		private FrameAggregate frame;

		// Token: 0x040000A5 RID: 165
		private List<SeriesFormatAggregate> seriesFormatList = new List<SeriesFormatAggregate>();

		// Token: 0x040000A6 RID: 166
		private List<SSAggregate> ssList = new List<SSAggregate>();

		// Token: 0x040000A7 RID: 167
		private ShtPropsRecord shtProps;

		// Token: 0x040000A8 RID: 168
		private List<DFTTextAggregate> dftTextList = new List<DFTTextAggregate>();

		// Token: 0x040000A9 RID: 169
		private AxesUsedRecord axesUsed;

		// Token: 0x040000AA RID: 170
		private AxisParentAggregate axisParent1;

		// Token: 0x040000AB RID: 171
		private AxisParentAggregate axisParent2;

		// Token: 0x040000AC RID: 172
		private CrtLayout12ARecord crt12A;

		// Token: 0x040000AD RID: 173
		private DatAggregate dat;

		// Token: 0x040000AE RID: 174
		private List<AttachedLabelAggregate> attachedLabelList = new List<AttachedLabelAggregate>();

		// Token: 0x040000AF RID: 175
		private CrtMlFrtAggregate crtMlFrt;

		// Token: 0x040000B0 RID: 176
		private List<ChartFormatsAggregate.ChartFormatsAttachedLabelAggregate> cfalList = new List<ChartFormatsAggregate.ChartFormatsAttachedLabelAggregate>();

		// Token: 0x040000B1 RID: 177
		private TextPropsAggregate textProps;

		// Token: 0x040000B2 RID: 178
		private List<CrtMlFrtAggregate> mlfrtList = new List<CrtMlFrtAggregate>();

		// Token: 0x0200002C RID: 44
		private class ChartFormatsAttachedLabelAggregate : ChartRecordAggregate
		{
			// Token: 0x060000DD RID: 221 RVA: 0x00005E88 File Offset: 0x00004088
			public ChartFormatsAttachedLabelAggregate(RecordStream rs, ChartRecordAggregate container) : base("ChartFormatsAttachedLabel", container)
			{
				if (rs.PeekNextChartSid() == 2154)
				{
					this.dataLabExt = (DataLabExtRecord)rs.GetNext();
					this.startObject = (ChartStartObjectRecord)rs.GetNext();
				}
				this.attachedLabel = new AttachedLabelAggregate(rs, this);
				if (this.startObject != null)
				{
					this.endObject = (ChartEndObjectRecord)rs.GetNext();
				}
			}

			// Token: 0x060000DE RID: 222 RVA: 0x00005EF8 File Offset: 0x000040F8
			public override void VisitContainedRecords(RecordVisitor rv)
			{
				if (this.dataLabExt != null)
				{
					rv.VisitRecord(this.dataLabExt);
					rv.VisitRecord(this.startObject);
					base.IsInStartObject = true;
				}
				this.attachedLabel.VisitContainedRecords(rv);
				if (this.endObject != null)
				{
					base.IsInStartObject = false;
					rv.VisitRecord(this.endObject);
				}
			}

			// Token: 0x040000B3 RID: 179
			private DataLabExtRecord dataLabExt;

			// Token: 0x040000B4 RID: 180
			private ChartStartObjectRecord startObject;

			// Token: 0x040000B5 RID: 181
			private AttachedLabelAggregate attachedLabel;

			// Token: 0x040000B6 RID: 182
			private ChartEndObjectRecord endObject;
		}
	}
}

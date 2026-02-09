using System;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x0200003B RID: 59
	public class SeriesFormatAggregate : ChartRecordAggregate
	{
		// Token: 0x060000FE RID: 254 RVA: 0x000071A0 File Offset: 0x000053A0
		public SeriesFormatAggregate(RecordStream rs, ChartRecordAggregate container) : base("SERIESFORMAT", container)
		{
			this.series = (SeriesRecord)rs.GetNext();
			rs.GetNext();
			while (rs.PeekNextChartSid() == 4177)
			{
				SeriesTextRecord value = null;
				BRAIRecord key = (BRAIRecord)rs.GetNext();
				if (rs.PeekNextChartSid() == 4109)
				{
					value = (SeriesTextRecord)rs.GetNext();
				}
				this.dic4AI.Add(key, value);
			}
			if (rs.PeekNextChartSid() == 4102)
			{
				while (rs.PeekNextChartSid() == 4102)
				{
					this.ssList.Add(new SSAggregate(rs, this));
				}
			}
			if (rs.PeekNextChartSid() == 4165)
			{
				this.serToCrt = (SerToCrtRecord)rs.GetNext();
			}
			else if (rs.PeekNextChartSid() == 4170)
			{
				this.serParent = (SerParentRecord)rs.GetNext();
				if (rs.PeekNextChartSid() == 4171)
				{
					this.serAuxTrend = (SerAuxTrendRecord)rs.GetNext();
				}
				else
				{
					this.serAuxErrBar = (SerAuxErrBarRecord)rs.GetNext();
				}
			}
			if (rs.PeekNextChartSid() == 4163)
			{
				while (rs.PeekNextChartSid() == 4163)
				{
					this.leList.Add(new SeriesFormatAggregate.LegendExceptionAggregate(rs, this));
				}
			}
			rs.GetNext();
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00007308 File Offset: 0x00005508
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			rv.VisitRecord(this.series);
			rv.VisitRecord(BeginRecord.instance);
			foreach (KeyValuePair<BRAIRecord, SeriesTextRecord> keyValuePair in this.dic4AI)
			{
				rv.VisitRecord(keyValuePair.Key);
				if (keyValuePair.Value != null)
				{
					rv.VisitRecord(keyValuePair.Value);
				}
			}
			foreach (SSAggregate ssaggregate in this.ssList)
			{
				ssaggregate.VisitContainedRecords(rv);
			}
			if (this.serToCrt != null)
			{
				rv.VisitRecord(this.serToCrt);
			}
			else
			{
				if (this.serParent != null)
				{
					rv.VisitRecord(this.serParent);
				}
				if (this.serAuxTrend != null)
				{
					rv.VisitRecord(this.serAuxTrend);
				}
				else
				{
					rv.VisitRecord(this.serAuxErrBar);
				}
			}
			foreach (SeriesFormatAggregate.LegendExceptionAggregate legendExceptionAggregate in this.leList)
			{
				legendExceptionAggregate.VisitContainedRecords(rv);
			}
			base.WriteEndBlock(rv);
			rv.VisitRecord(EndRecord.instance);
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00007474 File Offset: 0x00005674
		// (set) Token: 0x06000101 RID: 257 RVA: 0x0000747C File Offset: 0x0000567C
		public short SeriesIndex
		{
			get
			{
				return this._seriesIndex;
			}
			set
			{
				this._seriesIndex = value;
			}
		}

		// Token: 0x040000FF RID: 255
		private SeriesRecord series;

		// Token: 0x04000100 RID: 256
		private Dictionary<BRAIRecord, SeriesTextRecord> dic4AI = new Dictionary<BRAIRecord, SeriesTextRecord>();

		// Token: 0x04000101 RID: 257
		private List<SSAggregate> ssList = new List<SSAggregate>();

		// Token: 0x04000102 RID: 258
		private SerToCrtRecord serToCrt;

		// Token: 0x04000103 RID: 259
		private SerParentRecord serParent;

		// Token: 0x04000104 RID: 260
		private SerAuxTrendRecord serAuxTrend;

		// Token: 0x04000105 RID: 261
		private SerAuxErrBarRecord serAuxErrBar;

		// Token: 0x04000106 RID: 262
		private List<SeriesFormatAggregate.LegendExceptionAggregate> leList = new List<SeriesFormatAggregate.LegendExceptionAggregate>();

		// Token: 0x04000107 RID: 263
		private short _seriesIndex;

		// Token: 0x0200003C RID: 60
		public class LegendExceptionAggregate : ChartRecordAggregate
		{
			// Token: 0x17000033 RID: 51
			// (get) Token: 0x06000102 RID: 258 RVA: 0x00007485 File Offset: 0x00005685
			public LegendExceptionRecord LegendException
			{
				get
				{
					return this.legendException;
				}
			}

			// Token: 0x06000103 RID: 259 RVA: 0x00007490 File Offset: 0x00005690
			public LegendExceptionAggregate(RecordStream rs, ChartRecordAggregate container) : base("LEGENDEXCEPTION", container)
			{
				this.legendException = (LegendExceptionRecord)rs.GetNext();
				if (rs.PeekNextChartSid() == 4147)
				{
					rs.GetNext();
					this.attachedLabel = new AttachedLabelAggregate(rs, this);
					if (rs.PeekNextChartSid() == 2213 || rs.PeekNextChartSid() == 2214)
					{
						this.textProps = new TextPropsAggregate(rs, this);
					}
					rs.GetNext();
				}
			}

			// Token: 0x06000104 RID: 260 RVA: 0x0000750C File Offset: 0x0000570C
			public override void VisitContainedRecords(RecordVisitor rv)
			{
				rv.VisitRecord(this.legendException);
				if (this.attachedLabel != null)
				{
					rv.VisitRecord(BeginRecord.instance);
					this.attachedLabel.VisitContainedRecords(rv);
					if (this.textProps != null)
					{
						this.textProps.VisitContainedRecords(rv);
					}
					base.WriteEndBlock(rv);
					rv.VisitRecord(EndRecord.instance);
				}
			}

			// Token: 0x04000108 RID: 264
			private LegendExceptionRecord legendException;

			// Token: 0x04000109 RID: 265
			private AttachedLabelAggregate attachedLabel;

			// Token: 0x0400010A RID: 266
			private TextPropsAggregate textProps;
		}
	}
}

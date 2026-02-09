using System;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x0200002E RID: 46
	public class CRTAggregate : ChartRecordAggregate
	{
		// Token: 0x060000E1 RID: 225 RVA: 0x00006100 File Offset: 0x00004300
		public CRTAggregate(RecordStream rs, ChartRecordAggregate container) : base("CRT", container)
		{
			this.chartForamt = (ChartFormatRecord)rs.GetNext();
			rs.GetNext();
			this.chartTypeRecord = rs.GetNext();
			if (rs.PeekNextChartSid() == 4199)
			{
				this.bopPopCustom = (BopPopCustomRecord)rs.GetNext();
			}
			this.crtLink = (CrtLinkRecord)rs.GetNext();
			if (rs.PeekNextChartSid() == 4118)
			{
				this.seriesList = (SeriesListRecord)rs.GetNext();
			}
			if (rs.PeekNextChartSid() == 4154)
			{
				this.chart3d = (Chart3dRecord)rs.GetNext();
			}
			if (rs.PeekNextChartSid() == 4117)
			{
				this.ld = new LDAggregate(rs, this);
			}
			if (rs.PeekNextChartSid() == 4157)
			{
				this.dropBar1 = new DropBarAggregate(rs, this);
				this.dropBar2 = new DropBarAggregate(rs, this);
			}
			while (rs.PeekNextChartSid() == 4124)
			{
				this.dicLines.Add((CrtLineRecord)rs.GetNext(), (LineFormatRecord)rs.GetNext());
			}
			if (rs.PeekNextChartSid() == 2154 || rs.PeekNextChartSid() == 4132)
			{
				this.dft1 = new DFTTextAggregate(rs, this);
				if (rs.PeekNextChartSid() == 2154 || rs.PeekNextChartSid() == 4132)
				{
					this.dft2 = new DFTTextAggregate(rs, this);
				}
			}
			if (rs.PeekNextChartSid() == 2155)
			{
				this.dataLabExtContents = (DataLabExtContentsRecord)rs.GetNext();
			}
			if (rs.PeekNextChartSid() == 4102)
			{
				this.ss = new SSAggregate(rs, this);
			}
			while (rs.PeekNextChartSid() == 2212)
			{
				this.shapeList.Add(new ShapePropsAggregate(rs, this));
			}
			rs.GetNext();
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000062E0 File Offset: 0x000044E0
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			rv.VisitRecord(this.chartForamt);
			rv.VisitRecord(BeginRecord.instance);
			rv.VisitRecord(this.chartTypeRecord);
			if (this.bopPopCustom != null)
			{
				rv.VisitRecord(this.bopPopCustom);
			}
			rv.VisitRecord(this.crtLink);
			if (this.seriesList != null)
			{
				rv.VisitRecord(this.crtLink);
			}
			if (this.chart3d != null)
			{
				rv.VisitRecord(this.chart3d);
			}
			if (this.ld != null)
			{
				this.ld.VisitContainedRecords(rv);
			}
			if (this.dropBar1 != null)
			{
				this.dropBar1.VisitContainedRecords(rv);
				this.dropBar2.VisitContainedRecords(rv);
			}
			foreach (KeyValuePair<CrtLineRecord, LineFormatRecord> keyValuePair in this.dicLines)
			{
				rv.VisitRecord(keyValuePair.Key);
				rv.VisitRecord(keyValuePair.Value);
			}
			if (this.dft1 != null)
			{
				this.dft1.VisitContainedRecords(rv);
				if (this.dft2 != null)
				{
					this.dft2.VisitContainedRecords(rv);
				}
			}
			if (this.dataLabExtContents != null)
			{
				rv.VisitRecord(this.dataLabExtContents);
			}
			if (this.ss != null)
			{
				this.ss.VisitContainedRecords(rv);
			}
			foreach (ShapePropsAggregate shapePropsAggregate in this.shapeList)
			{
				shapePropsAggregate.VisitContainedRecords(rv);
			}
			base.WriteEndBlock(rv);
			rv.VisitRecord(EndRecord.instance);
		}

		// Token: 0x040000BD RID: 189
		private ChartFormatRecord chartForamt;

		// Token: 0x040000BE RID: 190
		private Record chartTypeRecord;

		// Token: 0x040000BF RID: 191
		private BopPopCustomRecord bopPopCustom;

		// Token: 0x040000C0 RID: 192
		private CrtLinkRecord crtLink;

		// Token: 0x040000C1 RID: 193
		private SeriesListRecord seriesList;

		// Token: 0x040000C2 RID: 194
		private Chart3dRecord chart3d;

		// Token: 0x040000C3 RID: 195
		private LDAggregate ld;

		// Token: 0x040000C4 RID: 196
		private DropBarAggregate dropBar1;

		// Token: 0x040000C5 RID: 197
		private DropBarAggregate dropBar2;

		// Token: 0x040000C6 RID: 198
		private Dictionary<CrtLineRecord, LineFormatRecord> dicLines = new Dictionary<CrtLineRecord, LineFormatRecord>();

		// Token: 0x040000C7 RID: 199
		private DFTTextAggregate dft1;

		// Token: 0x040000C8 RID: 200
		private DFTTextAggregate dft2;

		// Token: 0x040000C9 RID: 201
		private DataLabExtContentsRecord dataLabExtContents;

		// Token: 0x040000CA RID: 202
		private SSAggregate ss;

		// Token: 0x040000CB RID: 203
		private List<ShapePropsAggregate> shapeList = new List<ShapePropsAggregate>();
	}
}

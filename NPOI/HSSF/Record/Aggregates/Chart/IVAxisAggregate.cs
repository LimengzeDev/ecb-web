using System;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x02000037 RID: 55
	public class IVAxisAggregate : ChartRecordAggregate
	{
		// Token: 0x060000F6 RID: 246 RVA: 0x00006CA0 File Offset: 0x00004EA0
		public IVAxisAggregate(RecordStream rs, ChartRecordAggregate container, AxisRecord axis) : base("IVAXIS", container)
		{
			this.axis = axis;
			if (rs.PeekNextChartSid() == 4128)
			{
				this.catSerRange = (CatSerRangeRecord)rs.GetNext();
			}
			this.axcExt = (AxcExtRecord)rs.GetNext();
			if (rs.PeekNextChartSid() == 2134)
			{
				this.catLab = (CatLabRecord)rs.GetNext();
			}
			this.axs = new AXSAggregate(rs, this);
			while (rs.PeekNextChartSid() == 2206)
			{
				this.crtmlfrtList.Add(new CrtMlFrtAggregate(rs, this));
			}
			rs.GetNext();
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00006D50 File Offset: 0x00004F50
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			rv.VisitRecord(this.axis);
			rv.VisitRecord(BeginRecord.instance);
			if (this.catSerRange != null)
			{
				rv.VisitRecord(this.catSerRange);
			}
			rv.VisitRecord(this.axcExt);
			if (this.catLab != null)
			{
				base.WriteStartBlock(rv);
				rv.VisitRecord(this.catLab);
			}
			this.axs.VisitContainedRecords(rv);
			foreach (CrtMlFrtAggregate crtMlFrtAggregate in this.crtmlfrtList)
			{
				crtMlFrtAggregate.VisitContainedRecords(rv);
			}
			base.WriteEndBlock(rv);
			rv.VisitRecord(EndRecord.instance);
		}

		// Token: 0x040000EC RID: 236
		private AxisRecord axis;

		// Token: 0x040000ED RID: 237
		private CatSerRangeRecord catSerRange;

		// Token: 0x040000EE RID: 238
		private AxcExtRecord axcExt;

		// Token: 0x040000EF RID: 239
		private CatLabRecord catLab;

		// Token: 0x040000F0 RID: 240
		private AXSAggregate axs;

		// Token: 0x040000F1 RID: 241
		private List<CrtMlFrtAggregate> crtmlfrtList = new List<CrtMlFrtAggregate>();
	}
}

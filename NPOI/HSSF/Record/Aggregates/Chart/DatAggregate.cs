using System;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x02000030 RID: 48
	public class DatAggregate : ChartRecordAggregate
	{
		// Token: 0x060000E5 RID: 229 RVA: 0x0000655C File Offset: 0x0000475C
		public DatAggregate(RecordStream rs, ChartRecordAggregate container) : base("DAT", container)
		{
			this.dat = (DatRecord)rs.GetNext();
			rs.GetNext();
			this.ld = new LDAggregate(rs, this);
			rs.GetNext();
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00006596 File Offset: 0x00004796
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			rv.VisitRecord(this.dat);
			rv.VisitRecord(BeginRecord.instance);
			this.ld.VisitContainedRecords(rv);
			base.WriteEndBlock(rv);
			rv.VisitRecord(EndRecord.instance);
		}

		// Token: 0x040000CE RID: 206
		private DatRecord dat;

		// Token: 0x040000CF RID: 207
		private LDAggregate ld;
	}
}

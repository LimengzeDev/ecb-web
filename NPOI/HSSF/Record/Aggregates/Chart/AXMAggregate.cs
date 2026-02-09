using System;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x02000029 RID: 41
	public class AXMAggregate : ChartRecordAggregate
	{
		// Token: 0x060000D7 RID: 215 RVA: 0x000055A0 File Offset: 0x000037A0
		public AXMAggregate(RecordStream rs, ChartRecordAggregate container) : base("AXM", container)
		{
			this.yMult = (YMultRecord)rs.GetNext();
			this.startObject = (ChartStartObjectRecord)rs.GetNext();
			this.attachedLabel = new AttachedLabelAggregate(rs, this);
			this.endObject = (ChartEndObjectRecord)rs.GetNext();
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000055FC File Offset: 0x000037FC
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			base.WriteStartBlock(rv);
			rv.VisitRecord(this.yMult);
			rv.VisitRecord(this.startObject);
			base.IsInStartObject = true;
			this.attachedLabel.VisitContainedRecords(rv);
			base.IsInStartObject = false;
			rv.VisitRecord(this.endObject);
		}

		// Token: 0x04000092 RID: 146
		private YMultRecord yMult;

		// Token: 0x04000093 RID: 147
		private ChartStartObjectRecord startObject;

		// Token: 0x04000094 RID: 148
		private AttachedLabelAggregate attachedLabel;

		// Token: 0x04000095 RID: 149
		private ChartEndObjectRecord endObject;
	}
}

using System;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x02000031 RID: 49
	public class DFTTextAggregate : ChartRecordAggregate
	{
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x000065CD File Offset: 0x000047CD
		public DefaultTextRecord DefaultText
		{
			get
			{
				return this.defaultText;
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000065D8 File Offset: 0x000047D8
		public DFTTextAggregate(RecordStream rs, ChartRecordAggregate container) : base("DFTTEXT", container)
		{
			if (rs.PeekNextChartSid() == 2154)
			{
				this.dataLabExt = (DataLabExtRecord)rs.GetNext();
				this.startObject = (ChartStartObjectRecord)rs.GetNext();
			}
			this.defaultText = (DefaultTextRecord)rs.GetNext();
			this.attachedLabel = new AttachedLabelAggregate(rs, this);
			if (this.startObject != null)
			{
				this.endObject = (ChartEndObjectRecord)rs.GetNext();
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00006658 File Offset: 0x00004858
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			if (this.dataLabExt != null)
			{
				rv.VisitRecord(this.dataLabExt);
				rv.VisitRecord(this.startObject);
				base.IsInStartObject = true;
			}
			rv.VisitRecord(this.defaultText);
			this.attachedLabel.VisitContainedRecords(rv);
			if (this.endObject != null)
			{
				rv.VisitRecord(this.endObject);
				base.IsInStartObject = false;
			}
		}

		// Token: 0x040000D0 RID: 208
		private DataLabExtRecord dataLabExt;

		// Token: 0x040000D1 RID: 209
		private ChartStartObjectRecord startObject;

		// Token: 0x040000D2 RID: 210
		private DefaultTextRecord defaultText;

		// Token: 0x040000D3 RID: 211
		private AttachedLabelAggregate attachedLabel;

		// Token: 0x040000D4 RID: 212
		private ChartEndObjectRecord endObject;
	}
}

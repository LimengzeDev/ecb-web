using System;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x02000036 RID: 54
	public class GelFrameAggregate : ChartRecordAggregate
	{
		// Token: 0x060000F4 RID: 244 RVA: 0x00006B50 File Offset: 0x00004D50
		public GelFrameAggregate(RecordStream rs, ChartRecordAggregate container) : base("GELFRAME", container)
		{
			this.gelFrame1 = (GelFrameRecord)rs.GetNext();
			int num = rs.PeekNextChartSid();
			if (num == 4198)
			{
				this.gelFrame2 = (GelFrameRecord)rs.GetNext();
				num = rs.PeekNextChartSid();
			}
			if (num == 60)
			{
				while (rs.PeekNextChartSid() == 60)
				{
					this.continues.Add((ContinueRecord)rs.GetNext());
				}
			}
			if (rs.PeekNextChartSid() == 4147)
			{
				rs.GetNext();
				this.picF = (PicFRecord)rs.GetNext();
				rs.GetNext();
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00006C00 File Offset: 0x00004E00
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			rv.VisitRecord(this.gelFrame1);
			if (this.gelFrame2 != null)
			{
				rv.VisitRecord(this.gelFrame2);
			}
			foreach (ContinueRecord r in this.continues)
			{
				rv.VisitRecord(r);
			}
			if (this.picF != null)
			{
				rv.VisitRecord(BeginRecord.instance);
				rv.VisitRecord(this.picF);
				rv.VisitRecord(EndRecord.instance);
			}
		}

		// Token: 0x040000E8 RID: 232
		private GelFrameRecord gelFrame1;

		// Token: 0x040000E9 RID: 233
		private GelFrameRecord gelFrame2;

		// Token: 0x040000EA RID: 234
		private List<ContinueRecord> continues = new List<ContinueRecord>();

		// Token: 0x040000EB RID: 235
		private PicFRecord picF;
	}
}

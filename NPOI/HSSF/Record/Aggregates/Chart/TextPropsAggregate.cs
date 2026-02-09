using System;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x0200003F RID: 63
	public class TextPropsAggregate : ChartRecordAggregate
	{
		// Token: 0x0600010A RID: 266 RVA: 0x000078A0 File Offset: 0x00005AA0
		public TextPropsAggregate(RecordStream rs, ChartRecordAggregate container) : base("TEXTPROPS", container)
		{
			if (rs.PeekNextChartSid() == 2213)
			{
				this.textPropsStream = (TextPropsStreamRecord)rs.GetNext();
			}
			else
			{
				this.richTextStream = (RichTextStreamRecord)rs.GetNext();
			}
			if (rs.PeekNextChartSid() == 2175)
			{
				while (rs.PeekNextChartSid() == 2175)
				{
					this.continues.Add((ContinueFrt12Record)rs.GetNext());
				}
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00007928 File Offset: 0x00005B28
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			base.WriteStartBlock(rv);
			if (this.textPropsStream != null)
			{
				rv.VisitRecord(this.textPropsStream);
			}
			if (this.richTextStream != null)
			{
				rv.VisitRecord(this.richTextStream);
			}
			foreach (ContinueFrt12Record r in this.continues)
			{
				rv.VisitRecord(r);
			}
		}

		// Token: 0x04000119 RID: 281
		private TextPropsStreamRecord textPropsStream;

		// Token: 0x0400011A RID: 282
		private RichTextStreamRecord richTextStream;

		// Token: 0x0400011B RID: 283
		private List<ContinueFrt12Record> continues = new List<ContinueFrt12Record>();
	}
}

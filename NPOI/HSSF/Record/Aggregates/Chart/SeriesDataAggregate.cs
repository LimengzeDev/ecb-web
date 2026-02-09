using System;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x0200003A RID: 58
	public class SeriesDataAggregate : RecordAggregate
	{
		// Token: 0x060000FC RID: 252 RVA: 0x00007064 File Offset: 0x00005264
		public SeriesDataAggregate(RecordStream rs)
		{
			this.dimensions = (DimensionsRecord)rs.GetNext();
			while (rs.PeekNextChartSid() == 4197)
			{
				SeriesIndexRecord key = (SeriesIndexRecord)rs.GetNext();
				int num = rs.PeekNextChartSid();
				List<Record> list = new List<Record>();
				while (num == 515 || num == 517 || num == 513 || num == 516)
				{
					list.Add(rs.GetNext());
				}
				this.dicData.Add(key, list);
			}
		}

		// Token: 0x060000FD RID: 253 RVA: 0x000070F8 File Offset: 0x000052F8
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			rv.VisitRecord(this.dimensions);
			foreach (KeyValuePair<SeriesIndexRecord, List<Record>> keyValuePair in this.dicData)
			{
				rv.VisitRecord(keyValuePair.Key);
				foreach (Record r in keyValuePair.Value)
				{
					rv.VisitRecord(r);
				}
			}
		}

		// Token: 0x040000FD RID: 253
		private DimensionsRecord dimensions;

		// Token: 0x040000FE RID: 254
		private Dictionary<SeriesIndexRecord, List<Record>> dicData = new Dictionary<SeriesIndexRecord, List<Record>>();
	}
}

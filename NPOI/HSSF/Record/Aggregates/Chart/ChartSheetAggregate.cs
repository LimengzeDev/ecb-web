using System;
using System.Collections.Generic;
using System.IO;
using NPOI.HSSF.Model;

namespace NPOI.HSSF.Record.Aggregates.Chart
{
	// Token: 0x0200002D RID: 45
	public class ChartSheetAggregate : ChartRecordAggregate
	{
		// Token: 0x060000DF RID: 223 RVA: 0x00005F54 File Offset: 0x00004154
		public ChartSheetAggregate(RecordStream rs, ChartRecordAggregate container) : base("CHARTSHEET", container)
		{
			this._bofRec = (BOFRecord)rs.GetNext();
			List<RecordBase> list = new List<RecordBase>();
			while (rs.PeekNextClass() != typeof(EOFRecord))
			{
				rs.PeekNextClass();
				if (PageSettingsBlock.IsComponentRecord(rs.PeekNextChartSid()))
				{
					if (this._psBlock != null)
					{
						if (rs.PeekNextChartSid() != 2204)
						{
							throw new InvalidDataException("Found more than one PageSettingsBlock in chart sub-stream");
						}
						this._psBlock.AddLateHeaderFooter((HeaderFooterRecord)rs.GetNext());
					}
					else
					{
						this._psBlock = new PageSettingsBlock(rs);
						list.Add(this._psBlock);
					}
				}
				else if (rs.PeekNextChartSid() == 4098)
				{
					this.chartFormats = new ChartFormatsAggregate(rs, this);
					list.Add(this.chartFormats);
				}
				else if (rs.PeekNextChartSid() == 512)
				{
					this.seriesData = new SeriesDataAggregate(rs);
					list.Add(this.seriesData);
				}
				else
				{
					list.Add(rs.GetNext());
				}
			}
			this._recs = list;
			Record next = rs.GetNext();
			if (!(next is EOFRecord))
			{
				throw new InvalidOperationException("Bad chart EOF");
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00006088 File Offset: 0x00004288
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			if (this._recs.Count == 0)
			{
				return;
			}
			rv.VisitRecord(this._bofRec);
			for (int i = 0; i < this._recs.Count; i++)
			{
				RecordBase recordBase = this._recs[i];
				if (recordBase is RecordAggregate)
				{
					((RecordAggregate)recordBase).VisitContainedRecords(rv);
				}
				else
				{
					rv.VisitRecord((Record)recordBase);
				}
			}
			rv.VisitRecord(EOFRecord.instance);
		}

		// Token: 0x040000B7 RID: 183
		private BOFRecord _bofRec;

		// Token: 0x040000B8 RID: 184
		private List<RecordBase> _recs;

		// Token: 0x040000B9 RID: 185
		private PageSettingsBlock _psBlock;

		// Token: 0x040000BA RID: 186
		private ChartFormatsAggregate chartFormats;

		// Token: 0x040000BB RID: 187
		private SeriesDataAggregate seriesData;

		// Token: 0x040000BC RID: 188
		internal int AttachLabelCount;
	}
}

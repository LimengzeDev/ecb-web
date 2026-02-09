using System;
using System.Collections.Generic;
using System.IO;
using NPOI.HSSF.Model;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x020000E1 RID: 225
	public class ChartSubstreamRecordAggregate : RecordAggregate
	{
		// Token: 0x0600052F RID: 1327 RVA: 0x00013204 File Offset: 0x00011404
		public ChartSubstreamRecordAggregate(RecordStream rs)
		{
			this._bofRec = (BOFRecord)rs.GetNext();
			List<RecordBase> list = new List<RecordBase>();
			while (rs.PeekNextClass() != typeof(EOFRecord))
			{
				rs.PeekNextClass();
				if (PageSettingsBlock.IsComponentRecord(rs.PeekNextSid()))
				{
					if (this._psBlock != null)
					{
						if (rs.PeekNextSid() != 2204)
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

		// Token: 0x06000530 RID: 1328 RVA: 0x000132E0 File Offset: 0x000114E0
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

		// Token: 0x040003AD RID: 941
		private BOFRecord _bofRec;

		// Token: 0x040003AE RID: 942
		private List<RecordBase> _recs;

		// Token: 0x040003AF RID: 943
		private PageSettingsBlock _psBlock;
	}
}

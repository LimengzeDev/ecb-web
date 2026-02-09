using System;
using System.Collections.Generic;
using NPOI.HSSF.Model;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x0200019F RID: 415
	public class CustomViewSettingsRecordAggregate : RecordAggregate
	{
		// Token: 0x06000D97 RID: 3479 RVA: 0x00035954 File Offset: 0x00033B54
		public CustomViewSettingsRecordAggregate(RecordStream rs)
		{
			this._begin = rs.GetNext();
			if (this._begin.Sid != 426)
			{
				throw new InvalidOperationException("Bad begin record");
			}
			List<RecordBase> list = new List<RecordBase>();
			while (rs.PeekNextSid() != 427)
			{
				if (PageSettingsBlock.IsComponentRecord(rs.PeekNextSid()))
				{
					if (this._psBlock != null)
					{
						throw new InvalidOperationException("Found more than one PageSettingsBlock in custom view Settings sub-stream");
					}
					this._psBlock = new PageSettingsBlock(rs);
					list.Add(this._psBlock);
				}
				else
				{
					list.Add(rs.GetNext());
				}
			}
			this._recs = list;
			this._end = rs.GetNext();
			if (this._end.Sid != 427)
			{
				throw new InvalidOperationException("Bad custom view Settings end record");
			}
		}

		// Token: 0x06000D98 RID: 3480 RVA: 0x00035A1C File Offset: 0x00033C1C
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			if (this._recs.Count == 0)
			{
				return;
			}
			rv.VisitRecord(this._begin);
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
			rv.VisitRecord(this._end);
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x00035A94 File Offset: 0x00033C94
		public static bool IsBeginRecord(int sid)
		{
			return sid == 426;
		}

		// Token: 0x06000D9A RID: 3482 RVA: 0x00035A9E File Offset: 0x00033C9E
		public void Append(RecordBase r)
		{
			this._recs.Add(r);
		}

		// Token: 0x04000826 RID: 2086
		private Record _begin;

		// Token: 0x04000827 RID: 2087
		private Record _end;

		// Token: 0x04000828 RID: 2088
		private List<RecordBase> _recs;

		// Token: 0x04000829 RID: 2089
		private PageSettingsBlock _psBlock;
	}
}

using System;
using System.Collections.Generic;
using NPOI.HSSF.Model;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x020001A6 RID: 422
	internal class PLSAggregate : RecordAggregate
	{
		// Token: 0x06000DFE RID: 3582 RVA: 0x00036EA4 File Offset: 0x000350A4
		public PLSAggregate(RecordStream rs)
		{
			this._pls = rs.GetNext();
			if (rs.PeekNextSid() == 60)
			{
				List<ContinueRecord> list = new List<ContinueRecord>();
				while (rs.PeekNextSid() == 60)
				{
					list.Add((ContinueRecord)rs.GetNext());
				}
				this._plsContinues = new ContinueRecord[list.Count];
				this._plsContinues = list.ToArray();
				return;
			}
			this._plsContinues = PLSAggregate.EMPTY_CONTINUE_RECORD_ARRAY;
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x00036F1C File Offset: 0x0003511C
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			rv.VisitRecord(this._pls);
			for (int i = 0; i < this._plsContinues.Length; i++)
			{
				rv.VisitRecord(this._plsContinues[i]);
			}
		}

		// Token: 0x04000847 RID: 2119
		private static ContinueRecord[] EMPTY_CONTINUE_RECORD_ARRAY = new ContinueRecord[0];

		// Token: 0x04000848 RID: 2120
		private Record _pls;

		// Token: 0x04000849 RID: 2121
		private ContinueRecord[] _plsContinues;
	}
}

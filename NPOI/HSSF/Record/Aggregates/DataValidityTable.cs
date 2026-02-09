using System;
using System.Collections;
using NPOI.HSSF.Model;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x020001A0 RID: 416
	public class DataValidityTable : RecordAggregate
	{
		// Token: 0x06000D9B RID: 3483 RVA: 0x00035AAC File Offset: 0x00033CAC
		public DataValidityTable(RecordStream rs)
		{
			this._headerRec = (DVALRecord)rs.GetNext();
			IList list = new ArrayList();
			while (rs.PeekNextClass() == typeof(DVRecord))
			{
				list.Add(rs.GetNext());
			}
			this._validationList = list;
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x00035B03 File Offset: 0x00033D03
		public DataValidityTable()
		{
			this._headerRec = new DVALRecord();
			this._validationList = new ArrayList();
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x00035B24 File Offset: 0x00033D24
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			if (this._validationList.Count == 0)
			{
				return;
			}
			rv.VisitRecord(this._headerRec);
			for (int i = 0; i < this._validationList.Count; i++)
			{
				rv.VisitRecord((Record)this._validationList[i]);
			}
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x00035B78 File Offset: 0x00033D78
		public void AddDataValidation(DVRecord dvRecord)
		{
			this._validationList.Add(dvRecord);
			this._headerRec.DVRecNo = this._validationList.Count;
		}

		// Token: 0x0400082A RID: 2090
		private DVALRecord _headerRec;

		// Token: 0x0400082B RID: 2091
		private IList _validationList;
	}
}

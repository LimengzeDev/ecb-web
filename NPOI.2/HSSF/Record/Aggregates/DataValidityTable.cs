using System;
using System.Collections;
using NPOI.HSSF.Model;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x020002D4 RID: 724
	public class DataValidityTable : RecordAggregate
	{
		// Token: 0x06001A79 RID: 6777 RVA: 0x0004A33D File Offset: 0x0004853D
		public override void Dispose()
		{
			this._validationList = null;
			this._headerRec = null;
		}

		// Token: 0x06001A7A RID: 6778 RVA: 0x0004A350 File Offset: 0x00048550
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

		// Token: 0x06001A7B RID: 6779 RVA: 0x0004A3A2 File Offset: 0x000485A2
		public DataValidityTable()
		{
			this._headerRec = new DVALRecord();
			this._validationList = new ArrayList();
		}

		// Token: 0x06001A7C RID: 6780 RVA: 0x0004A3C0 File Offset: 0x000485C0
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

		// Token: 0x06001A7D RID: 6781 RVA: 0x0004A414 File Offset: 0x00048614
		public void AddDataValidation(DVRecord dvRecord)
		{
			this._validationList.Add(dvRecord);
			this._headerRec.SetDVRecNo(this._validationList.Count);
		}

		// Token: 0x04000C8D RID: 3213
		private DVALRecord _headerRec;

		// Token: 0x04000C8E RID: 3214
		private IList _validationList;
	}
}

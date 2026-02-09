using System;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x020001BA RID: 442
	public class PositionTrackingVisitor : RecordVisitor
	{
		// Token: 0x060010E8 RID: 4328 RVA: 0x0002CEA4 File Offset: 0x0002B0A4
		public PositionTrackingVisitor(RecordVisitor rv, int initialPosition)
		{
			this._rv = rv;
			this._position = initialPosition;
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x0002CEBA File Offset: 0x0002B0BA
		public void VisitRecord(Record r)
		{
			this._position += r.RecordSize;
			this._rv.VisitRecord(r);
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x060010EA RID: 4330 RVA: 0x0002CEDB File Offset: 0x0002B0DB
		// (set) Token: 0x060010EB RID: 4331 RVA: 0x0002CEE3 File Offset: 0x0002B0E3
		public int Position
		{
			get
			{
				return this._position;
			}
			set
			{
				this._position = value;
			}
		}

		// Token: 0x0400075A RID: 1882
		private RecordVisitor _rv;

		// Token: 0x0400075B RID: 1883
		private int _position;
	}
}

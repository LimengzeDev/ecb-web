using System;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x020001A7 RID: 423
	public class PositionTrackingVisitor : RecordVisitor
	{
		// Token: 0x06000E01 RID: 3585 RVA: 0x00036F63 File Offset: 0x00035163
		public PositionTrackingVisitor(RecordVisitor rv, int initialPosition)
		{
			this._rv = rv;
			this._position = initialPosition;
		}

		// Token: 0x06000E02 RID: 3586 RVA: 0x00036F79 File Offset: 0x00035179
		public void VisitRecord(Record r)
		{
			this._position += r.RecordSize;
			this._rv.VisitRecord(r);
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000E03 RID: 3587 RVA: 0x00036F9A File Offset: 0x0003519A
		// (set) Token: 0x06000E04 RID: 3588 RVA: 0x00036FA2 File Offset: 0x000351A2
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

		// Token: 0x0400084A RID: 2122
		private RecordVisitor _rv;

		// Token: 0x0400084B RID: 2123
		private int _position;
	}
}

using System;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x020000A1 RID: 161
	[Serializable]
	public abstract class RecordAggregate : RecordBase, IDisposable
	{
		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x0000CA0C File Offset: 0x0000AC0C
		public virtual short Sid
		{
			get
			{
				throw new NotImplementedException("Should not be called");
			}
		}

		// Token: 0x06000503 RID: 1283
		public abstract void Dispose();

		// Token: 0x06000504 RID: 1284
		public abstract void VisitContainedRecords(RecordVisitor rv);

		// Token: 0x06000505 RID: 1285 RVA: 0x0000CA18 File Offset: 0x0000AC18
		public virtual int Serialize(int offset, byte[] data)
		{
			RecordAggregate.SerializingRecordVisitor serializingRecordVisitor = new RecordAggregate.SerializingRecordVisitor(data, offset);
			this.VisitContainedRecords(serializingRecordVisitor);
			return serializingRecordVisitor.CountBytesWritten();
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x0000CA3C File Offset: 0x0000AC3C
		public virtual int RecordSize
		{
			get
			{
				RecordAggregate.RecordSizingVisitor recordSizingVisitor = new RecordAggregate.RecordSizingVisitor();
				this.VisitContainedRecords(recordSizingVisitor);
				return recordSizingVisitor.TotalSize;
			}
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0000CA5C File Offset: 0x0000AC5C
		public virtual Record CloneViaReserialise()
		{
			throw new NotImplementedException("Please implement it in subclass");
		}

		// Token: 0x020000A3 RID: 163
		private class SerializingRecordVisitor : RecordVisitor
		{
			// Token: 0x0600050A RID: 1290 RVA: 0x0000CA70 File Offset: 0x0000AC70
			public SerializingRecordVisitor(byte[] data, int startOffset)
			{
				this._data = data;
				this._startOffset = startOffset;
				this._countBytesWritten = 0;
			}

			// Token: 0x0600050B RID: 1291 RVA: 0x0000CA8D File Offset: 0x0000AC8D
			public int CountBytesWritten()
			{
				return this._countBytesWritten;
			}

			// Token: 0x0600050C RID: 1292 RVA: 0x0000CA98 File Offset: 0x0000AC98
			public void VisitRecord(Record r)
			{
				int offset = this._startOffset + this._countBytesWritten;
				this._countBytesWritten += r.Serialize(offset, this._data);
			}

			// Token: 0x04000252 RID: 594
			private byte[] _data;

			// Token: 0x04000253 RID: 595
			private int _startOffset;

			// Token: 0x04000254 RID: 596
			private int _countBytesWritten;
		}

		// Token: 0x020000A4 RID: 164
		private class RecordSizingVisitor : RecordVisitor
		{
			// Token: 0x0600050D RID: 1293 RVA: 0x0000CACD File Offset: 0x0000ACCD
			public RecordSizingVisitor()
			{
				this._totalSize = 0;
			}

			// Token: 0x170001B7 RID: 439
			// (get) Token: 0x0600050E RID: 1294 RVA: 0x0000CADC File Offset: 0x0000ACDC
			public int TotalSize
			{
				get
				{
					return this._totalSize;
				}
			}

			// Token: 0x0600050F RID: 1295 RVA: 0x0000CAE4 File Offset: 0x0000ACE4
			public void VisitRecord(Record r)
			{
				this._totalSize += r.RecordSize;
			}

			// Token: 0x04000255 RID: 597
			private int _totalSize;
		}
	}
}

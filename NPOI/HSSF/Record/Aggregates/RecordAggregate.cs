using System;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x02000020 RID: 32
	[Serializable]
	public abstract class RecordAggregate : RecordBase
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000AD RID: 173 RVA: 0x0000459C File Offset: 0x0000279C
		public virtual short Sid
		{
			get
			{
				throw new NotImplementedException("Should not be called");
			}
		}

		// Token: 0x060000AE RID: 174
		public abstract void VisitContainedRecords(RecordVisitor rv);

		// Token: 0x060000AF RID: 175 RVA: 0x000045A8 File Offset: 0x000027A8
		public override int Serialize(int offset, byte[] data)
		{
			RecordAggregate.SerializingRecordVisitor serializingRecordVisitor = new RecordAggregate.SerializingRecordVisitor(data, offset);
			this.VisitContainedRecords(serializingRecordVisitor);
			return serializingRecordVisitor.CountBytesWritten();
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x000045CC File Offset: 0x000027CC
		public override int RecordSize
		{
			get
			{
				RecordAggregate.RecordSizingVisitor recordSizingVisitor = new RecordAggregate.RecordSizingVisitor();
				this.VisitContainedRecords(recordSizingVisitor);
				return recordSizingVisitor.TotalSize;
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000045EC File Offset: 0x000027EC
		public virtual Record CloneViaReserialise()
		{
			throw new NotImplementedException("Please implement it in subclass");
		}

		// Token: 0x02000022 RID: 34
		private class SerializingRecordVisitor : RecordVisitor
		{
			// Token: 0x060000B4 RID: 180 RVA: 0x00004600 File Offset: 0x00002800
			public SerializingRecordVisitor(byte[] data, int startOffset)
			{
				this._data = data;
				this._startOffset = startOffset;
				this._countBytesWritten = 0;
			}

			// Token: 0x060000B5 RID: 181 RVA: 0x0000461D File Offset: 0x0000281D
			public int CountBytesWritten()
			{
				return this._countBytesWritten;
			}

			// Token: 0x060000B6 RID: 182 RVA: 0x00004628 File Offset: 0x00002828
			public void VisitRecord(Record r)
			{
				int offset = this._startOffset + this._countBytesWritten;
				this._countBytesWritten += r.Serialize(offset, this._data);
			}

			// Token: 0x04000057 RID: 87
			private byte[] _data;

			// Token: 0x04000058 RID: 88
			private int _startOffset;

			// Token: 0x04000059 RID: 89
			private int _countBytesWritten;
		}

		// Token: 0x02000023 RID: 35
		private class RecordSizingVisitor : RecordVisitor
		{
			// Token: 0x060000B7 RID: 183 RVA: 0x0000465D File Offset: 0x0000285D
			public RecordSizingVisitor()
			{
				this._totalSize = 0;
			}

			// Token: 0x17000028 RID: 40
			// (get) Token: 0x060000B8 RID: 184 RVA: 0x0000466C File Offset: 0x0000286C
			public int TotalSize
			{
				get
				{
					return this._totalSize;
				}
			}

			// Token: 0x060000B9 RID: 185 RVA: 0x00004674 File Offset: 0x00002874
			public void VisitRecord(Record r)
			{
				this._totalSize += r.RecordSize;
			}

			// Token: 0x0400005A RID: 90
			private int _totalSize;
		}
	}
}

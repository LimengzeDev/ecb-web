using System;
using System.Collections;
using NPOI.HSSF.Record;

namespace NPOI.HSSF.Model
{
	// Token: 0x0200033E RID: 830
	public class RecordStream
	{
		// Token: 0x06001F5D RID: 8029 RVA: 0x0005B00B File Offset: 0x0005920B
		public RecordStream(IList inputList, int startIndex, int endIx)
		{
			this._list = inputList;
			this._nextIndex = startIndex;
			this._endIx = endIx;
			this._countRead = 0;
		}

		// Token: 0x06001F5E RID: 8030 RVA: 0x0005B02F File Offset: 0x0005922F
		public RecordStream(IList records, int startIx) : this(records, startIx, records.Count)
		{
		}

		// Token: 0x06001F5F RID: 8031 RVA: 0x0005B03F File Offset: 0x0005923F
		public bool HasNext()
		{
			return this._nextIndex < this._endIx;
		}

		// Token: 0x06001F60 RID: 8032 RVA: 0x0005B050 File Offset: 0x00059250
		public Record GetNext()
		{
			if (this._nextIndex >= this._list.Count)
			{
				throw new Exception("Attempt to Read past end of record stream");
			}
			this._countRead++;
			return (Record)this._list[this._nextIndex++];
		}

		// Token: 0x06001F61 RID: 8033 RVA: 0x0005B0AA File Offset: 0x000592AA
		public int PeekNextSid()
		{
			if (!this.HasNext())
			{
				return -1;
			}
			return (int)((Record)this._list[this._nextIndex]).Sid;
		}

		// Token: 0x06001F62 RID: 8034 RVA: 0x0005B0D1 File Offset: 0x000592D1
		public Type PeekNextClass()
		{
			if (this._nextIndex >= this._list.Count)
			{
				return null;
			}
			return this._list[this._nextIndex].GetType();
		}

		// Token: 0x06001F63 RID: 8035 RVA: 0x0005B0FE File Offset: 0x000592FE
		public int GetCountRead()
		{
			return this._countRead;
		}

		// Token: 0x04000F17 RID: 3863
		private IList _list;

		// Token: 0x04000F18 RID: 3864
		private int _nextIndex;

		// Token: 0x04000F19 RID: 3865
		private int _endIx;

		// Token: 0x04000F1A RID: 3866
		private int _countRead;
	}
}

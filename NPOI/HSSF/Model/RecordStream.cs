using System;
using System.Collections;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Chart;

namespace NPOI.HSSF.Model
{
	// Token: 0x0200018F RID: 399
	public class RecordStream
	{
		// Token: 0x06000C0A RID: 3082 RVA: 0x0002ED4A File Offset: 0x0002CF4A
		public RecordStream(IList inputList, int startIndex, int endIx)
		{
			this._list = inputList;
			this._nextIndex = startIndex;
			this._endIx = endIx;
			this._countRead = 0;
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x0002ED6E File Offset: 0x0002CF6E
		public RecordStream(IList records, int startIx) : this(records, startIx, records.Count)
		{
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x0002ED7E File Offset: 0x0002CF7E
		public bool HasNext()
		{
			return this._nextIndex < this._endIx;
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x0002ED90 File Offset: 0x0002CF90
		public Record GetNext()
		{
			if (this._nextIndex >= this._list.Count)
			{
				throw new Exception("Attempt to Read past end of record stream");
			}
			this._countRead++;
			return (Record)this._list[this._nextIndex++];
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x0002EDEA File Offset: 0x0002CFEA
		public int PeekNextSid()
		{
			if (!this.HasNext())
			{
				return -1;
			}
			return (int)((Record)this._list[this._nextIndex]).Sid;
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x0002EE11 File Offset: 0x0002D011
		public Type PeekNextClass()
		{
			if (this._nextIndex >= this._list.Count)
			{
				return null;
			}
			return this._list[this._nextIndex].GetType();
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x0002EE3E File Offset: 0x0002D03E
		public int GetCountRead()
		{
			return this._countRead;
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x0002EE46 File Offset: 0x0002D046
		public int PeekNextChartSid()
		{
			if (!this.HasNext())
			{
				return -1;
			}
			while (this.PeekNextSid() == (int)StartBlockRecord.sid || this.PeekNextSid() == 2131)
			{
				this.GetNext();
			}
			return this.PeekNextSid();
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x0002EE7C File Offset: 0x0002D07C
		public void FindChartSubStream()
		{
			while (this.PeekNextSid() > -1)
			{
				Record next = this.GetNext();
				if (next.Sid == 2057 && (next as BOFRecord).Type == BOFRecordType.Chart)
				{
					this._nextIndex--;
					this._countRead--;
					return;
				}
			}
		}

		// Token: 0x040007D4 RID: 2004
		private IList _list;

		// Token: 0x040007D5 RID: 2005
		private int _nextIndex;

		// Token: 0x040007D6 RID: 2006
		private int _endIx;

		// Token: 0x040007D7 RID: 2007
		private int _countRead;
	}
}

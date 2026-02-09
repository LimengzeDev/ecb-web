using System;
using System.Collections;
using System.IO;
using NPOI.HSSF.Record;

namespace NPOI.HSSF.EventModel
{
	// Token: 0x02000167 RID: 359
	public class EventRecordFactory
	{
		// Token: 0x06000A67 RID: 2663 RVA: 0x00028CCC File Offset: 0x00026ECC
		public EventRecordFactory(IERFListener listener, ArrayList sids)
		{
			this._listener = listener;
			this._sids = sids;
			if (this._sids == null)
			{
				this._sids = null;
				return;
			}
			if (this._sids == null)
			{
				this._sids = new ArrayList();
			}
			this._sids.Sort();
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x00028D1B File Offset: 0x00026F1B
		private bool IsSidIncluded(int sid)
		{
			return this._sids == null || this._sids.BinarySearch((short)sid) >= 0;
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x00028D3F File Offset: 0x00026F3F
		private bool ProcessRecord(Record record)
		{
			return !this.IsSidIncluded((int)record.Sid) || this._listener.ProcessRecord(record);
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x00028D60 File Offset: 0x00026F60
		public void ProcessRecords(Stream in1)
		{
			Record record = null;
			RecordInputStream recordInputStream = new RecordInputStream(in1);
			while (recordInputStream.HasNextRecord)
			{
				recordInputStream.NextRecord();
				Record[] array = RecordFactory.CreateRecord(recordInputStream);
				if (array.Length > 1)
				{
					for (int i = 0; i < array.Length; i++)
					{
						if (record != null && !this.ProcessRecord(record))
						{
							return;
						}
						record = array[i];
					}
				}
				else
				{
					Record record2 = array[0];
					if (record2 != null)
					{
						if (record != null && !this.ProcessRecord(record))
						{
							return;
						}
						record = record2;
					}
				}
			}
			if (record != null)
			{
				this.ProcessRecord(record);
			}
		}

		// Token: 0x04000772 RID: 1906
		private IERFListener _listener;

		// Token: 0x04000773 RID: 1907
		private ArrayList _sids;
	}
}

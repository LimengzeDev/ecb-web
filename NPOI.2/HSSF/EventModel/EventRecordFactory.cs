using System;
using System.Collections;
using System.IO;
using NPOI.HSSF.Record;

namespace NPOI.HSSF.EventModel
{
	// Token: 0x0200027B RID: 635
	public class EventRecordFactory
	{
		// Token: 0x06001700 RID: 5888 RVA: 0x0003EA58 File Offset: 0x0003CC58
		public EventRecordFactory(ERFListener listener, ArrayList sids)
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

		// Token: 0x06001701 RID: 5889 RVA: 0x0003EAA7 File Offset: 0x0003CCA7
		private bool IsSidIncluded(int sid)
		{
			return this._sids == null || this._sids.BinarySearch((short)sid) >= 0;
		}

		// Token: 0x06001702 RID: 5890 RVA: 0x0003EACB File Offset: 0x0003CCCB
		private bool ProcessRecord(Record record)
		{
			return !this.IsSidIncluded((int)record.Sid) || this._listener.ProcessRecord(record);
		}

		// Token: 0x06001703 RID: 5891 RVA: 0x0003EAEC File Offset: 0x0003CCEC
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

		// Token: 0x04000A18 RID: 2584
		private ERFListener _listener;

		// Token: 0x04000A19 RID: 2585
		private ArrayList _sids;
	}
}

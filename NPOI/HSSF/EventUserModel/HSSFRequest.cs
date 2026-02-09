using System;
using System.Collections;
using NPOI.HSSF.Record;

namespace NPOI.HSSF.EventUserModel
{
	// Token: 0x02000176 RID: 374
	public class HSSFRequest
	{
		// Token: 0x06000B4B RID: 2891 RVA: 0x0002B2F4 File Offset: 0x000294F4
		public HSSFRequest()
		{
			this.records = new Hashtable(50);
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x0002B30C File Offset: 0x0002950C
		public void AddListener(IHSSFListener lsnr, short sid)
		{
			object obj = this.records[sid];
			IList list;
			if (obj != null)
			{
				list = (IList)obj;
				return;
			}
			list = new ArrayList(1);
			list.Add(lsnr);
			this.records[sid] = list;
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x0002B35C File Offset: 0x0002955C
		public void AddListenerForAllRecords(IHSSFListener lsnr)
		{
			short[] allKnownRecordSIDs = RecordFactory.GetAllKnownRecordSIDs();
			for (int i = 0; i < allKnownRecordSIDs.Length; i++)
			{
				this.AddListener(lsnr, allKnownRecordSIDs[i]);
			}
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x0002B388 File Offset: 0x00029588
		public short ProcessRecord(Record rec)
		{
			object obj = this.records[rec.Sid];
			short num = 0;
			if (obj != null)
			{
				IList list = (IList)obj;
				for (int i = 0; i < list.Count; i++)
				{
					object obj2 = list[i];
					if (obj2 is AbortableHSSFListener)
					{
						AbortableHSSFListener abortableHSSFListener = (AbortableHSSFListener)obj2;
						num = abortableHSSFListener.AbortableProcessRecord(rec);
						if (num != 0)
						{
							break;
						}
					}
					else
					{
						IHSSFListener ihssflistener = (IHSSFListener)obj2;
						ihssflistener.ProcessRecord(rec);
					}
				}
			}
			return num;
		}

		// Token: 0x04000798 RID: 1944
		private Hashtable records;
	}
}

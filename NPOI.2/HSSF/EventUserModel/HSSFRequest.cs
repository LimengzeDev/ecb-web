using System;
using System.Collections;
using NPOI.HSSF.Record;

namespace NPOI.HSSF.EventUserModel
{
	// Token: 0x020003B1 RID: 945
	public class HSSFRequest
	{
		// Token: 0x0600224A RID: 8778 RVA: 0x0006421A File Offset: 0x0006241A
		public HSSFRequest()
		{
			this.records = new Hashtable(50);
		}

		// Token: 0x0600224B RID: 8779 RVA: 0x00064230 File Offset: 0x00062430
		public void AddListener(HSSFListener lsnr, short sid)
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

		// Token: 0x0600224C RID: 8780 RVA: 0x00064280 File Offset: 0x00062480
		public void AddListenerForAllRecords(HSSFListener lsnr)
		{
			short[] allKnownRecordSIDs = RecordFactory.GetAllKnownRecordSIDs();
			for (int i = 0; i < allKnownRecordSIDs.Length; i++)
			{
				this.AddListener(lsnr, allKnownRecordSIDs[i]);
			}
		}

		// Token: 0x0600224D RID: 8781 RVA: 0x000642AC File Offset: 0x000624AC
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
						num = abortableHSSFListener.abortableProcessRecord(rec);
						if (num != 0)
						{
							break;
						}
					}
					else
					{
						HSSFListener hssflistener = (HSSFListener)obj2;
						hssflistener.ProcessRecord(rec);
					}
				}
			}
			return num;
		}

		// Token: 0x0400102E RID: 4142
		private Hashtable records;
	}
}

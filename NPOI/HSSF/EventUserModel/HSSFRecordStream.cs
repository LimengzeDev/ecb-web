using System;
using System.Collections;
using NPOI.HSSF.Record;
using NPOI.Util;

namespace NPOI.HSSF.EventUserModel
{
	// Token: 0x02000175 RID: 373
	public class HSSFRecordStream
	{
		// Token: 0x06000B47 RID: 2887 RVA: 0x0002B0C1 File Offset: 0x000292C1
		public HSSFRecordStream(RecordInputStream inp)
		{
			this.in1 = inp;
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x0002B0DC File Offset: 0x000292DC
		public Record NextRecord()
		{
			Record record = null;
			while (record == null && !this.complete)
			{
				record = this.GetBonusRecord();
				if (record == null)
				{
					record = this.GetNextRecord();
				}
			}
			return record;
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x0002B10C File Offset: 0x0002930C
		private Record GetBonusRecord()
		{
			if (this.bonusRecords != null)
			{
				Record result = (Record)this.bonusRecords[0];
				this.bonusRecords.RemoveAt(0);
				if (this.bonusRecords.Count == 0)
				{
					this.bonusRecords = null;
				}
				return result;
			}
			return null;
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x0002B158 File Offset: 0x00029358
		private Record GetNextRecord()
		{
			Record result = null;
			if (this.in1.HasNextRecord)
			{
				this.in1.NextRecord();
				short sid = this.in1.Sid;
				if (sid == 0)
				{
					return null;
				}
				if (this.rec != null && sid != 60)
				{
					result = this.rec;
				}
				if (sid != 60)
				{
					Record[] array = RecordFactory.CreateRecord(this.in1);
					if (array.Length > 1)
					{
						this.bonusRecords = new ArrayList(array.Length - 1);
						for (int i = 0; i < array.Length - 1; i++)
						{
							this.bonusRecords.Add(array[i]);
						}
					}
					this.rec = array[array.Length - 1];
				}
				else
				{
					Record[] array2 = RecordFactory.CreateRecord(this.in1);
					ContinueRecord continueRecord = (ContinueRecord)array2[0];
					if (this.lastRec is ObjRecord || this.lastRec is TextObjectRecord)
					{
						this.lastDrawingRecord.ProcessContinueRecord(continueRecord.Data);
						this.rec = this.lastDrawingRecord;
					}
					else if (this.lastRec is DrawingGroupRecord)
					{
						((DrawingGroupRecord)this.lastRec).ProcessContinueRecord(continueRecord.Data);
						this.rec = this.lastRec;
					}
					else if (!(this.rec is UnknownRecord))
					{
						throw new RecordFormatException("Records should handle ContinueRecord internally. Should not see this exception");
					}
				}
				this.lastRec = this.rec;
				if (this.rec is DrawingRecord)
				{
					this.lastDrawingRecord = (DrawingRecord)this.rec;
				}
			}
			else
			{
				this.hitEOS = true;
			}
			if (this.hitEOS)
			{
				this.complete = true;
				if (this.rec != null)
				{
					result = this.rec;
					this.rec = null;
				}
			}
			return result;
		}

		// Token: 0x04000791 RID: 1937
		private RecordInputStream in1;

		// Token: 0x04000792 RID: 1938
		private bool hitEOS;

		// Token: 0x04000793 RID: 1939
		private bool complete;

		// Token: 0x04000794 RID: 1940
		private ArrayList bonusRecords;

		// Token: 0x04000795 RID: 1941
		private Record rec;

		// Token: 0x04000796 RID: 1942
		private Record lastRec;

		// Token: 0x04000797 RID: 1943
		private DrawingRecord lastDrawingRecord = new DrawingRecord();
	}
}

using System;
using System.Collections;
using NPOI.HSSF.Record;

namespace NPOI.HSSF.EventUserModel
{
	// Token: 0x02000404 RID: 1028
	public class HSSFRecordStream
	{
		// Token: 0x06002515 RID: 9493 RVA: 0x00070391 File Offset: 0x0006E591
		public HSSFRecordStream(RecordInputStream inp)
		{
			this.in1 = inp;
		}

		// Token: 0x06002516 RID: 9494 RVA: 0x000703AC File Offset: 0x0006E5AC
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

		// Token: 0x06002517 RID: 9495 RVA: 0x000703DC File Offset: 0x0006E5DC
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

		// Token: 0x06002518 RID: 9496 RVA: 0x00070428 File Offset: 0x0006E628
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

		// Token: 0x04001259 RID: 4697
		private RecordInputStream in1;

		// Token: 0x0400125A RID: 4698
		private bool hitEOS;

		// Token: 0x0400125B RID: 4699
		private bool complete;

		// Token: 0x0400125C RID: 4700
		private ArrayList bonusRecords;

		// Token: 0x0400125D RID: 4701
		private Record rec;

		// Token: 0x0400125E RID: 4702
		private Record lastRec;

		// Token: 0x0400125F RID: 4703
		private DrawingRecord lastDrawingRecord = new DrawingRecord();
	}
}

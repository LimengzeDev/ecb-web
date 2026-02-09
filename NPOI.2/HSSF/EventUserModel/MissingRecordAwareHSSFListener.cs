using System;
using NPOI.HSSF.EventUserModel.DummyRecord;
using NPOI.HSSF.Record;

namespace NPOI.HSSF.EventUserModel
{
	// Token: 0x020002DA RID: 730
	public class MissingRecordAwareHSSFListener : HSSFListener
	{
		// Token: 0x06001AA4 RID: 6820 RVA: 0x0004AE7D File Offset: 0x0004907D
		public MissingRecordAwareHSSFListener(HSSFListener listener)
		{
			this.ResetCounts();
			this.childListener = listener;
		}

		// Token: 0x06001AA5 RID: 6821 RVA: 0x0004AE94 File Offset: 0x00049094
		public void ProcessRecord(Record record)
		{
			CellValueRecordInterface[] array = null;
			int num;
			int num2;
			if (record is CellValueRecordInterface)
			{
				CellValueRecordInterface cellValueRecordInterface = (CellValueRecordInterface)record;
				num = cellValueRecordInterface.Row;
				num2 = cellValueRecordInterface.Column;
			}
			else
			{
				num = -1;
				num2 = -1;
				short sid = record.Sid;
				if (sid <= 190)
				{
					if (sid != 28)
					{
						switch (sid)
						{
						case 189:
						{
							MulRKRecord mrk = (MulRKRecord)record;
							array = RecordFactory.ConvertRKRecords(mrk);
							break;
						}
						case 190:
						{
							MulBlankRecord mbk = (MulBlankRecord)record;
							array = RecordFactory.ConvertBlankRecords(mbk);
							break;
						}
						}
					}
					else
					{
						NoteRecord noteRecord = (NoteRecord)record;
						num = noteRecord.Row;
						num2 = noteRecord.Column;
					}
				}
				else if (sid != 520)
				{
					if (sid == 1212)
					{
						this.childListener.ProcessRecord(record);
						return;
					}
					if (sid == 2057)
					{
						BOFRecord bofrecord = (BOFRecord)record;
						if (bofrecord.Type == 5 || bofrecord.Type == 16)
						{
							this.ResetCounts();
						}
					}
				}
				else
				{
					RowRecord rowRecord = (RowRecord)record;
					if (this.lastRowRow + 1 < rowRecord.RowNumber)
					{
						for (int i = this.lastRowRow + 1; i < rowRecord.RowNumber; i++)
						{
							MissingRowDummyRecord record2 = new MissingRowDummyRecord(i);
							this.childListener.ProcessRecord(record2);
						}
					}
					this.lastRowRow = rowRecord.RowNumber;
				}
			}
			if (array != null && array.Length > 0)
			{
				num = array[0].Row;
				num2 = array[0].Column;
			}
			if (num != this.lastCellRow && this.lastCellRow > -1)
			{
				for (int j = this.lastCellRow; j < num; j++)
				{
					int lastColumnNumber = -1;
					if (j == this.lastCellRow)
					{
						lastColumnNumber = this.lastCellColumn;
					}
					this.childListener.ProcessRecord(new LastCellOfRowDummyRecord(j, lastColumnNumber));
				}
			}
			if (this.lastCellRow != -1 && this.lastCellColumn != -1 && num == -1)
			{
				this.childListener.ProcessRecord(new LastCellOfRowDummyRecord(this.lastCellRow, this.lastCellColumn));
				this.lastCellRow = -1;
				this.lastCellColumn = -1;
			}
			if (num != this.lastCellRow)
			{
				this.lastCellColumn = -1;
			}
			if (this.lastCellColumn != num2 - 1)
			{
				for (int k = this.lastCellColumn + 1; k < num2; k++)
				{
					this.childListener.ProcessRecord(new MissingCellDummyRecord(num, k));
				}
			}
			if (array != null && array.Length > 0)
			{
				num2 = array[array.Length - 1].Column;
			}
			if (num2 != -1)
			{
				this.lastCellColumn = num2;
				this.lastCellRow = num;
			}
			if (array != null && array.Length > 0)
			{
				foreach (CellValueRecordInterface cellValueRecordInterface2 in array)
				{
					this.childListener.ProcessRecord((Record)cellValueRecordInterface2);
				}
				return;
			}
			this.childListener.ProcessRecord(record);
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x0004B14A File Offset: 0x0004934A
		private void ResetCounts()
		{
			this.lastRowRow = -1;
			this.lastCellRow = -1;
			this.lastCellColumn = -1;
		}

		// Token: 0x04000CA2 RID: 3234
		private HSSFListener childListener;

		// Token: 0x04000CA3 RID: 3235
		private int lastRowRow;

		// Token: 0x04000CA4 RID: 3236
		private int lastCellRow;

		// Token: 0x04000CA5 RID: 3237
		private int lastCellColumn;
	}
}

using System;
using NPOI.HSSF.EventUserModel.DummyRecord;
using NPOI.HSSF.Record;

namespace NPOI.HSSF.EventUserModel
{
	// Token: 0x02000178 RID: 376
	public class MissingRecordAwareHSSFListener : IHSSFListener
	{
		// Token: 0x06000B53 RID: 2899 RVA: 0x0002B427 File Offset: 0x00029627
		public MissingRecordAwareHSSFListener(IHSSFListener listener)
		{
			this.ResetCounts();
			this.childListener = listener;
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x0002B43C File Offset: 0x0002963C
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
				if (record is StringRecord)
				{
					this.childListener.ProcessRecord(record);
					return;
				}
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
						if (bofrecord.Type == BOFRecordType.Workbook || bofrecord.Type == BOFRecordType.Worksheet)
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

		// Token: 0x06000B55 RID: 2901 RVA: 0x0002B707 File Offset: 0x00029907
		private void ResetCounts()
		{
			this.lastRowRow = -1;
			this.lastCellRow = -1;
			this.lastCellColumn = -1;
		}

		// Token: 0x04000799 RID: 1945
		private IHSSFListener childListener;

		// Token: 0x0400079A RID: 1946
		private int lastRowRow;

		// Token: 0x0400079B RID: 1947
		private int lastCellRow;

		// Token: 0x0400079C RID: 1948
		private int lastCellColumn;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.SS.Formula;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x020001A8 RID: 424
	public class RowRecordsAggregate : RecordAggregate
	{
		// Token: 0x06000E05 RID: 3589 RVA: 0x00036FAB File Offset: 0x000351AB
		public RowRecordsAggregate() : this(SharedValueManager.CreateEmpty())
		{
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x00036FB8 File Offset: 0x000351B8
		public CellValueRecordInterface[] GetValueRecords()
		{
			return this._valuesAgg.GetValueRecords();
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x00036FC5 File Offset: 0x000351C5
		private RowRecordsAggregate(SharedValueManager svm)
		{
			this._rowRecords = new SortedList();
			this._valuesAgg = new ValueRecordsAggregate();
			this._unknownRecords = new List<Record>();
			this._sharedValueManager = svm;
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x00037004 File Offset: 0x00035204
		private int VisitRowRecordsForBlock(int blockIndex, RecordVisitor rv)
		{
			int num = blockIndex * 32;
			int num2 = num + 32;
			IEnumerator enumerator = this._rowRecords.Values.GetEnumerator();
			int num3 = 0;
			while (num3 < num && enumerator.MoveNext())
			{
				num3++;
			}
			int num4 = 0;
			while (enumerator.MoveNext() && num3++ < num2)
			{
				Record record = (Record)enumerator.Current;
				num4 += record.RecordSize;
				rv.VisitRecord(record);
			}
			return num4;
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x00037078 File Offset: 0x00035278
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			PositionTrackingVisitor positionTrackingVisitor = new PositionTrackingVisitor(rv, 0);
			int rowBlockCount = this.RowBlockCount;
			for (int i = 0; i < rowBlockCount; i++)
			{
				int num = 0;
				int num2 = this.VisitRowRecordsForBlock(i, rv);
				num += num2;
				int startRowNumberForBlock = this.GetStartRowNumberForBlock(i);
				int endRowNumberForBlock = this.GetEndRowNumberForBlock(i);
				DBCellRecord dbcellRecord = new DBCellRecord();
				int num3 = num2 - 20;
				for (int j = startRowNumberForBlock; j <= endRowNumberForBlock; j++)
				{
					if (this._valuesAgg.RowHasCells(j))
					{
						positionTrackingVisitor.Position = 0;
						this._valuesAgg.VisitCellsForRow(j, positionTrackingVisitor);
						int position = positionTrackingVisitor.Position;
						num += position;
						dbcellRecord.AddCellOffset((short)num3);
						num3 = position;
					}
				}
				dbcellRecord.RowOffset = num;
				rv.VisitRecord(dbcellRecord);
			}
			for (int k = 0; k < this._unknownRecords.Count; k++)
			{
				rv.VisitRecord(this._unknownRecords[k]);
			}
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x00037168 File Offset: 0x00035368
		public RowRecordsAggregate(RecordStream rs, SharedValueManager svm) : this(svm)
		{
			while (rs.HasNext())
			{
				Record next = rs.GetNext();
				short sid = next.Sid;
				if (sid != 81)
				{
					if (sid != 215)
					{
						if (sid == 520)
						{
							this.InsertRow((RowRecord)next);
						}
						else if (next is UnknownRecord)
						{
							this.AddUnknownRecord((UnknownRecord)next);
							while (rs.PeekNextSid() == 60)
							{
								this.AddUnknownRecord(rs.GetNext());
							}
						}
						else if (next is MulBlankRecord)
						{
							this._valuesAgg.AddMultipleBlanks((MulBlankRecord)next);
						}
						else if (!(next is CellValueRecordInterface))
						{
							if (next.Sid != 4197)
							{
								throw new InvalidOperationException("Unexpected record type (" + next.GetType().Name + ")");
							}
							this.AddUnknownRecord(next);
						}
						else
						{
							this._valuesAgg.Construct((CellValueRecordInterface)next, rs, svm);
						}
					}
				}
				else
				{
					this.AddUnknownRecord(next);
				}
			}
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x00037269 File Offset: 0x00035469
		private void AddUnknownRecord(Record rec)
		{
			this._unknownRecords.Add(rec);
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x00037278 File Offset: 0x00035478
		public void InsertRow(RowRecord row)
		{
			this._rowRecords[row.RowNumber] = row;
			this._rowRecordValues = null;
			if (row.RowNumber < this.firstrow || this.firstrow == -1)
			{
				this.firstrow = row.RowNumber;
			}
			if (row.RowNumber > this.lastrow || this.lastrow == -1)
			{
				this.lastrow = row.RowNumber;
			}
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x000372EC File Offset: 0x000354EC
		public void RemoveRow(RowRecord row)
		{
			int rowNumber = row.RowNumber;
			this._valuesAgg.RemoveAllCellsValuesForRow(rowNumber);
			int num = rowNumber;
			RowRecord rowRecord = (RowRecord)this._rowRecords[num];
			this._rowRecords.Remove(num);
			if (rowRecord == null)
			{
				throw new Exception("Invalid row index (" + num + ")");
			}
			if (row != rowRecord)
			{
				this._rowRecords[num] = rowRecord;
				throw new Exception("Attempt to remove row that does not belong to this sheet");
			}
			this._rowRecordValues = null;
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x0003737C File Offset: 0x0003557C
		public void InsertCell(CellValueRecordInterface cvRec)
		{
			this._valuesAgg.InsertCell(cvRec);
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x0003738A File Offset: 0x0003558A
		public void RemoveCell(CellValueRecordInterface cvRec)
		{
			if (cvRec is FormulaRecordAggregate)
			{
				((FormulaRecordAggregate)cvRec).NotifyFormulaChanging();
			}
			this._valuesAgg.RemoveCell(cvRec);
		}

		// Token: 0x06000E10 RID: 3600 RVA: 0x000373AB File Offset: 0x000355AB
		public RowRecord GetRow(int rowIndex)
		{
			if (rowIndex < 0 || rowIndex > 65535)
			{
				throw new ArgumentException("The row number must be between 0 and 65535");
			}
			return (RowRecord)this._rowRecords[rowIndex];
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x000373DC File Offset: 0x000355DC
		public FormulaRecordAggregate CreateFormula(int row, int col)
		{
			return new FormulaRecordAggregate(new FormulaRecord
			{
				Row = row,
				Column = (int)((short)col)
			}, null, this._sharedValueManager);
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000E12 RID: 3602 RVA: 0x0003740B File Offset: 0x0003560B
		public int PhysicalNumberOfRows
		{
			get
			{
				return this._rowRecords.Count;
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000E13 RID: 3603 RVA: 0x00037418 File Offset: 0x00035618
		public int FirstRowNum
		{
			get
			{
				return this.firstrow;
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000E14 RID: 3604 RVA: 0x00037420 File Offset: 0x00035620
		public int LastRowNum
		{
			get
			{
				return this.lastrow;
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000E15 RID: 3605 RVA: 0x00037428 File Offset: 0x00035628
		public int RowBlockCount
		{
			get
			{
				int num = this._rowRecords.Count / 32;
				if (this._rowRecords.Count % 32 != 0)
				{
					num++;
				}
				return num;
			}
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x00037459 File Offset: 0x00035659
		public int GetRowBlockSize(int block)
		{
			return 20 * this.GetRowCountForBlock(block);
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x00037468 File Offset: 0x00035668
		public int GetRowCountForBlock(int block)
		{
			int num = block * 32;
			int num2 = num + 32 - 1;
			if (num2 >= this._rowRecords.Count)
			{
				num2 = this._rowRecords.Count - 1;
			}
			return num2 - num + 1;
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x000374A4 File Offset: 0x000356A4
		public int GetStartRowNumberForBlock(int block)
		{
			int num = block * 32;
			if (this._rowRecordValues == null)
			{
				this._rowRecordValues = new RowRecord[this._rowRecords.Count];
				this._rowRecords.Values.CopyTo(this._rowRecordValues, 0);
			}
			int rowNumber;
			try
			{
				rowNumber = this._rowRecordValues[num].RowNumber;
			}
			catch (IndexOutOfRangeException)
			{
				throw new Exception("Did not find start row for block " + block);
			}
			return rowNumber;
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x00037524 File Offset: 0x00035724
		public int GetEndRowNumberForBlock(int block)
		{
			int num = (block + 1) * 32 - 1;
			if (num >= this._rowRecords.Count)
			{
				num = this._rowRecords.Count - 1;
			}
			if (this._rowRecordValues == null)
			{
				this._rowRecordValues = new RowRecord[this._rowRecords.Count];
				this._rowRecords.Values.CopyTo(this._rowRecordValues, 0);
			}
			int rowNumber;
			try
			{
				rowNumber = this._rowRecordValues[num].RowNumber;
			}
			catch (IndexOutOfRangeException)
			{
				throw new Exception("Did not find end row for block " + block);
			}
			return rowNumber;
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x000375C4 File Offset: 0x000357C4
		public IEnumerator GetEnumerator()
		{
			return this._rowRecords.Values.GetEnumerator();
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x000375D8 File Offset: 0x000357D8
		public int FindStartOfRowOutlineGroup(int row)
		{
			RowRecord row2 = this.GetRow(row);
			int outlineLevel = (int)row2.OutlineLevel;
			int num = row;
			while (this.GetRow(num) != null)
			{
				row2 = this.GetRow(num);
				if ((int)row2.OutlineLevel < outlineLevel)
				{
					return num + 1;
				}
				num--;
			}
			return num + 1;
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x00037620 File Offset: 0x00035820
		public int FindEndOfRowOutlineGroup(int row)
		{
			int outlineLevel = (int)this.GetRow(row).OutlineLevel;
			int num = row;
			while (num < this.LastRowNum && this.GetRow(num) != null && (int)this.GetRow(num).OutlineLevel >= outlineLevel)
			{
				num++;
			}
			return num - 1;
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x00037668 File Offset: 0x00035868
		public int WriteHidden(RowRecord rowRecord, int row, bool hidden)
		{
			int outlineLevel = (int)rowRecord.OutlineLevel;
			while (rowRecord != null && (int)this.GetRow(row).OutlineLevel >= outlineLevel)
			{
				rowRecord.ZeroHeight = hidden;
				row++;
				rowRecord = this.GetRow(row);
			}
			return row - 1;
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x000376A8 File Offset: 0x000358A8
		public void CollapseRow(int rowNumber)
		{
			int num = this.FindStartOfRowOutlineGroup(rowNumber);
			RowRecord row = this.GetRow(num);
			int num2 = this.WriteHidden(row, num, true);
			if (this.GetRow(num2 + 1) != null)
			{
				this.GetRow(num2 + 1).Colapsed = true;
				return;
			}
			RowRecord rowRecord = RowRecordsAggregate.CreateRow(num2 + 1);
			rowRecord.Colapsed = true;
			this.InsertRow(rowRecord);
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x00037704 File Offset: 0x00035904
		public DimensionsRecord CreateDimensions()
		{
			return new DimensionsRecord
			{
				FirstRow = this.firstrow,
				LastRow = this.lastrow,
				FirstCol = this._valuesAgg.FirstCellNum,
				LastCol = this._valuesAgg.LastCellNum
			};
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x00037752 File Offset: 0x00035952
		public static RowRecord CreateRow(int rowNumber)
		{
			return new RowRecord(rowNumber);
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x0003775C File Offset: 0x0003595C
		public IndexRecord CreateIndexRecord(int indexRecordOffset, int sizeOfInitialSheetRecords, int offsetDefaultColWidth)
		{
			IndexRecord indexRecord = new IndexRecord();
			indexRecord.FirstRow = this.firstrow;
			indexRecord.LastRowAdd1 = this.lastrow + 1;
			int rowBlockCount = this.RowBlockCount;
			int recordSizeForBlockCount = IndexRecord.GetRecordSizeForBlockCount(rowBlockCount);
			int num = indexRecordOffset + recordSizeForBlockCount + sizeOfInitialSheetRecords;
			for (int i = 0; i < rowBlockCount; i++)
			{
				num += this.GetRowBlockSize(i);
				num += this._valuesAgg.GetRowCellBlockSize(this.GetStartRowNumberForBlock(i), this.GetEndRowNumberForBlock(i));
				indexRecord.AddDbcell(num);
				num += 8 + this.GetRowCountForBlock(i) * 2;
			}
			return indexRecord;
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x000377F0 File Offset: 0x000359F0
		public bool IsRowGroupCollapsed(int row)
		{
			int rowIndex = this.FindEndOfRowOutlineGroup(row) + 1;
			return this.GetRow(rowIndex) != null && this.GetRow(rowIndex).Colapsed;
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x00037820 File Offset: 0x00035A20
		public void ExpandRow(int rowNumber)
		{
			if (rowNumber == -1)
			{
				return;
			}
			if (!this.IsRowGroupCollapsed(rowNumber))
			{
				return;
			}
			int num = this.FindStartOfRowOutlineGroup(rowNumber);
			RowRecord row = this.GetRow(num);
			int num2 = this.FindEndOfRowOutlineGroup(rowNumber);
			if (!this.IsRowGroupHiddenByParent(rowNumber))
			{
				for (int i = num; i <= num2; i++)
				{
					if (row.OutlineLevel == this.GetRow(i).OutlineLevel)
					{
						this.GetRow(i).ZeroHeight = false;
					}
					else if (!this.IsRowGroupCollapsed(i))
					{
						this.GetRow(i).ZeroHeight = false;
					}
				}
			}
			this.GetRow(num2 + 1).Colapsed = false;
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x000378BB File Offset: 0x00035ABB
		public void UpdateFormulasAfterRowShift(FormulaShifter formulaShifter, int currentExternSheetIndex)
		{
			this._valuesAgg.UpdateFormulasAfterRowShift(formulaShifter, currentExternSheetIndex);
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x000378CC File Offset: 0x00035ACC
		public bool IsRowGroupHiddenByParent(int row)
		{
			int num = this.FindEndOfRowOutlineGroup(row);
			int num2;
			bool result;
			if (this.GetRow(num + 1) == null)
			{
				num2 = 0;
				result = false;
			}
			else
			{
				num2 = (int)this.GetRow(num + 1).OutlineLevel;
				result = this.GetRow(num + 1).ZeroHeight;
			}
			int num3 = this.FindStartOfRowOutlineGroup(row);
			int num4;
			bool result2;
			if (num3 - 1 < 0 || this.GetRow(num3 - 1) == null)
			{
				num4 = 0;
				result2 = false;
			}
			else
			{
				num4 = (int)this.GetRow(num3 - 1).OutlineLevel;
				result2 = this.GetRow(num3 - 1).ZeroHeight;
			}
			if (num2 > num4)
			{
				return result;
			}
			return result2;
		}

		// Token: 0x0400084C RID: 2124
		private int firstrow = -1;

		// Token: 0x0400084D RID: 2125
		private int lastrow = -1;

		// Token: 0x0400084E RID: 2126
		private SortedList _rowRecords;

		// Token: 0x0400084F RID: 2127
		private ValueRecordsAggregate _valuesAgg;

		// Token: 0x04000850 RID: 2128
		private List<Record> _unknownRecords;

		// Token: 0x04000851 RID: 2129
		private SharedValueManager _sharedValueManager;

		// Token: 0x04000852 RID: 2130
		private RowRecord[] _rowRecordValues;
	}
}

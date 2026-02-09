using System;
using System.Collections;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Formula;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x0200033A RID: 826
	public class RowRecordsAggregate : RecordAggregate
	{
		// Token: 0x06001EF3 RID: 7923 RVA: 0x000591F3 File Offset: 0x000573F3
		public RowRecordsAggregate() : this(SharedValueManager.EMPTY)
		{
		}

		// Token: 0x06001EF4 RID: 7924 RVA: 0x00059200 File Offset: 0x00057400
		public override void Dispose()
		{
			this._rowRecords = null;
			this._unknownRecords = null;
			this._valuesAgg.Dispose();
			this._sharedValueManager.Dispose();
		}

		// Token: 0x06001EF5 RID: 7925 RVA: 0x00059226 File Offset: 0x00057426
		public CellValueRecordInterface[] GetValueRecords()
		{
			return this._valuesAgg.GetValueRecords();
		}

		// Token: 0x06001EF6 RID: 7926 RVA: 0x00059233 File Offset: 0x00057433
		private RowRecordsAggregate(SharedValueManager svm)
		{
			this._rowRecords = new SortedList();
			this._valuesAgg = new ValueRecordsAggregate();
			this._unknownRecords = new ArrayList();
			this._sharedValueManager = svm;
		}

		// Token: 0x06001EF7 RID: 7927 RVA: 0x0005926C File Offset: 0x0005746C
		private int VisitRowRecordsForBlock(int blockIndex, RecordVisitor rv)
		{
			int num = blockIndex * DBCellRecord.BLOCK_SIZE;
			int num2 = num + DBCellRecord.BLOCK_SIZE;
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

		// Token: 0x06001EF8 RID: 7928 RVA: 0x000592E8 File Offset: 0x000574E8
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
				int num3 = num2 - RowRecord.ENCODED_SIZE;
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
				rv.VisitRecord((Record)this._unknownRecords[k]);
			}
		}

		// Token: 0x06001EF9 RID: 7929 RVA: 0x000593E0 File Offset: 0x000575E0
		public RowRecordsAggregate(RecordStream rs, SharedValueManager svm) : this(svm)
		{
			while (rs.HasNext())
			{
				Record next = rs.GetNext();
				short sid = next.Sid;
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
					else
					{
						if (!(next is CellValueRecordInterface))
						{
							throw new InvalidOperationException("Unexpected record type (" + next.GetType().Name + ")");
						}
						this._valuesAgg.Construct((CellValueRecordInterface)next, rs, svm);
					}
				}
			}
		}

		// Token: 0x06001EFA RID: 7930 RVA: 0x000594BA File Offset: 0x000576BA
		private void AddUnknownRecord(Record rec)
		{
			this._unknownRecords.Add(rec);
		}

		// Token: 0x06001EFB RID: 7931 RVA: 0x000594CC File Offset: 0x000576CC
		public void InsertRow(RowRecord row)
		{
			this._rowRecords[row.RowNumber] = row;
			if (row.RowNumber < this.firstrow)
			{
				this.firstrow = row.RowNumber;
			}
			if (row.RowNumber > this.lastrow || this.lastrow == -1)
			{
				this.lastrow = row.RowNumber;
			}
		}

		// Token: 0x06001EFC RID: 7932 RVA: 0x00059530 File Offset: 0x00057730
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
		}

		// Token: 0x06001EFD RID: 7933 RVA: 0x000595B9 File Offset: 0x000577B9
		public void InsertCell(CellValueRecordInterface cvRec)
		{
			this._valuesAgg.InsertCell(cvRec);
		}

		// Token: 0x06001EFE RID: 7934 RVA: 0x000595C7 File Offset: 0x000577C7
		public void RemoveCell(CellValueRecordInterface cvRec)
		{
			this._valuesAgg.RemoveCell(cvRec);
		}

		// Token: 0x06001EFF RID: 7935 RVA: 0x000595D5 File Offset: 0x000577D5
		public RowRecord GetRow(int rowIndex)
		{
			if (rowIndex < 0 || rowIndex > 65535)
			{
				throw new ArgumentException("The row number must be between 0 and 65535");
			}
			return (RowRecord)this._rowRecords[rowIndex];
		}

		// Token: 0x06001F00 RID: 7936 RVA: 0x00059604 File Offset: 0x00057804
		public FormulaRecordAggregate CreateFormula(int row, int col)
		{
			return new FormulaRecordAggregate(new FormulaRecord
			{
				Row = row,
				Column = (int)((short)col)
			}, null, this._sharedValueManager);
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06001F01 RID: 7937 RVA: 0x00059633 File Offset: 0x00057833
		public int PhysicalNumberOfRows
		{
			get
			{
				return this._rowRecords.Count;
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06001F02 RID: 7938 RVA: 0x00059640 File Offset: 0x00057840
		public int FirstRowNum
		{
			get
			{
				return this.firstrow;
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06001F03 RID: 7939 RVA: 0x00059648 File Offset: 0x00057848
		public int LastRowNum
		{
			get
			{
				return this.lastrow;
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06001F04 RID: 7940 RVA: 0x00059650 File Offset: 0x00057850
		public int RowBlockCount
		{
			get
			{
				int num = this._rowRecords.Count / DBCellRecord.BLOCK_SIZE;
				if (this._rowRecords.Count % DBCellRecord.BLOCK_SIZE != 0)
				{
					num++;
				}
				return num;
			}
		}

		// Token: 0x06001F05 RID: 7941 RVA: 0x00059687 File Offset: 0x00057887
		public int GetRowBlockSize(int block)
		{
			return 20 * this.GetRowCountForBlock(block);
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x00059694 File Offset: 0x00057894
		public int GetRowCountForBlock(int block)
		{
			int num = block * DBCellRecord.BLOCK_SIZE;
			int num2 = num + DBCellRecord.BLOCK_SIZE - 1;
			if (num2 >= this._rowRecords.Count)
			{
				num2 = this._rowRecords.Count - 1;
			}
			return num2 - num + 1;
		}

		// Token: 0x06001F07 RID: 7943 RVA: 0x000596D4 File Offset: 0x000578D4
		public int GetStartRowNumberForBlock(int block)
		{
			int num = block * DBCellRecord.BLOCK_SIZE;
			IEnumerator enumerator = this._rowRecords.Values.GetEnumerator();
			RowRecord rowRecord = null;
			for (int i = 0; i <= num; i++)
			{
				enumerator.MoveNext();
				rowRecord = (RowRecord)enumerator.Current;
			}
			return rowRecord.RowNumber;
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x00059724 File Offset: 0x00057924
		public int GetEndRowNumberForBlock(int block)
		{
			int num = (block + 1) * DBCellRecord.BLOCK_SIZE - 1;
			if (num >= this._rowRecords.Count)
			{
				num = this._rowRecords.Count - 1;
			}
			IEnumerator enumerator = this._rowRecords.Values.GetEnumerator();
			RowRecord rowRecord = null;
			for (int i = 0; i <= num; i++)
			{
				enumerator.MoveNext();
				rowRecord = (RowRecord)enumerator.Current;
			}
			return rowRecord.RowNumber;
		}

		// Token: 0x06001F09 RID: 7945 RVA: 0x00059791 File Offset: 0x00057991
		public IEnumerator GetEnumerator()
		{
			return this._rowRecords.Values.GetEnumerator();
		}

		// Token: 0x06001F0A RID: 7946 RVA: 0x000597A4 File Offset: 0x000579A4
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

		// Token: 0x06001F0B RID: 7947 RVA: 0x000597EC File Offset: 0x000579EC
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

		// Token: 0x06001F0C RID: 7948 RVA: 0x00059834 File Offset: 0x00057A34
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

		// Token: 0x06001F0D RID: 7949 RVA: 0x00059874 File Offset: 0x00057A74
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

		// Token: 0x06001F0E RID: 7950 RVA: 0x000598D0 File Offset: 0x00057AD0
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

		// Token: 0x06001F0F RID: 7951 RVA: 0x0005991E File Offset: 0x00057B1E
		public static RowRecord CreateRow(int rowNumber)
		{
			return new RowRecord(rowNumber);
		}

		// Token: 0x06001F10 RID: 7952 RVA: 0x00059928 File Offset: 0x00057B28
		public IndexRecord CreateIndexRecord(int indexRecordOffset, int sizeOfInitialSheetRecords, int offsetDefaultColWidth)
		{
			IndexRecord indexRecord = new IndexRecord();
			indexRecord.FirstRow = this.firstrow;
			indexRecord.LastRowAdd1 = this.lastrow + 1;
			indexRecord.PosOfDefColWidthRecord = offsetDefaultColWidth;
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

		// Token: 0x06001F11 RID: 7953 RVA: 0x000599C0 File Offset: 0x00057BC0
		public bool IsRowGroupCollapsed(int row)
		{
			int rowIndex = this.FindEndOfRowOutlineGroup(row) + 1;
			return this.GetRow(rowIndex) != null && this.GetRow(rowIndex).Colapsed;
		}

		// Token: 0x06001F12 RID: 7954 RVA: 0x000599F0 File Offset: 0x00057BF0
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

		// Token: 0x06001F13 RID: 7955 RVA: 0x00059A8B File Offset: 0x00057C8B
		public void UpdateFormulasAfterRowShift(FormulaShifter formulaShifter, int currentExternSheetIndex)
		{
			this._valuesAgg.UpdateFormulasAfterRowShift(formulaShifter, currentExternSheetIndex);
		}

		// Token: 0x06001F14 RID: 7956 RVA: 0x00059A9C File Offset: 0x00057C9C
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

		// Token: 0x04000F01 RID: 3841
		private int firstrow;

		// Token: 0x04000F02 RID: 3842
		private int lastrow = -1;

		// Token: 0x04000F03 RID: 3843
		private SortedList _rowRecords;

		// Token: 0x04000F04 RID: 3844
		private ValueRecordsAggregate _valuesAgg;

		// Token: 0x04000F05 RID: 3845
		private IList _unknownRecords;

		// Token: 0x04000F06 RID: 3846
		private SharedValueManager _sharedValueManager;
	}
}

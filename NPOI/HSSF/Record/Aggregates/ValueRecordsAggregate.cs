using System;
using System.Collections;
using NPOI.HSSF.Model;
using NPOI.SS.Formula;
using NPOI.SS.Formula.PTG;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x020001AC RID: 428
	public class ValueRecordsAggregate
	{
		// Token: 0x06000E3B RID: 3643 RVA: 0x00037FE8 File Offset: 0x000361E8
		public ValueRecordsAggregate() : this(-1, -1, new CellValueRecordInterface[30][])
		{
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x00037FF9 File Offset: 0x000361F9
		private ValueRecordsAggregate(int firstCellIx, int lastCellIx, CellValueRecordInterface[][] pRecords)
		{
			this.firstcell = firstCellIx;
			this.lastcell = lastCellIx;
			this.records = pRecords;
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x00038024 File Offset: 0x00036224
		public void InsertCell(CellValueRecordInterface cell)
		{
			int column = cell.Column;
			int row = cell.Row;
			if (row >= this.records.Length)
			{
				CellValueRecordInterface[][] array = this.records;
				int num = array.Length * 2;
				if (num < row + 1)
				{
					num = row + 1;
				}
				this.records = new CellValueRecordInterface[num][];
				Array.Copy(array, 0, this.records, 0, array.Length);
			}
			object obj = this.records[row];
			if (obj == null)
			{
				int num2 = column + 1;
				if (num2 < 10)
				{
					num2 = 10;
				}
				obj = new CellValueRecordInterface[num2];
				this.records[row] = (CellValueRecordInterface[])obj;
			}
			CellValueRecordInterface[] array2 = (CellValueRecordInterface[])obj;
			if (column >= array2.Length)
			{
				CellValueRecordInterface[] array3 = array2;
				int num3 = array3.Length * 2;
				if (num3 < column + 1)
				{
					num3 = column + 1;
				}
				array2 = new CellValueRecordInterface[num3];
				Array.Copy(array3, 0, array2, 0, array3.Length);
				this.records[row] = array2;
			}
			array2[column] = cell;
			if (column < this.firstcell || this.firstcell == -1)
			{
				this.firstcell = column;
			}
			if (column > this.lastcell || this.lastcell == -1)
			{
				this.lastcell = column;
			}
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x00038134 File Offset: 0x00036334
		public void RemoveCell(CellValueRecordInterface cell)
		{
			if (cell == null)
			{
				throw new ArgumentException("cell must not be null");
			}
			int row = cell.Row;
			if (row >= this.records.Length)
			{
				throw new Exception("cell row is out of range");
			}
			CellValueRecordInterface[] array = this.records[row];
			if (array == null)
			{
				throw new Exception("cell row is already empty");
			}
			int column = cell.Column;
			if (column >= array.Length)
			{
				throw new Exception("cell column is out of range");
			}
			array[column] = null;
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x000381A0 File Offset: 0x000363A0
		public void RemoveAllCellsValuesForRow(int rowIndex)
		{
			if (rowIndex < 0 || rowIndex > 65535)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Specified rowIndex ",
					rowIndex,
					" is outside the allowable range (0..",
					65535,
					")"
				}));
			}
			if (rowIndex >= this.records.Length)
			{
				return;
			}
			this.records[rowIndex] = null;
		}

		// Token: 0x06000E40 RID: 3648 RVA: 0x00038210 File Offset: 0x00036410
		public CellValueRecordInterface[] GetValueRecords()
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < this.records.Length; i++)
			{
				CellValueRecordInterface[] array = this.records[i];
				if (array != null)
				{
					foreach (CellValueRecordInterface cellValueRecordInterface in array)
					{
						if (cellValueRecordInterface != null)
						{
							arrayList.Add(cellValueRecordInterface);
						}
					}
				}
			}
			return (CellValueRecordInterface[])arrayList.ToArray(typeof(CellValueRecordInterface));
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x00038278 File Offset: 0x00036478
		public int PhysicalNumberOfCells
		{
			get
			{
				int num = 0;
				for (int i = 0; i < this.records.Length; i++)
				{
					CellValueRecordInterface[] array = this.records[i];
					if (array != null)
					{
						short num2 = 0;
						while ((int)num2 < array.Length)
						{
							if (array[(int)num2] != null)
							{
								num++;
							}
							num2 += 1;
						}
					}
				}
				return num;
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x000382BF File Offset: 0x000364BF
		public int FirstCellNum
		{
			get
			{
				return this.firstcell;
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x000382C7 File Offset: 0x000364C7
		public int LastCellNum
		{
			get
			{
				return this.lastcell;
			}
		}

		// Token: 0x06000E44 RID: 3652 RVA: 0x000382D0 File Offset: 0x000364D0
		public void AddMultipleBlanks(MulBlankRecord mbr)
		{
			for (int i = 0; i < mbr.NumColumns; i++)
			{
				this.InsertCell(new BlankRecord
				{
					Column = i + mbr.FirstColumn,
					Row = mbr.Row,
					XFIndex = mbr.GetXFAt(i)
				});
			}
		}

		// Token: 0x06000E45 RID: 3653 RVA: 0x00038324 File Offset: 0x00036524
		private MulBlankRecord CreateMBR(CellValueRecordInterface[] cellValues, int startIx, int nBlank)
		{
			short[] array = new short[nBlank];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ((BlankRecord)cellValues[startIx + i]).XFIndex;
			}
			int row = cellValues[startIx].Row;
			return new MulBlankRecord(row, startIx, array);
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x0003836C File Offset: 0x0003656C
		public void Construct(CellValueRecordInterface rec, RecordStream rs, SharedValueManager sfh)
		{
			if (rec is FormulaRecord)
			{
				FormulaRecord formulaRec = (FormulaRecord)rec;
				Type left = rs.PeekNextClass();
				StringRecord stringRec;
				if (left == typeof(StringRecord))
				{
					stringRec = (StringRecord)rs.GetNext();
				}
				else
				{
					stringRec = null;
				}
				this.InsertCell(new FormulaRecordAggregate(formulaRec, stringRec, sfh));
				return;
			}
			this.InsertCell(rec);
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x000383C9 File Offset: 0x000365C9
		private static void HandleMissingSharedFormulaRecord(FormulaRecord formula)
		{
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x000383CC File Offset: 0x000365CC
		public int GetRowCellBlockSize(int startRow, int endRow)
		{
			ValueRecordsAggregate.MyEnumerator myEnumerator = new ValueRecordsAggregate.MyEnumerator(ref this.records, startRow, endRow);
			int num = 0;
			while (myEnumerator.MoveNext())
			{
				object obj = myEnumerator.Current;
				CellValueRecordInterface cellValueRecordInterface = (CellValueRecordInterface)obj;
				int row = cellValueRecordInterface.Row;
				if (row > endRow)
				{
					break;
				}
				if (row >= startRow && row <= endRow)
				{
					num += ((RecordBase)cellValueRecordInterface).RecordSize;
				}
			}
			return num;
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x00038424 File Offset: 0x00036624
		public bool RowHasCells(int row)
		{
			if (row > this.records.Length - 1)
			{
				return false;
			}
			CellValueRecordInterface[] array = this.records[row];
			if (array == null)
			{
				return false;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != null)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x00038464 File Offset: 0x00036664
		public void UpdateFormulasAfterRowShift(FormulaShifter shifter, int currentExternSheetIndex)
		{
			for (int i = 0; i < this.records.Length; i++)
			{
				CellValueRecordInterface[] array = this.records[i];
				if (array != null)
				{
					foreach (CellValueRecordInterface cellValueRecordInterface in array)
					{
						if (cellValueRecordInterface is FormulaRecordAggregate)
						{
							FormulaRecordAggregate formulaRecordAggregate = (FormulaRecordAggregate)cellValueRecordInterface;
							Ptg[] formulaTokens = formulaRecordAggregate.FormulaTokens;
							Ptg[] parsedExpression = ((FormulaRecordAggregate)cellValueRecordInterface).FormulaRecord.ParsedExpression;
							if (shifter.AdjustFormula(formulaTokens, currentExternSheetIndex))
							{
								formulaRecordAggregate.SetParsedExpression(formulaTokens);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x000384E0 File Offset: 0x000366E0
		public void VisitCellsForRow(int rowIndex, RecordVisitor rv)
		{
			CellValueRecordInterface[] array = this.records[rowIndex];
			if (array == null)
			{
				throw new ArgumentException("Row [" + rowIndex + "] is empty");
			}
			for (int i = 0; i < array.Length; i++)
			{
				RecordBase recordBase = (RecordBase)array[i];
				if (recordBase != null)
				{
					int num = ValueRecordsAggregate.CountBlanks(array, i);
					if (num > 1)
					{
						rv.VisitRecord(this.CreateMBR(array, i, num));
						i += num - 1;
					}
					else if (recordBase is RecordAggregate)
					{
						RecordAggregate recordAggregate = (RecordAggregate)recordBase;
						recordAggregate.VisitContainedRecords(rv);
					}
					else
					{
						rv.VisitRecord((Record)recordBase);
					}
				}
			}
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x00038578 File Offset: 0x00036778
		private static int CountBlanks(CellValueRecordInterface[] rowCellValues, int startIx)
		{
			int i;
			for (i = startIx; i < rowCellValues.Length; i++)
			{
				CellValueRecordInterface cellValueRecordInterface = rowCellValues[i];
				if (!(cellValueRecordInterface is BlankRecord))
				{
					break;
				}
			}
			return i - startIx;
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x000385A4 File Offset: 0x000367A4
		public int SerializeCellRow(int row, int offset, byte[] data)
		{
			ValueRecordsAggregate.MyEnumerator myEnumerator = new ValueRecordsAggregate.MyEnumerator(ref this.records, row, row);
			int num = offset;
			while (myEnumerator.MoveNext())
			{
				object obj = myEnumerator.Current;
				CellValueRecordInterface cellValueRecordInterface = (CellValueRecordInterface)obj;
				if (cellValueRecordInterface.Row != row)
				{
					break;
				}
				num += ((RecordBase)cellValueRecordInterface).Serialize(num, data);
			}
			return num - offset;
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x000385F3 File Offset: 0x000367F3
		public IEnumerator GetEnumerator()
		{
			return new ValueRecordsAggregate.MyEnumerator(ref this.records);
		}

		// Token: 0x0400085D RID: 2141
		private const int MAX_ROW_INDEX = 65535;

		// Token: 0x0400085E RID: 2142
		private const int INDEX_NOT_SET = -1;

		// Token: 0x0400085F RID: 2143
		public const short sid = -1001;

		// Token: 0x04000860 RID: 2144
		private int firstcell = -1;

		// Token: 0x04000861 RID: 2145
		private int lastcell = -1;

		// Token: 0x04000862 RID: 2146
		private CellValueRecordInterface[][] records;

		// Token: 0x020001AD RID: 429
		private class MyEnumerator : IEnumerator
		{
			// Token: 0x06000E4F RID: 3663 RVA: 0x00038600 File Offset: 0x00036800
			public MyEnumerator(ref CellValueRecordInterface[][] _records)
			{
				this.records = _records;
				this.nextRow = 0;
				this.lastRow = _records.Length - 1;
			}

			// Token: 0x06000E50 RID: 3664 RVA: 0x0003862A File Offset: 0x0003682A
			public MyEnumerator(ref CellValueRecordInterface[][] _records, int firstRow, int lastRow)
			{
				this.records = _records;
				this.nextRow = firstRow;
				this.lastRow = lastRow;
			}

			// Token: 0x06000E51 RID: 3665 RVA: 0x0003864F File Offset: 0x0003684F
			public bool MoveNext()
			{
				this.FindNext();
				return this.nextRow <= this.lastRow;
			}

			// Token: 0x170003BF RID: 959
			// (get) Token: 0x06000E52 RID: 3666 RVA: 0x00038668 File Offset: 0x00036868
			public object Current
			{
				get
				{
					return this.records[this.nextRow][(int)this.nextColumn];
				}
			}

			// Token: 0x06000E53 RID: 3667 RVA: 0x0003868B File Offset: 0x0003688B
			public void Remove()
			{
				throw new InvalidOperationException("gibt's noch nicht");
			}

			// Token: 0x06000E54 RID: 3668 RVA: 0x00038698 File Offset: 0x00036898
			private void FindNext()
			{
				this.nextColumn += 1;
				while (this.nextRow <= this.lastRow)
				{
					CellValueRecordInterface[] array = (this.nextRow < this.records.Length) ? this.records[this.nextRow] : null;
					if (array == null)
					{
						this.nextColumn = 0;
					}
					else
					{
						while ((int)this.nextColumn < array.Length)
						{
							if (array[(int)this.nextColumn] != null)
							{
								return;
							}
							this.nextColumn += 1;
						}
						this.nextColumn = 0;
					}
					this.nextRow++;
				}
			}

			// Token: 0x06000E55 RID: 3669 RVA: 0x0003872B File Offset: 0x0003692B
			public void Reset()
			{
				this.nextColumn = -1;
				this.nextRow = 0;
			}

			// Token: 0x04000863 RID: 2147
			private short nextColumn = -1;

			// Token: 0x04000864 RID: 2148
			private int nextRow;

			// Token: 0x04000865 RID: 2149
			private int lastRow;

			// Token: 0x04000866 RID: 2150
			private CellValueRecordInterface[][] records;
		}
	}
}

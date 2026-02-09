using System;
using System.Collections;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Formula;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x02000118 RID: 280
	public class ValueRecordsAggregate : IDisposable
	{
		// Token: 0x060009C0 RID: 2496 RVA: 0x00016B88 File Offset: 0x00014D88
		public ValueRecordsAggregate() : this(-1, -1, new CellValueRecordInterface[30][])
		{
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x00016B99 File Offset: 0x00014D99
		private ValueRecordsAggregate(int firstCellIx, int lastCellIx, CellValueRecordInterface[][] pRecords)
		{
			this.firstcell = firstCellIx;
			this.lastcell = lastCellIx;
			this.records = pRecords;
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x00016BC4 File Offset: 0x00014DC4
		public void Dispose()
		{
			this.records = null;
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x00016BD0 File Offset: 0x00014DD0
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

		// Token: 0x060009C4 RID: 2500 RVA: 0x00016CE0 File Offset: 0x00014EE0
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

		// Token: 0x060009C5 RID: 2501 RVA: 0x00016D4C File Offset: 0x00014F4C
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

		// Token: 0x060009C6 RID: 2502 RVA: 0x00016DBC File Offset: 0x00014FBC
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

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x060009C7 RID: 2503 RVA: 0x00016E24 File Offset: 0x00015024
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

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x060009C8 RID: 2504 RVA: 0x00016E6B File Offset: 0x0001506B
		public int FirstCellNum
		{
			get
			{
				return this.firstcell;
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x00016E73 File Offset: 0x00015073
		public int LastCellNum
		{
			get
			{
				return this.lastcell;
			}
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x00016E7C File Offset: 0x0001507C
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

		// Token: 0x060009CB RID: 2507 RVA: 0x00016ED0 File Offset: 0x000150D0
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

		// Token: 0x060009CC RID: 2508 RVA: 0x00016F18 File Offset: 0x00015118
		public void Construct(CellValueRecordInterface rec, RecordStream rs, SharedValueManager sfh)
		{
			if (rec is FormulaRecord)
			{
				FormulaRecord formulaRec = (FormulaRecord)rec;
				Type type = rs.PeekNextClass();
				StringRecord stringRec;
				if (type == typeof(StringRecord))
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

		// Token: 0x060009CD RID: 2509 RVA: 0x00016F70 File Offset: 0x00015170
		private static void HandleMissingSharedFormulaRecord(FormulaRecord formula)
		{
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x00016F74 File Offset: 0x00015174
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

		// Token: 0x060009CF RID: 2511 RVA: 0x00016FCC File Offset: 0x000151CC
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

		// Token: 0x060009D0 RID: 2512 RVA: 0x0001700C File Offset: 0x0001520C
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
							FormulaRecord formulaRecord = ((FormulaRecordAggregate)cellValueRecordInterface).FormulaRecord;
							Ptg[] parsedExpression = formulaRecord.ParsedExpression;
							if (shifter.AdjustFormula(parsedExpression, currentExternSheetIndex))
							{
								formulaRecord.ParsedExpression = parsedExpression;
							}
						}
					}
				}
			}
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x0001707C File Offset: 0x0001527C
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

		// Token: 0x060009D2 RID: 2514 RVA: 0x00017114 File Offset: 0x00015314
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

		// Token: 0x060009D3 RID: 2515 RVA: 0x00017140 File Offset: 0x00015340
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

		// Token: 0x060009D4 RID: 2516 RVA: 0x0001718F File Offset: 0x0001538F
		public IEnumerator GetEnumerator()
		{
			return new ValueRecordsAggregate.MyEnumerator(ref this.records);
		}

		// Token: 0x040003F3 RID: 1011
		private const int MAX_ROW_INDEX = 65535;

		// Token: 0x040003F4 RID: 1012
		private const int INDEX_NOT_SET = -1;

		// Token: 0x040003F5 RID: 1013
		public const short sid = -1001;

		// Token: 0x040003F6 RID: 1014
		private int firstcell = -1;

		// Token: 0x040003F7 RID: 1015
		private int lastcell = -1;

		// Token: 0x040003F8 RID: 1016
		private CellValueRecordInterface[][] records;

		// Token: 0x02000119 RID: 281
		private class MyEnumerator : IEnumerator
		{
			// Token: 0x060009D5 RID: 2517 RVA: 0x0001719C File Offset: 0x0001539C
			public MyEnumerator(ref CellValueRecordInterface[][] _records)
			{
				this.records = _records;
				this.nextRow = 0;
				this.lastRow = _records.Length - 1;
			}

			// Token: 0x060009D6 RID: 2518 RVA: 0x000171C6 File Offset: 0x000153C6
			public MyEnumerator(ref CellValueRecordInterface[][] _records, int firstRow, int lastRow)
			{
				this.records = _records;
				this.nextRow = firstRow;
				this.lastRow = lastRow;
			}

			// Token: 0x060009D7 RID: 2519 RVA: 0x000171EB File Offset: 0x000153EB
			public bool MoveNext()
			{
				this.FindNext();
				return this.nextRow <= this.lastRow;
			}

			// Token: 0x17000339 RID: 825
			// (get) Token: 0x060009D8 RID: 2520 RVA: 0x00017204 File Offset: 0x00015404
			public object Current
			{
				get
				{
					return this.records[this.nextRow][(int)this.nextColumn];
				}
			}

			// Token: 0x060009D9 RID: 2521 RVA: 0x00017227 File Offset: 0x00015427
			public void Remove()
			{
				throw new InvalidOperationException("gibt's noch nicht");
			}

			// Token: 0x060009DA RID: 2522 RVA: 0x00017234 File Offset: 0x00015434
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

			// Token: 0x060009DB RID: 2523 RVA: 0x000172C7 File Offset: 0x000154C7
			public void Reset()
			{
				this.nextColumn = -1;
				this.nextRow = 0;
			}

			// Token: 0x040003F9 RID: 1017
			private short nextColumn = -1;

			// Token: 0x040003FA RID: 1018
			private int nextRow;

			// Token: 0x040003FB RID: 1019
			private int lastRow;

			// Token: 0x040003FC RID: 1020
			private CellValueRecordInterface[][] records;
		}
	}
}

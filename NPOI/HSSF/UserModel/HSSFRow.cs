using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.HSSF.Record;
using NPOI.SS;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020003B4 RID: 948
	[Serializable]
	public class HSSFRow : IComparable, IRow, IEnumerable<ICell>, IEnumerable
	{
		// Token: 0x060024A9 RID: 9385 RVA: 0x00075C24 File Offset: 0x00073E24
		[Obsolete]
		public HSSFRow()
		{
		}

		// Token: 0x060024AA RID: 9386 RVA: 0x00075C37 File Offset: 0x00073E37
		public HSSFRow(HSSFWorkbook book, HSSFSheet sheet, int rowNum) : this(book, sheet, new RowRecord(rowNum))
		{
		}

		// Token: 0x060024AB RID: 9387 RVA: 0x00075C47 File Offset: 0x00073E47
		public HSSFRow(HSSFWorkbook book, HSSFSheet sheet, RowRecord record)
		{
			this.book = book;
			this.sheet = sheet;
			this.row = record;
			this.RowNum = record.RowNumber;
			record.SetEmpty();
		}

		// Token: 0x060024AC RID: 9388 RVA: 0x00075C81 File Offset: 0x00073E81
		public ICell CreateCell(int column)
		{
			return this.CreateCell(column, CellType.Blank);
		}

		// Token: 0x060024AD RID: 9389 RVA: 0x00075C8C File Offset: 0x00073E8C
		public ICell CreateCell(int columnIndex, CellType type)
		{
			ICell cell = new HSSFCell(this.book, this.sheet, this.RowNum, (short)columnIndex, type);
			this.AddCell(cell);
			this.sheet.Sheet.AddValueRecord(this.RowNum, ((HSSFCell)cell).CellValueRecord);
			return cell;
		}

		// Token: 0x060024AE RID: 9390 RVA: 0x00075CE5 File Offset: 0x00073EE5
		public IRow CopyRowTo(int targetIndex)
		{
			return this.sheet.CopyRow(this.RowNum, targetIndex);
		}

		// Token: 0x060024AF RID: 9391 RVA: 0x00075CF9 File Offset: 0x00073EF9
		public ICell CopyCell(int sourceIndex, int targetIndex)
		{
			return CellUtil.CopyCell(this, sourceIndex, targetIndex);
		}

		// Token: 0x060024B0 RID: 9392 RVA: 0x00075D03 File Offset: 0x00073F03
		public void RemoveCell(ICell cell)
		{
			if (cell == null)
			{
				throw new ArgumentException("cell must not be null");
			}
			this.RemoveCell((HSSFCell)cell, true);
		}

		// Token: 0x060024B1 RID: 9393 RVA: 0x00075D20 File Offset: 0x00073F20
		private void RemoveCell(ICell cell, bool alsoRemoveRecords)
		{
			int columnIndex = cell.ColumnIndex;
			if (columnIndex < 0)
			{
				throw new Exception("Negative cell indexes not allowed");
			}
			if (!this.cells.ContainsKey(columnIndex) || cell != this.cells[columnIndex])
			{
				throw new Exception("Specified cell is not from this row");
			}
			if (cell.IsPartOfArrayFormulaGroup)
			{
				((HSSFCell)cell).NotifyArrayFormulaChanging();
			}
			this.cells.Remove(columnIndex);
			if (alsoRemoveRecords)
			{
				CellValueRecordInterface cellValueRecord = ((HSSFCell)cell).CellValueRecord;
				this.sheet.Sheet.RemoveValueRecord(this.RowNum, cellValueRecord);
			}
			if (cell.ColumnIndex + 1 == this.row.LastCol)
			{
				this.row.LastCol = this.CalculateNewLastCellPlusOne(this.row.LastCol);
			}
			if (cell.ColumnIndex == this.row.FirstCol)
			{
				this.row.FirstCol = this.CalculateNewFirstCell(this.row.FirstCol);
			}
		}

		// Token: 0x060024B2 RID: 9394 RVA: 0x00075E14 File Offset: 0x00074014
		private int CalculateNewLastCellPlusOne(int lastcell)
		{
			int num = lastcell - 1;
			for (ICell cell = this.RetrieveCell(num); cell == null; cell = this.RetrieveCell(--num))
			{
				if (num < 0)
				{
					return 0;
				}
			}
			return num + 1;
		}

		// Token: 0x060024B3 RID: 9395 RVA: 0x00075E48 File Offset: 0x00074048
		private int CalculateNewFirstCell(int firstcell)
		{
			int num = firstcell + 1;
			ICell cell = this.RetrieveCell(num);
			if (this.cells.Count == 0)
			{
				return 0;
			}
			while (cell == null)
			{
				if (num <= this.cells.Count)
				{
					return 0;
				}
				cell = this.RetrieveCell(++num);
			}
			return num;
		}

		// Token: 0x060024B4 RID: 9396 RVA: 0x00075E90 File Offset: 0x00074090
		public ICell CreateCellFromRecord(CellValueRecordInterface cell)
		{
			ICell cell2 = new HSSFCell(this.book, this.sheet, cell);
			this.AddCell(cell2);
			int column = cell.Column;
			if (this.row.IsEmpty)
			{
				this.row.FirstCol = column;
				this.row.LastCol = column + 1;
			}
			else if (column < this.row.FirstCol)
			{
				this.row.FirstCol = column;
			}
			else if (column > this.row.LastCol)
			{
				this.row.LastCol = column + 1;
			}
			return cell2;
		}

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x060024B5 RID: 9397 RVA: 0x00075F20 File Offset: 0x00074120
		// (set) Token: 0x060024B6 RID: 9398 RVA: 0x00075F28 File Offset: 0x00074128
		public bool IsHidden
		{
			get
			{
				return this.ZeroHeight;
			}
			set
			{
				this.ZeroHeight = value;
			}
		}

		// Token: 0x060024B7 RID: 9399 RVA: 0x00075F34 File Offset: 0x00074134
		public void RemoveAllCells()
		{
			ICell[] array = new ICell[this.cells.Values.Count];
			this.cells.Values.CopyTo(array, 0);
			foreach (ICell cell in array)
			{
				this.RemoveCell(cell, true);
			}
		}

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x060024B8 RID: 9400 RVA: 0x00075F85 File Offset: 0x00074185
		// (set) Token: 0x060024B9 RID: 9401 RVA: 0x00075F90 File Offset: 0x00074190
		public int RowNum
		{
			get
			{
				return this.rowNum;
			}
			set
			{
				int lastRowIndex = SpreadsheetVersion.EXCEL97.LastRowIndex;
				if (value < 0 || value > lastRowIndex)
				{
					throw new ArgumentException(string.Concat(new object[]
					{
						"Invalid row number (",
						value,
						") outside allowable range (0..",
						lastRowIndex,
						")"
					}));
				}
				this.rowNum = value;
				if (this.row != null)
				{
					this.row.RowNumber = value;
				}
			}
		}

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x060024BA RID: 9402 RVA: 0x00076008 File Offset: 0x00074208
		public int OutlineLevel
		{
			get
			{
				return (int)this.row.OutlineLevel;
			}
		}

		// Token: 0x060024BB RID: 9403 RVA: 0x00076018 File Offset: 0x00074218
		public void MoveCell(ICell cell, int newColumn)
		{
			if (this.cells.ContainsKey(newColumn))
			{
				throw new ArgumentException("Asked to move cell to column " + newColumn + " but there's already a cell there");
			}
			bool flag = false;
			foreach (ICell cell2 in this.cells.Values)
			{
				if (cell2.Equals(cell))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				throw new ArgumentException("Asked to move a cell, but it didn't belong to our row");
			}
			this.RemoveCell(cell, false);
			((HSSFCell)cell).UpdateCellNum(newColumn);
			this.AddCell(cell);
		}

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x060024BC RID: 9404 RVA: 0x000760CC File Offset: 0x000742CC
		public ISheet Sheet
		{
			get
			{
				return this.sheet;
			}
		}

		// Token: 0x060024BD RID: 9405 RVA: 0x000760D4 File Offset: 0x000742D4
		private void AddCell(ICell cell)
		{
			int columnIndex = cell.ColumnIndex;
			if (this.cells.ContainsKey(columnIndex))
			{
				this.cells.Remove(columnIndex);
			}
			this.cells.Add(columnIndex, cell);
			if (this.row.IsEmpty || columnIndex < this.row.FirstCol)
			{
				this.row.FirstCol = columnIndex;
			}
			if (this.row.IsEmpty || columnIndex >= this.row.LastCol)
			{
				this.row.LastCol = (int)((short)(columnIndex + 1));
			}
		}

		// Token: 0x060024BE RID: 9406 RVA: 0x00076161 File Offset: 0x00074361
		private ICell RetrieveCell(int cellnum)
		{
			if (!this.cells.ContainsKey(cellnum))
			{
				return null;
			}
			return this.cells[cellnum];
		}

		// Token: 0x060024BF RID: 9407 RVA: 0x00076180 File Offset: 0x00074380
		[Obsolete]
		public ICell GetCell(short cellnum)
		{
			int cellnum2 = (int)cellnum & 65535;
			return this.GetCell(cellnum2);
		}

		// Token: 0x060024C0 RID: 9408 RVA: 0x0007619C File Offset: 0x0007439C
		public ICell GetCell(int cellnum)
		{
			return this.GetCell(cellnum, this.book.MissingCellPolicy);
		}

		// Token: 0x060024C1 RID: 9409 RVA: 0x000761B0 File Offset: 0x000743B0
		public ICell GetCell(int cellnum, MissingCellPolicy policy)
		{
			ICell cell = this.RetrieveCell(cellnum);
			if (policy == MissingCellPolicy.RETURN_NULL_AND_BLANK)
			{
				return cell;
			}
			if (policy == MissingCellPolicy.RETURN_BLANK_AS_NULL)
			{
				if (cell == null)
				{
					return cell;
				}
				if (cell.CellType == CellType.Blank)
				{
					return null;
				}
				return cell;
			}
			else
			{
				if (policy != MissingCellPolicy.CREATE_NULL_AS_BLANK)
				{
					throw new ArgumentException(string.Concat(new object[]
					{
						"Illegal policy ",
						policy,
						" (",
						policy.id,
						")"
					}));
				}
				if (cell == null)
				{
					return this.CreateCell(cellnum, CellType.Blank);
				}
				return cell;
			}
		}

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x060024C2 RID: 9410 RVA: 0x0007623B File Offset: 0x0007443B
		public short FirstCellNum
		{
			get
			{
				if (this.row.IsEmpty)
				{
					return -1;
				}
				return (short)this.row.FirstCol;
			}
		}

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x060024C3 RID: 9411 RVA: 0x00076258 File Offset: 0x00074458
		public short LastCellNum
		{
			get
			{
				if (this.row.IsEmpty)
				{
					return -1;
				}
				return (short)this.row.LastCol;
			}
		}

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x060024C4 RID: 9412 RVA: 0x00076275 File Offset: 0x00074475
		public int PhysicalNumberOfCells
		{
			get
			{
				return this.cells.Count;
			}
		}

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x060024C5 RID: 9413 RVA: 0x00076282 File Offset: 0x00074482
		// (set) Token: 0x060024C6 RID: 9414 RVA: 0x0007628F File Offset: 0x0007448F
		public bool ZeroHeight
		{
			get
			{
				return this.row.ZeroHeight;
			}
			set
			{
				this.row.ZeroHeight = value;
			}
		}

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x060024C7 RID: 9415 RVA: 0x000762A0 File Offset: 0x000744A0
		// (set) Token: 0x060024C8 RID: 9416 RVA: 0x000762DF File Offset: 0x000744DF
		public short Height
		{
			get
			{
				short num = this.row.Height;
				if (((int)num & 32768) != 0)
				{
					num = this.sheet.Sheet.DefaultRowHeight;
				}
				else
				{
					num &= short.MaxValue;
				}
				return num;
			}
			set
			{
				if (value == -1)
				{
					this.row.Height = -32513;
					this.row.BadFontHeight = false;
					return;
				}
				this.row.BadFontHeight = true;
				this.row.Height = value;
			}
		}

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x060024C9 RID: 9417 RVA: 0x0007631A File Offset: 0x0007451A
		public bool IsFormatted
		{
			get
			{
				return this.row.Formatted;
			}
		}

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x060024CA RID: 9418 RVA: 0x00076328 File Offset: 0x00074528
		// (set) Token: 0x060024CB RID: 9419 RVA: 0x0007636A File Offset: 0x0007456A
		public ICellStyle RowStyle
		{
			get
			{
				if (!this.IsFormatted)
				{
					return null;
				}
				short xfindex = this.row.XFIndex;
				ExtendedFormatRecord exFormatAt = this.book.Workbook.GetExFormatAt((int)xfindex);
				return new HSSFCellStyle(xfindex, exFormatAt, this.book);
			}
			set
			{
				this.row.Formatted = true;
				this.row.XFIndex = value.Index;
			}
		}

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x060024CC RID: 9420 RVA: 0x00076389 File Offset: 0x00074589
		// (set) Token: 0x060024CD RID: 9421 RVA: 0x00076398 File Offset: 0x00074598
		public float HeightInPoints
		{
			get
			{
				return (float)this.Height / 20f;
			}
			set
			{
				if (value == -1f)
				{
					this.row.Height = -32513;
					return;
				}
				this.row.BadFontHeight = true;
				this.row.Height = (short)(value * 20f);
			}
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x060024CE RID: 9422 RVA: 0x000763D2 File Offset: 0x000745D2
		public RowRecord RowRecord
		{
			get
			{
				return this.row;
			}
		}

		// Token: 0x060024CF RID: 9423 RVA: 0x000763DC File Offset: 0x000745DC
		[Obsolete]
		private short FindFirstCell(int firstcell)
		{
			int num = firstcell + 1;
			ICell cell = this.GetCell(num);
			while (cell == null && num <= (int)this.LastCellNum)
			{
				cell = this.GetCell(++num);
			}
			if (num > (int)this.LastCellNum)
			{
				return -1;
			}
			return (short)num;
		}

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x060024D0 RID: 9424 RVA: 0x0007641C File Offset: 0x0007461C
		public List<ICell> Cells
		{
			get
			{
				return new List<ICell>(this.cells.Values);
			}
		}

		// Token: 0x060024D1 RID: 9425 RVA: 0x0007642E File Offset: 0x0007462E
		public IEnumerator<ICell> GetEnumerator()
		{
			return this.cells.Values.GetEnumerator();
		}

		// Token: 0x060024D2 RID: 9426 RVA: 0x00076448 File Offset: 0x00074648
		public int CompareTo(object obj)
		{
			HSSFRow hssfrow = (HSSFRow)obj;
			if (this.RowNum == hssfrow.RowNum)
			{
				return 0;
			}
			if (this.RowNum < hssfrow.RowNum)
			{
				return -1;
			}
			if (this.RowNum > hssfrow.RowNum)
			{
				return 1;
			}
			return -1;
		}

		// Token: 0x060024D3 RID: 9427 RVA: 0x00076490 File Offset: 0x00074690
		public override bool Equals(object obj)
		{
			if (!(obj is HSSFRow))
			{
				return false;
			}
			HSSFRow hssfrow = (HSSFRow)obj;
			return this.RowNum == hssfrow.RowNum;
		}

		// Token: 0x060024D4 RID: 9428 RVA: 0x000764BF File Offset: 0x000746BF
		public override int GetHashCode()
		{
			return this.RowNum;
		}

		// Token: 0x060024D5 RID: 9429 RVA: 0x000764C7 File Offset: 0x000746C7
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04001273 RID: 4723
		public const int INITIAL_CAPACITY = 5;

		// Token: 0x04001274 RID: 4724
		private int rowNum;

		// Token: 0x04001275 RID: 4725
		private SortedDictionary<int, ICell> cells = new SortedDictionary<int, ICell>();

		// Token: 0x04001276 RID: 4726
		[NonSerialized]
		private RowRecord row;

		// Token: 0x04001277 RID: 4727
		private HSSFWorkbook book;

		// Token: 0x04001278 RID: 4728
		private HSSFSheet sheet;
	}
}

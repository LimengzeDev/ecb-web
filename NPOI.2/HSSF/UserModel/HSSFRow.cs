using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.HSSF.Record;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020002E5 RID: 741
	[Serializable]
	public class HSSFRow : IComparable, Row
	{
		// Token: 0x06001AD0 RID: 6864 RVA: 0x0004B70F File Offset: 0x0004990F
		public HSSFRow()
		{
		}

		// Token: 0x06001AD1 RID: 6865 RVA: 0x0004B722 File Offset: 0x00049922
		public HSSFRow(HSSFWorkbook book, HSSFSheet sheet, int rowNum)
		{
			this.rowNum = rowNum;
			this.book = book;
			this.sheet = sheet;
			this.row = new RowRecord(rowNum);
			this.RowNum = rowNum;
		}

		// Token: 0x06001AD2 RID: 6866 RVA: 0x0004B75D File Offset: 0x0004995D
		public HSSFRow(HSSFWorkbook book, HSSFSheet sheet, RowRecord record)
		{
			this.book = book;
			this.sheet = sheet;
			this.row = record;
			this.RowNum = record.RowNumber;
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x0004B791 File Offset: 0x00049991
		public Cell CreateCell(int column)
		{
			return this.CreateCell(column, CellType.BLANK);
		}

		// Token: 0x06001AD4 RID: 6868 RVA: 0x0004B79C File Offset: 0x0004999C
		public Cell CreateCell(int columnIndex, CellType type)
		{
			Cell cell = new HSSFCell(this.book, this.sheet, this.RowNum, (short)columnIndex, type);
			this.AddCell(cell);
			this.sheet.Sheet.AddValueRecord(this.RowNum, ((HSSFCell)cell).CellValueRecord);
			return cell;
		}

		// Token: 0x06001AD5 RID: 6869 RVA: 0x0004B7ED File Offset: 0x000499ED
		public void RemoveCell(Cell cell)
		{
			if (cell == null)
			{
				throw new ArgumentException("cell must not be null");
			}
			this.RemoveCell((HSSFCell)cell, true);
		}

		// Token: 0x06001AD6 RID: 6870 RVA: 0x0004B80C File Offset: 0x00049A0C
		private void RemoveCell(Cell cell, bool alsoRemoveRecords)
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
			this.cells.Remove(columnIndex);
			if (alsoRemoveRecords)
			{
				CellValueRecordInterface cellValueRecord = ((HSSFCell)cell).CellValueRecord;
				this.sheet.Sheet.RemoveValueRecord(this.RowNum, cellValueRecord);
			}
			if (cell.ColumnIndex + 1 == this.row.LastCol)
			{
				this.row.LastCol = (int)(this.FindLastCell(this.row.LastCol) + 1);
			}
			if (cell.ColumnIndex == this.row.FirstCol)
			{
				this.row.FirstCol = (int)this.FindFirstCell(this.row.FirstCol);
			}
		}

		// Token: 0x06001AD7 RID: 6871 RVA: 0x0004B8EC File Offset: 0x00049AEC
		public Cell CreateCellFromRecord(CellValueRecordInterface cell)
		{
			Cell cell2 = new HSSFCell(this.book, this.sheet, cell);
			this.AddCell(cell2);
			return cell2;
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06001AD8 RID: 6872 RVA: 0x0004B914 File Offset: 0x00049B14
		// (set) Token: 0x06001AD9 RID: 6873 RVA: 0x0004B91C File Offset: 0x00049B1C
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

		// Token: 0x06001ADA RID: 6874 RVA: 0x0004B928 File Offset: 0x00049B28
		public void RemoveAllCells()
		{
			int count = this.cells.Count;
			for (int i = 0; i < count; i++)
			{
				this.RemoveCell(this.cells[i], true);
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06001ADB RID: 6875 RVA: 0x0004B960 File Offset: 0x00049B60
		// (set) Token: 0x06001ADC RID: 6876 RVA: 0x0004B968 File Offset: 0x00049B68
		public int RowNum
		{
			get
			{
				return this.rowNum;
			}
			set
			{
				if (value < 0 || value > RowRecord.MAX_ROW_NUMBER)
				{
					throw new ArgumentException(string.Concat(new object[]
					{
						"Invalid row number (",
						value,
						") outside allowable range (0..",
						RowRecord.MAX_ROW_NUMBER,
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

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06001ADD RID: 6877 RVA: 0x0004B9DD File Offset: 0x00049BDD
		public int OutlineLevel
		{
			get
			{
				return (int)this.row.OutlineLevel;
			}
		}

		// Token: 0x06001ADE RID: 6878 RVA: 0x0004B9EC File Offset: 0x00049BEC
		public void MoveCell(Cell cell, int newColumn)
		{
			if (this.cells.ContainsKey(newColumn))
			{
				throw new ArgumentException("Asked to move cell to column " + newColumn + " but there's already a cell there");
			}
			bool flag = false;
			foreach (Cell cell2 in this.cells.Values)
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
			cell.ColumnIndex = newColumn;
			this.AddCell(cell);
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06001ADF RID: 6879 RVA: 0x0004BA9C File Offset: 0x00049C9C
		public Sheet Sheet
		{
			get
			{
				return this.sheet;
			}
		}

		// Token: 0x06001AE0 RID: 6880 RVA: 0x0004BAA4 File Offset: 0x00049CA4
		private void AddCell(Cell cell)
		{
			int columnIndex = cell.ColumnIndex;
			this.cells.Add(columnIndex, cell);
			if (this.row.FirstCol == -1 || columnIndex < this.row.FirstCol)
			{
				this.row.FirstCol = columnIndex;
			}
			if (this.row.LastCol == -1 || columnIndex >= this.row.LastCol)
			{
				this.row.LastCol = (int)((short)(columnIndex + 1));
			}
		}

		// Token: 0x06001AE1 RID: 6881 RVA: 0x0004BB18 File Offset: 0x00049D18
		private Cell RetrieveCell(int cellnum)
		{
			if (!this.cells.ContainsKey(cellnum))
			{
				return null;
			}
			return this.cells[cellnum];
		}

		// Token: 0x06001AE2 RID: 6882 RVA: 0x0004BB38 File Offset: 0x00049D38
		public Cell GetCell(short cellnum)
		{
			int cellnum2 = (int)cellnum & 65535;
			return this.GetCell(cellnum2);
		}

		// Token: 0x06001AE3 RID: 6883 RVA: 0x0004BB54 File Offset: 0x00049D54
		public Cell GetCell(int cellnum)
		{
			return this.GetCell(cellnum, this.book.MissingCellPolicy);
		}

		// Token: 0x06001AE4 RID: 6884 RVA: 0x0004BB68 File Offset: 0x00049D68
		public Cell GetCell(int cellnum, MissingCellPolicy policy)
		{
			Cell cell = this.RetrieveCell(cellnum);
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
				if (cell.CellType == CellType.BLANK)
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
					return this.CreateCell((int)((short)cellnum), CellType.BLANK);
				}
				return cell;
			}
		}

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06001AE5 RID: 6885 RVA: 0x0004BBF4 File Offset: 0x00049DF4
		public int FirstCellNum
		{
			get
			{
				if (this.PhysicalNumberOfCells == 0)
				{
					return -1;
				}
				return this.row.FirstCol;
			}
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06001AE6 RID: 6886 RVA: 0x0004BC0B File Offset: 0x00049E0B
		public int LastCellNum
		{
			get
			{
				if (this.PhysicalNumberOfCells == 0)
				{
					return -1;
				}
				return this.row.LastCol;
			}
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06001AE7 RID: 6887 RVA: 0x0004BC22 File Offset: 0x00049E22
		public int PhysicalNumberOfCells
		{
			get
			{
				return this.cells.Count;
			}
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06001AE8 RID: 6888 RVA: 0x0004BC2F File Offset: 0x00049E2F
		// (set) Token: 0x06001AE9 RID: 6889 RVA: 0x0004BC3C File Offset: 0x00049E3C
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

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06001AEA RID: 6890 RVA: 0x0004BC4A File Offset: 0x00049E4A
		// (set) Token: 0x06001AEB RID: 6891 RVA: 0x0004BC57 File Offset: 0x00049E57
		public short Height
		{
			get
			{
				return this.row.Height;
			}
			set
			{
				if (value == 0)
				{
					this.ZeroHeight = true;
				}
				else
				{
					this.ZeroHeight = false;
				}
				this.row.BadFontHeight = true;
				this.row.Height = value;
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06001AEC RID: 6892 RVA: 0x0004BC84 File Offset: 0x00049E84
		public bool IsFormatted
		{
			get
			{
				return this.row.Formatted;
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06001AED RID: 6893 RVA: 0x0004BC94 File Offset: 0x00049E94
		// (set) Token: 0x06001AEE RID: 6894 RVA: 0x0004BCD6 File Offset: 0x00049ED6
		public CellStyle RowStyle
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

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06001AEF RID: 6895 RVA: 0x0004BCF5 File Offset: 0x00049EF5
		// (set) Token: 0x06001AF0 RID: 6896 RVA: 0x0004BD06 File Offset: 0x00049F06
		public float HeightInPoints
		{
			get
			{
				return (float)(this.row.Height / 20);
			}
			set
			{
				if (value == 0f)
				{
					this.ZeroHeight = true;
				}
				else
				{
					this.ZeroHeight = false;
				}
				this.row.BadFontHeight = true;
				this.row.Height = (short)(value * 20f);
			}
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06001AF1 RID: 6897 RVA: 0x0004BD3F File Offset: 0x00049F3F
		public RowRecord RowRecord
		{
			get
			{
				return this.row;
			}
		}

		// Token: 0x06001AF2 RID: 6898 RVA: 0x0004BD48 File Offset: 0x00049F48
		private short FindLastCell(int lastcell)
		{
			short num = (short)(lastcell - 1);
			Cell cell = this.GetCell(num);
			while (cell == null && num >= 0)
			{
				cell = this.GetCell(num -= 1);
			}
			return num;
		}

		// Token: 0x06001AF3 RID: 6899 RVA: 0x0004BD7C File Offset: 0x00049F7C
		private short FindFirstCell(int firstcell)
		{
			short num = (short)(firstcell + 1);
			Cell cell = this.GetCell(num);
			while (cell == null && (int)num <= this.LastCellNum)
			{
				cell = this.GetCell(num += 1);
			}
			if ((int)num > this.LastCellNum)
			{
				return -1;
			}
			return num;
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06001AF4 RID: 6900 RVA: 0x0004BDBD File Offset: 0x00049FBD
		public List<Cell> Cells
		{
			get
			{
				return new List<Cell>(this.cells.Values);
			}
		}

		// Token: 0x06001AF5 RID: 6901 RVA: 0x0004BDCF File Offset: 0x00049FCF
		public IEnumerator GetCellEnumerator()
		{
			return this.cells.Values.GetEnumerator();
		}

		// Token: 0x06001AF6 RID: 6902 RVA: 0x0004BDE8 File Offset: 0x00049FE8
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

		// Token: 0x06001AF7 RID: 6903 RVA: 0x0004BE30 File Offset: 0x0004A030
		public override bool Equals(object obj)
		{
			if (!(obj is HSSFRow))
			{
				return false;
			}
			HSSFRow hssfrow = (HSSFRow)obj;
			return this.RowNum == hssfrow.RowNum;
		}

		// Token: 0x04000CF6 RID: 3318
		public const int INITIAL_CAPACITY = 5;

		// Token: 0x04000CF7 RID: 3319
		private int rowNum;

		// Token: 0x04000CF8 RID: 3320
		private SortedDictionary<int, Cell> cells = new SortedDictionary<int, Cell>();

		// Token: 0x04000CF9 RID: 3321
		private RowRecord row;

		// Token: 0x04000CFA RID: 3322
		private HSSFWorkbook book;

		// Token: 0x04000CFB RID: 3323
		private HSSFSheet sheet;
	}
}

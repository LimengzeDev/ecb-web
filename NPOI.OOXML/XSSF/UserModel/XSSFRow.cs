using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.Util;
using NPOI.XSSF.Model;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000079 RID: 121
	public class XSSFRow : IRow, IEnumerable<ICell>, IEnumerable, IComparable<XSSFRow>
	{
		// Token: 0x0600077C RID: 1916 RVA: 0x0001C734 File Offset: 0x0001A934
		public XSSFRow(CT_Row row, XSSFSheet sheet)
		{
			this._row = row;
			this._sheet = sheet;
			this._cells = new SortedDictionary<int, ICell>();
			if (0 < row.SizeOfCArray())
			{
				foreach (CT_Cell cell in row.c)
				{
					XSSFCell xssfcell = new XSSFCell(this, cell);
					this._cells.Add(xssfcell.ColumnIndex, xssfcell);
					sheet.OnReadCell(xssfcell);
				}
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x0001C7CC File Offset: 0x0001A9CC
		public ISheet Sheet
		{
			get
			{
				return this._sheet;
			}
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x0001C7D4 File Offset: 0x0001A9D4
		public SortedDictionary<int, ICell>.ValueCollection.Enumerator CellIterator()
		{
			return this._cells.Values.GetEnumerator();
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x0001C7E6 File Offset: 0x0001A9E6
		public IEnumerator<ICell> GetEnumerator()
		{
			return this.CellIterator();
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x0001C7F4 File Offset: 0x0001A9F4
		public int CompareTo(XSSFRow row)
		{
			int rowNum = this.RowNum;
			if (row.Sheet != this.Sheet)
			{
				throw new ArgumentException("The Compared rows must belong to the same XSSFSheet");
			}
			int rowNum2 = row.RowNum;
			if (rowNum < rowNum2)
			{
				return -1;
			}
			if (rowNum != rowNum2)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x0001C835 File Offset: 0x0001AA35
		public ICell CreateCell(int columnIndex)
		{
			return this.CreateCell(columnIndex, CellType.BLANK);
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x0001C840 File Offset: 0x0001AA40
		public ICell CreateCell(int columnIndex, CellType type)
		{
			XSSFCell xssfcell = this._cells.ContainsKey(columnIndex) ? ((XSSFCell)this._cells[columnIndex]) : null;
			CT_Cell ct_Cell;
			if (xssfcell != null)
			{
				ct_Cell = xssfcell.GetCTCell();
				ct_Cell.Set(new CT_Cell());
			}
			else
			{
				ct_Cell = this._row.AddNewC();
			}
			XSSFCell xssfcell2 = new XSSFCell(this, ct_Cell);
			xssfcell2.SetCellNum(columnIndex);
			if (type != CellType.BLANK)
			{
				xssfcell2.SetCellType(type);
			}
			this._cells[columnIndex] = xssfcell2;
			return xssfcell2;
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x0001C8BB File Offset: 0x0001AABB
		public ICell GetCell(int cellnum)
		{
			return this.GetCell(cellnum, this._sheet.Workbook.MissingCellPolicy);
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x0001C8D4 File Offset: 0x0001AAD4
		private ICell RetrieveCell(int cellnum)
		{
			if (!this._cells.ContainsKey(cellnum))
			{
				return null;
			}
			return this._cells[cellnum];
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x0001C8F4 File Offset: 0x0001AAF4
		public ICell GetCell(int cellnum, MissingCellPolicy policy)
		{
			if (cellnum < 0)
			{
				throw new ArgumentException("Cell index must be >= 0");
			}
			XSSFCell xssfcell = (XSSFCell)this.RetrieveCell(cellnum);
			if (policy == MissingCellPolicy.RETURN_NULL_AND_BLANK)
			{
				return xssfcell;
			}
			if (policy == MissingCellPolicy.RETURN_BLANK_AS_NULL)
			{
				if (xssfcell == null)
				{
					return xssfcell;
				}
				if (xssfcell.CellType == CellType.BLANK)
				{
					return null;
				}
				return xssfcell;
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
				if (xssfcell == null)
				{
					return this.CreateCell(cellnum, CellType.BLANK);
				}
				return xssfcell;
			}
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x0001C994 File Offset: 0x0001AB94
		private int GetFirstKey(SortedDictionary<int, ICell>.KeyCollection keys)
		{
			int num = 0;
			foreach (int result in keys)
			{
				if (num == 0)
				{
					return result;
				}
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x0001C9EC File Offset: 0x0001ABEC
		private int GetLastKey(SortedDictionary<int, ICell>.KeyCollection keys)
		{
			int num = 0;
			foreach (int result in keys)
			{
				if (num == keys.Count - 1)
				{
					return result;
				}
				num++;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x0001CA50 File Offset: 0x0001AC50
		public short FirstCellNum
		{
			get
			{
				return (short)((this._cells.Count == 0) ? -1 : this.GetFirstKey(this._cells.Keys));
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x0001CA74 File Offset: 0x0001AC74
		public short LastCellNum
		{
			get
			{
				return (short)((this._cells.Count == 0) ? -1 : (this.GetLastKey(this._cells.Keys) + 1));
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x0600078A RID: 1930 RVA: 0x0001CA9A File Offset: 0x0001AC9A
		// (set) Token: 0x0600078B RID: 1931 RVA: 0x0001CAAC File Offset: 0x0001ACAC
		public short Height
		{
			get
			{
				return (short)(this.HeightInPoints * 20f);
			}
			set
			{
				if (value < 0)
				{
					if (this._row.IsSetHt())
					{
						this._row.unSetHt();
					}
					if (this._row.IsSetCustomHeight())
					{
						this._row.unSetCustomHeight();
						return;
					}
				}
				else
				{
					this._row.ht = (double)value / 20.0;
					this._row.customHeight = true;
				}
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x0001CB11 File Offset: 0x0001AD11
		// (set) Token: 0x0600078D RID: 1933 RVA: 0x0001CB38 File Offset: 0x0001AD38
		public float HeightInPoints
		{
			get
			{
				if (this._row.IsSetHt())
				{
					return (float)this._row.ht;
				}
				return this._sheet.DefaultRowHeightInPoints;
			}
			set
			{
				this.Height = (short)((value == -1f) ? -1f : (value * 20f));
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x0001CB57 File Offset: 0x0001AD57
		public int PhysicalNumberOfCells
		{
			get
			{
				return this._cells.Count;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x0001CB64 File Offset: 0x0001AD64
		// (set) Token: 0x06000790 RID: 1936 RVA: 0x0001CB74 File Offset: 0x0001AD74
		public int RowNum
		{
			get
			{
				return (int)(this._row.r - 1U);
			}
			set
			{
				int lastRowIndex = SpreadsheetVersion.EXCEL2007.LastRowIndex;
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
				this._row.r = (uint)(value + 1);
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x0001CBDF File Offset: 0x0001ADDF
		// (set) Token: 0x06000792 RID: 1938 RVA: 0x0001CBEC File Offset: 0x0001ADEC
		public bool ZeroHeight
		{
			get
			{
				return this._row.hidden;
			}
			set
			{
				this._row.hidden = value;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000793 RID: 1939 RVA: 0x0001CBFA File Offset: 0x0001ADFA
		public bool IsFormatted
		{
			get
			{
				return this._row.IsSetS();
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000794 RID: 1940 RVA: 0x0001CC08 File Offset: 0x0001AE08
		// (set) Token: 0x06000795 RID: 1941 RVA: 0x0001CC54 File Offset: 0x0001AE54
		public ICellStyle RowStyle
		{
			get
			{
				if (!this.IsFormatted)
				{
					return null;
				}
				StylesTable stylesSource = ((XSSFWorkbook)this.Sheet.Workbook).GetStylesSource();
				if (stylesSource.NumCellStyles > 0)
				{
					return stylesSource.GetStyleAt((int)this._row.s);
				}
				return null;
			}
			set
			{
				if (value == null)
				{
					if (this._row.IsSetS())
					{
						this._row.UnsetS();
						this._row.UnsetCustomFormat();
						return;
					}
				}
				else
				{
					StylesTable stylesSource = ((XSSFWorkbook)this.Sheet.Workbook).GetStylesSource();
					XSSFCellStyle xssfcellStyle = (XSSFCellStyle)value;
					xssfcellStyle.VerifyBelongsToStylesSource(stylesSource);
					long num = (long)stylesSource.PutStyle(xssfcellStyle);
					this._row.s = (uint)num;
					this._row.customFormat = true;
				}
			}
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x0001CCCE File Offset: 0x0001AECE
		public void SetRowStyle(ICellStyle style)
		{
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x0001CCD0 File Offset: 0x0001AED0
		public void RemoveCell(ICell cell)
		{
			if (cell.Row != this)
			{
				throw new ArgumentException("Specified cell does not belong to this row");
			}
			XSSFCell xssfcell = (XSSFCell)cell;
			if (xssfcell.IsPartOfArrayFormulaGroup)
			{
				xssfcell.NotifyArrayFormulaChanging();
			}
			if (cell.CellType == CellType.FORMULA)
			{
				((XSSFWorkbook)this._sheet.Workbook).OnDeleteFormula(xssfcell);
			}
			this._cells.Remove(cell.ColumnIndex);
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x0001CD37 File Offset: 0x0001AF37
		public CT_Row GetCTRow()
		{
			return this._row;
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x0001CD40 File Offset: 0x0001AF40
		internal void OnDocumentWrite()
		{
			bool flag = true;
			if (this._row.SizeOfCArray() != this._cells.Count)
			{
				flag = false;
			}
			else
			{
				int num = 0;
				foreach (ICell cell in this._cells.Values)
				{
					XSSFCell xssfcell = (XSSFCell)cell;
					CT_Cell ctcell = xssfcell.GetCTCell();
					CT_Cell carray = this._row.GetCArray(num++);
					string r = ctcell.r;
					string r2 = carray.r;
					if (!((r == null) ? (r2 == null) : r.Equals(r2)))
					{
						flag = false;
						break;
					}
				}
			}
			if (!flag)
			{
				CT_Cell[] array = new CT_Cell[this._cells.Count];
				int num2 = 0;
				foreach (ICell cell2 in this._cells.Values)
				{
					XSSFCell xssfcell2 = (XSSFCell)cell2;
					array[num2++] = xssfcell2.GetCTCell();
				}
				this._row.SetCArray(array);
			}
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x0001CE7C File Offset: 0x0001B07C
		public override string ToString()
		{
			return this._row.ToString();
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x0001CE8C File Offset: 0x0001B08C
		internal void Shift(int n)
		{
			int num = this.RowNum + n;
			CalculationChain calculationChain = ((XSSFWorkbook)this._sheet.Workbook).GetCalculationChain();
			int sheetId = (int)this._sheet.sheet.sheetId;
			string msg = "Row[rownum=" + this.RowNum + "] contains cell(s) included in a multi-cell array formula. You cannot change part of an array.";
			foreach (ICell cell in this)
			{
				XSSFCell xssfcell = (XSSFCell)cell;
				if (xssfcell.IsPartOfArrayFormulaGroup)
				{
					xssfcell.NotifyArrayFormulaChanging(msg);
				}
				if (calculationChain != null)
				{
					calculationChain.RemoveItem(sheetId, xssfcell.GetReference());
				}
				CT_Cell ctcell = xssfcell.GetCTCell();
				string r = new CellReference(num, xssfcell.ColumnIndex).FormatAsString();
				ctcell.r = r;
			}
			this.RowNum = num;
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x0001CF78 File Offset: 0x0001B178
		public List<ICell> Cells
		{
			get
			{
				List<ICell> list = new List<ICell>();
				foreach (ICell item in this._cells.Values)
				{
					list.Add(item);
				}
				return list;
			}
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x0001CFD8 File Offset: 0x0001B1D8
		public void MoveCell(ICell cell, int newColumn)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x0001CFDF File Offset: 0x0001B1DF
		public IRow CopyRowTo(int targetIndex)
		{
			return this.Sheet.CopyRow(this.RowNum, targetIndex);
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x0001CFF3 File Offset: 0x0001B1F3
		public ICell CopyCell(int sourceIndex, int targetIndex)
		{
			return CellUtil.CopyCell(this, sourceIndex, targetIndex);
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x0001CFFD File Offset: 0x0001B1FD
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x0001D005 File Offset: 0x0001B205
		public int OutlineLevel
		{
			get
			{
				return (int)this._row.outlineLevel;
			}
		}

		// Token: 0x040001BF RID: 447
		private static POILogger _logger = POILogFactory.GetLogger(typeof(XSSFRow));

		// Token: 0x040001C0 RID: 448
		private CT_Row _row;

		// Token: 0x040001C1 RID: 449
		private SortedDictionary<int, ICell> _cells;

		// Token: 0x040001C2 RID: 450
		private XSSFSheet _sheet;
	}
}

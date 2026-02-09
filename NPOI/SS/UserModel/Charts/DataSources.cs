using System;
using NPOI.SS.Util;

namespace NPOI.SS.UserModel.Charts
{
	// Token: 0x020002F3 RID: 755
	public class DataSources
	{
		// Token: 0x06001CB6 RID: 7350 RVA: 0x00064516 File Offset: 0x00062716
		private DataSources()
		{
		}

		// Token: 0x06001CB7 RID: 7351 RVA: 0x0006451E File Offset: 0x0006271E
		public static IChartDataSource<T> FromArray<T>(T[] elements)
		{
			return new DataSources.ArrayDataSource<T>(elements);
		}

		// Token: 0x06001CB8 RID: 7352 RVA: 0x00064526 File Offset: 0x00062726
		public static IChartDataSource<double> FromNumericCellRange(ISheet sheet, CellRangeAddress cellRangeAddress)
		{
			return new DataSources.DoubleCellRangeDataSource(sheet, cellRangeAddress);
		}

		// Token: 0x06001CB9 RID: 7353 RVA: 0x0006452F File Offset: 0x0006272F
		public static IChartDataSource<string> FromStringCellRange(ISheet sheet, CellRangeAddress cellRangeAddress)
		{
			return new DataSources.StringCellRangeDataSource(sheet, cellRangeAddress);
		}

		// Token: 0x020002F4 RID: 756
		private abstract class AbstractCellRangeDataSource<T> : IChartDataSource<T>
		{
			// Token: 0x06001CBA RID: 7354 RVA: 0x00064538 File Offset: 0x00062738
			protected AbstractCellRangeDataSource(ISheet sheet, CellRangeAddress cellRangeAddress)
			{
				this.sheet = sheet;
				this.cellRangeAddress = cellRangeAddress.Copy();
				this.numOfCells = this.cellRangeAddress.NumberOfCells;
				this.evaluator = sheet.Workbook.GetCreationHelper().CreateFormulaEvaluator();
			}

			// Token: 0x17000860 RID: 2144
			// (get) Token: 0x06001CBB RID: 7355 RVA: 0x00064585 File Offset: 0x00062785
			public int PointCount
			{
				get
				{
					return this.numOfCells;
				}
			}

			// Token: 0x17000861 RID: 2145
			// (get) Token: 0x06001CBC RID: 7356 RVA: 0x0006458D File Offset: 0x0006278D
			public bool IsReference
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06001CBD RID: 7357
			public abstract T GetPointAt(int index);

			// Token: 0x17000862 RID: 2146
			// (get) Token: 0x06001CBE RID: 7358
			public abstract bool IsNumeric { get; }

			// Token: 0x17000863 RID: 2147
			// (get) Token: 0x06001CBF RID: 7359 RVA: 0x00064590 File Offset: 0x00062790
			public string FormulaString
			{
				get
				{
					return this.cellRangeAddress.FormatAsString(this.sheet.SheetName, true);
				}
			}

			// Token: 0x06001CC0 RID: 7360 RVA: 0x000645AC File Offset: 0x000627AC
			protected CellValue GetCellValueAt(int index)
			{
				if (index < 0 || index >= this.numOfCells)
				{
					throw new IndexOutOfRangeException(string.Concat(new object[]
					{
						"Index must be between 0 and ",
						this.numOfCells - 1,
						" (inclusive), given: ",
						index
					}));
				}
				int firstRow = this.cellRangeAddress.FirstRow;
				int firstColumn = this.cellRangeAddress.FirstColumn;
				int lastColumn = this.cellRangeAddress.LastColumn;
				int num = lastColumn - firstColumn + 1;
				int rownum = firstRow + index / num;
				int cellnum = firstColumn + index % num;
				IRow row = this.sheet.GetRow(rownum);
				if (row != null)
				{
					return this.evaluator.Evaluate(row.GetCell(cellnum));
				}
				return null;
			}

			// Token: 0x04001069 RID: 4201
			private ISheet sheet;

			// Token: 0x0400106A RID: 4202
			private CellRangeAddress cellRangeAddress;

			// Token: 0x0400106B RID: 4203
			private int numOfCells;

			// Token: 0x0400106C RID: 4204
			private IFormulaEvaluator evaluator;
		}

		// Token: 0x020002F5 RID: 757
		private class DoubleCellRangeDataSource : DataSources.AbstractCellRangeDataSource<double>
		{
			// Token: 0x06001CC1 RID: 7361 RVA: 0x00064669 File Offset: 0x00062869
			public DoubleCellRangeDataSource(ISheet sheet, CellRangeAddress cellRangeAddress) : base(sheet, cellRangeAddress)
			{
			}

			// Token: 0x06001CC2 RID: 7362 RVA: 0x00064674 File Offset: 0x00062874
			public override double GetPointAt(int index)
			{
				CellValue cellValueAt = base.GetCellValueAt(index);
				if (cellValueAt != null && cellValueAt.CellType == CellType.Numeric)
				{
					return cellValueAt.NumberValue;
				}
				return double.NaN;
			}

			// Token: 0x17000864 RID: 2148
			// (get) Token: 0x06001CC3 RID: 7363 RVA: 0x000646A4 File Offset: 0x000628A4
			public override bool IsNumeric
			{
				get
				{
					return true;
				}
			}
		}

		// Token: 0x020002F6 RID: 758
		private class StringCellRangeDataSource : DataSources.AbstractCellRangeDataSource<string>
		{
			// Token: 0x06001CC4 RID: 7364 RVA: 0x000646A7 File Offset: 0x000628A7
			public StringCellRangeDataSource(ISheet sheet, CellRangeAddress cellRangeAddress) : base(sheet, cellRangeAddress)
			{
			}

			// Token: 0x06001CC5 RID: 7365 RVA: 0x000646B4 File Offset: 0x000628B4
			public override string GetPointAt(int index)
			{
				CellValue cellValueAt = base.GetCellValueAt(index);
				if (cellValueAt != null && cellValueAt.CellType == CellType.String)
				{
					return cellValueAt.StringValue;
				}
				return null;
			}

			// Token: 0x17000865 RID: 2149
			// (get) Token: 0x06001CC6 RID: 7366 RVA: 0x000646DD File Offset: 0x000628DD
			public override bool IsNumeric
			{
				get
				{
					return false;
				}
			}
		}

		// Token: 0x020002F7 RID: 759
		private class ArrayDataSource<T> : IChartDataSource<T>
		{
			// Token: 0x06001CC7 RID: 7367 RVA: 0x000646E0 File Offset: 0x000628E0
			public ArrayDataSource(T[] elements)
			{
				this.elements = elements;
			}

			// Token: 0x17000866 RID: 2150
			// (get) Token: 0x06001CC8 RID: 7368 RVA: 0x000646EF File Offset: 0x000628EF
			public int PointCount
			{
				get
				{
					return this.elements.Length;
				}
			}

			// Token: 0x06001CC9 RID: 7369 RVA: 0x000646F9 File Offset: 0x000628F9
			public T GetPointAt(int index)
			{
				return this.elements[index];
			}

			// Token: 0x17000867 RID: 2151
			// (get) Token: 0x06001CCA RID: 7370 RVA: 0x00064707 File Offset: 0x00062907
			public bool IsReference
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000868 RID: 2152
			// (get) Token: 0x06001CCB RID: 7371 RVA: 0x0006470C File Offset: 0x0006290C
			public bool IsNumeric
			{
				get
				{
					Type typeFromHandle = typeof(double);
					foreach (T o in this.elements)
					{
						if (!typeFromHandle.IsInstanceOfType(o))
						{
							return false;
						}
					}
					return true;
				}
			}

			// Token: 0x17000869 RID: 2153
			// (get) Token: 0x06001CCC RID: 7372 RVA: 0x0006475B File Offset: 0x0006295B
			public string FormulaString
			{
				get
				{
					throw new InvalidOperationException("Literal data source can not be expressed by reference.");
				}
			}

			// Token: 0x0400106D RID: 4205
			private T[] elements;
		}
	}
}

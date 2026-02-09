using System;
using System.Collections;
using NPOI.SS.Util;

namespace NPOI.HSSF.Record.CF
{
	// Token: 0x02000401 RID: 1025
	public class CellRange
	{
		// Token: 0x060024E9 RID: 9449 RVA: 0x0006F880 File Offset: 0x0006DA80
		public CellRange(int firstRow, int lastRow, int firstColumn, int lastColumn)
		{
			if (!CellRange.IsValid(firstRow, lastRow, firstColumn, lastColumn))
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"invalid cell range (",
					firstRow,
					", ",
					lastRow,
					", ",
					firstColumn,
					", ",
					lastColumn,
					")"
				}));
			}
			this._firstRow = firstRow;
			this._lastRow = CellRange.ConvertM1ToMax(lastRow, CellRange.LAST_ROW_INDEX);
			this._firstColumn = firstColumn;
			this._lastColumn = CellRange.ConvertM1ToMax(lastColumn, CellRange.LAST_COLUMN_INDEX);
		}

		// Token: 0x060024EA RID: 9450 RVA: 0x0006F931 File Offset: 0x0006DB31
		private static int ConvertM1ToMax(int lastIx, int maxIndex)
		{
			if (lastIx < 0)
			{
				return maxIndex;
			}
			return lastIx;
		}

		// Token: 0x060024EB RID: 9451 RVA: 0x0006F93A File Offset: 0x0006DB3A
		public bool IsFullColumnRange()
		{
			return this._firstRow == 0 && this._lastRow == CellRange.LAST_ROW_INDEX;
		}

		// Token: 0x060024EC RID: 9452 RVA: 0x0006F953 File Offset: 0x0006DB53
		public bool IsFullRowRange()
		{
			return this._firstColumn == 0 && this._lastColumn == CellRange.LAST_COLUMN_INDEX;
		}

		// Token: 0x060024ED RID: 9453 RVA: 0x0006F96C File Offset: 0x0006DB6C
		private static CellRange CreateFromRegion(Region r)
		{
			return new CellRange(r.RowFrom, r.RowTo, r.ColumnFrom, r.ColumnTo);
		}

		// Token: 0x060024EE RID: 9454 RVA: 0x0006F98B File Offset: 0x0006DB8B
		private static bool IsValid(int firstRow, int lastRow, int firstColumn, int lastColumn)
		{
			return lastRow >= 0 && lastRow <= CellRange.LAST_ROW_INDEX && firstRow >= 0 && firstRow <= CellRange.LAST_ROW_INDEX && lastColumn >= 0 && lastColumn <= CellRange.LAST_COLUMN_INDEX && firstColumn >= 0 && firstColumn <= CellRange.LAST_COLUMN_INDEX;
		}

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x060024EF RID: 9455 RVA: 0x0006F9C6 File Offset: 0x0006DBC6
		public int FirstRow
		{
			get
			{
				return this._firstRow;
			}
		}

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x060024F0 RID: 9456 RVA: 0x0006F9CE File Offset: 0x0006DBCE
		public int LastRow
		{
			get
			{
				return this._lastRow;
			}
		}

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x060024F1 RID: 9457 RVA: 0x0006F9D6 File Offset: 0x0006DBD6
		public int FirstColumn
		{
			get
			{
				return this._firstColumn;
			}
		}

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x060024F2 RID: 9458 RVA: 0x0006F9DE File Offset: 0x0006DBDE
		public int LastColumn
		{
			get
			{
				return this._lastColumn;
			}
		}

		// Token: 0x060024F3 RID: 9459 RVA: 0x0006F9E8 File Offset: 0x0006DBE8
		public int intersect(CellRange another)
		{
			int firstRow = another.FirstRow;
			int lastRow = another.LastRow;
			int firstColumn = another.FirstColumn;
			int lastColumn = another.LastColumn;
			if (CellRange.gt(this.FirstRow, lastRow) || CellRange.lt(this.LastRow, firstRow) || CellRange.gt(this.FirstColumn, lastColumn) || CellRange.lt(this.LastColumn, firstColumn))
			{
				return 1;
			}
			if (this.Contains(another))
			{
				return 3;
			}
			if (another.Contains(this))
			{
				return 4;
			}
			return 2;
		}

		// Token: 0x060024F4 RID: 9460 RVA: 0x0006FA64 File Offset: 0x0006DC64
		public static CellRange[] MergeCellRanges(CellRange[] cellRanges)
		{
			if (cellRanges.Length < 1)
			{
				return cellRanges;
			}
			IList temp = CellRange.MergeCellRanges(cellRanges);
			return CellRange.ToArray(temp);
		}

		// Token: 0x060024F5 RID: 9461 RVA: 0x0006FA88 File Offset: 0x0006DC88
		private static IList MergeCellRanges(IList cellRangeList)
		{
			while (cellRangeList.Count > 1)
			{
				bool flag = false;
				for (int i = 0; i < cellRangeList.Count; i++)
				{
					CellRange range = (CellRange)cellRangeList[i];
					for (int j = i + 1; j < cellRangeList.Count; j++)
					{
						CellRange range2 = (CellRange)cellRangeList[j];
						CellRange[] array = CellRange.MergeRanges(range, range2);
						if (array != null)
						{
							flag = true;
							cellRangeList[i] = array[0];
							cellRangeList.Remove(j--);
							for (int k = 1; k < array.Length; k++)
							{
								j++;
								cellRangeList.Insert(j, array[k]);
							}
						}
					}
				}
				if (!flag)
				{
					break;
				}
			}
			return cellRangeList;
		}

		// Token: 0x060024F6 RID: 9462 RVA: 0x0006FB40 File Offset: 0x0006DD40
		private static CellRange[] MergeRanges(CellRange range1, CellRange range2)
		{
			int num = range1.intersect(range2);
			switch (num)
			{
			case 1:
				if (range1.HasExactSharedBorder(range2))
				{
					return new CellRange[]
					{
						range1.CreateEnclosingCellRange(range2)
					};
				}
				return null;
			case 2:
				return CellRange.resolveRangeOverlap(range1, range2);
			case 3:
				return new CellRange[]
				{
					range1
				};
			case 4:
				return new CellRange[]
				{
					range2
				};
			default:
				throw new Exception("unexpected intersection result (" + num + ")");
			}
		}

		// Token: 0x060024F7 RID: 9463 RVA: 0x0006FBD0 File Offset: 0x0006DDD0
		private static CellRange[] resolveRangeOverlap(CellRange rangeA, CellRange rangeB)
		{
			if (rangeA.IsFullColumnRange())
			{
				if (rangeB.IsFullRowRange())
				{
					return null;
				}
				return rangeA.sliceUp(rangeB);
			}
			else if (rangeA.IsFullRowRange())
			{
				if (rangeB.IsFullColumnRange())
				{
					return null;
				}
				return rangeA.sliceUp(rangeB);
			}
			else
			{
				if (rangeB.IsFullColumnRange())
				{
					return rangeB.sliceUp(rangeA);
				}
				if (rangeB.IsFullRowRange())
				{
					return rangeB.sliceUp(rangeA);
				}
				return rangeA.sliceUp(rangeB);
			}
		}

		// Token: 0x060024F8 RID: 9464 RVA: 0x0006FC38 File Offset: 0x0006DE38
		private CellRange[] sliceUp(CellRange range)
		{
			ArrayList arrayList = new ArrayList();
			arrayList.Add(range);
			if (!this.IsFullColumnRange())
			{
				arrayList = CellRange.CutHorizontally(this._firstRow, arrayList);
				arrayList = CellRange.CutHorizontally(this._lastRow + 1, arrayList);
			}
			if (!this.IsFullRowRange())
			{
				arrayList = CellRange.CutVertically(this._firstColumn, arrayList);
				arrayList = CellRange.CutVertically(this._lastColumn + 1, arrayList);
			}
			CellRange[] array = CellRange.ToArray(arrayList);
			arrayList.Clear();
			arrayList.Add(this);
			foreach (CellRange cellRange in array)
			{
				if (this.intersect(cellRange) != 4)
				{
					arrayList.Add(cellRange);
				}
			}
			return CellRange.ToArray(arrayList);
		}

		// Token: 0x060024F9 RID: 9465 RVA: 0x0006FCDC File Offset: 0x0006DEDC
		private static ArrayList CutHorizontally(int cutRow, IList input)
		{
			ArrayList arrayList = new ArrayList();
			foreach (CellRange cellRange in CellRange.ToArray(input))
			{
				if (cellRange._firstRow < cutRow && cutRow < cellRange._lastRow)
				{
					arrayList.Add(new CellRange(cellRange._firstRow, cutRow, cellRange._firstColumn, cellRange._lastColumn));
					arrayList.Add(new CellRange(cutRow + 1, cellRange._lastRow, cellRange._firstColumn, cellRange._lastColumn));
				}
				else
				{
					arrayList.Add(cellRange);
				}
			}
			return arrayList;
		}

		// Token: 0x060024FA RID: 9466 RVA: 0x0006FD68 File Offset: 0x0006DF68
		private static ArrayList CutVertically(int cutColumn, ArrayList input)
		{
			ArrayList arrayList = new ArrayList();
			foreach (CellRange cellRange in CellRange.ToArray(input))
			{
				if (cellRange._firstColumn < cutColumn && cutColumn < cellRange._lastColumn)
				{
					arrayList.Add(new CellRange(cellRange._firstRow, cellRange._lastRow, cellRange._firstColumn, cutColumn));
					arrayList.Add(new CellRange(cellRange._firstRow, cellRange._lastRow, cutColumn + 1, cellRange._lastColumn));
				}
				else
				{
					arrayList.Add(cellRange);
				}
			}
			return arrayList;
		}

		// Token: 0x060024FB RID: 9467 RVA: 0x0006FDF4 File Offset: 0x0006DFF4
		private static CellRange[] ToArray(IList temp)
		{
			CellRange[] array = new CellRange[temp.Count];
			IEnumerator enumerator = temp.GetEnumerator();
			int num = 0;
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				array[num] = (CellRange)obj;
			}
			return array;
		}

		// Token: 0x060024FC RID: 9468 RVA: 0x0006FE30 File Offset: 0x0006E030
		public static CellRange[] ConvertRegionsToCellRanges(Region[] regions)
		{
			CellRange[] array = new CellRange[regions.Length];
			for (int i = 0; i < regions.Length; i++)
			{
				array[i] = CellRange.CreateFromRegion(regions[i]);
			}
			return array;
		}

		// Token: 0x060024FD RID: 9469 RVA: 0x0006FE60 File Offset: 0x0006E060
		public static Region[] ConvertCellRangesToRegions(CellRange[] cellRanges)
		{
			int num = cellRanges.Length;
			if (num < 1)
			{
				return CellRange.EMPTY_REGION_ARRAY;
			}
			Region[] array = new Region[num];
			for (int num2 = 0; num2 != num; num2++)
			{
				array[num2] = cellRanges[num2].ConvertToRegion();
			}
			return array;
		}

		// Token: 0x060024FE RID: 9470 RVA: 0x0006FE9A File Offset: 0x0006E09A
		private Region ConvertToRegion()
		{
			return new Region(this._firstRow, (int)((short)this._firstColumn), this._lastRow, (int)((short)this._lastColumn));
		}

		// Token: 0x060024FF RID: 9471 RVA: 0x0006FEBC File Offset: 0x0006E0BC
		public bool Contains(CellRange range)
		{
			int firstRow = range.FirstRow;
			int lastRow = range.LastRow;
			int firstColumn = range.FirstColumn;
			int lastColumn = range.LastColumn;
			return CellRange.le(this.FirstRow, firstRow) && CellRange.ge(this.LastRow, lastRow) && CellRange.le(this.FirstColumn, firstColumn) && CellRange.ge(this.LastColumn, lastColumn);
		}

		// Token: 0x06002500 RID: 9472 RVA: 0x0006FF1D File Offset: 0x0006E11D
		public bool Contains(int row, short column)
		{
			return CellRange.le(this.FirstRow, row) && CellRange.ge(this.LastRow, row) && CellRange.le(this.FirstColumn, (int)column) && CellRange.ge(this.LastColumn, (int)column);
		}

		// Token: 0x06002501 RID: 9473 RVA: 0x0006FF58 File Offset: 0x0006E158
		public bool HasExactSharedBorder(CellRange range)
		{
			int firstRow = range._firstRow;
			int lastRow = range._lastRow;
			int firstColumn = range._firstColumn;
			int lastColumn = range._lastColumn;
			if ((this._firstRow > 0 && this._firstRow - 1 == lastRow) || (firstRow > 0 && firstRow - 1 == this._lastRow))
			{
				return this._firstColumn == firstColumn && this._lastColumn == lastColumn;
			}
			return ((this._firstColumn > 0 && this._firstColumn - 1 == lastColumn) || (firstColumn > 0 && this._lastColumn == firstColumn - 1)) && this._firstRow == firstRow && this._lastRow == lastRow;
		}

		// Token: 0x06002502 RID: 9474 RVA: 0x0006FFF4 File Offset: 0x0006E1F4
		public CellRange CreateEnclosingCellRange(CellRange range)
		{
			if (range == null)
			{
				return this.CloneCellRange();
			}
			return new CellRange(CellRange.lt(range.FirstRow, this.FirstRow) ? range.FirstRow : this.FirstRow, CellRange.gt(range.LastRow, this.LastRow) ? range.LastRow : this.LastRow, CellRange.lt(range.FirstColumn, this.FirstColumn) ? range.FirstColumn : this.FirstColumn, CellRange.gt(range.LastColumn, this.LastColumn) ? range.LastColumn : this.LastColumn);
		}

		// Token: 0x06002503 RID: 9475 RVA: 0x00070096 File Offset: 0x0006E296
		public CellRange CloneCellRange()
		{
			return new CellRange(this.FirstRow, this.LastRow, this.FirstColumn, this.LastColumn);
		}

		// Token: 0x06002504 RID: 9476 RVA: 0x000700B5 File Offset: 0x0006E2B5
		private static bool lt(int a, int b)
		{
			return a != -1 && (b == -1 || a < b);
		}

		// Token: 0x06002505 RID: 9477 RVA: 0x000700C7 File Offset: 0x0006E2C7
		private static bool le(int a, int b)
		{
			return a == b || CellRange.lt(a, b);
		}

		// Token: 0x06002506 RID: 9478 RVA: 0x000700D6 File Offset: 0x0006E2D6
		private static bool gt(int a, int b)
		{
			return CellRange.lt(b, a);
		}

		// Token: 0x06002507 RID: 9479 RVA: 0x000700DF File Offset: 0x0006E2DF
		private static bool ge(int a, int b)
		{
			return !CellRange.lt(a, b);
		}

		// Token: 0x06002508 RID: 9480 RVA: 0x000700EC File Offset: 0x0006E2EC
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"(",
				this.FirstRow,
				",",
				this.LastRow,
				",",
				this.FirstColumn,
				",",
				this.LastColumn,
				")"
			});
		}

		// Token: 0x0400124C RID: 4684
		public const int NO_INTERSECTION = 1;

		// Token: 0x0400124D RID: 4685
		public const int OVERLAP = 2;

		// Token: 0x0400124E RID: 4686
		public const int INSIDE = 3;

		// Token: 0x0400124F RID: 4687
		public const int ENCLOSES = 4;

		// Token: 0x04001250 RID: 4688
		private static int LAST_ROW_INDEX = 65535;

		// Token: 0x04001251 RID: 4689
		private static int LAST_COLUMN_INDEX = 255;

		// Token: 0x04001252 RID: 4690
		private static Region[] EMPTY_REGION_ARRAY = new Region[0];

		// Token: 0x04001253 RID: 4691
		private int _firstRow;

		// Token: 0x04001254 RID: 4692
		private int _lastRow;

		// Token: 0x04001255 RID: 4693
		private int _firstColumn;

		// Token: 0x04001256 RID: 4694
		private int _lastColumn;
	}
}

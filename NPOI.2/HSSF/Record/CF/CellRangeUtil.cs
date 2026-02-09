using System;
using System.Collections;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record.CF
{
	// Token: 0x0200014E RID: 334
	public class CellRangeUtil
	{
		// Token: 0x06000BFB RID: 3067 RVA: 0x0001D1E5 File Offset: 0x0001B3E5
		private CellRangeUtil()
		{
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x0001D1F0 File Offset: 0x0001B3F0
		public static int Intersect(CellRangeAddress crA, CellRangeAddress crB)
		{
			int firstRow = crB.FirstRow;
			int lastRow = crB.LastRow;
			int firstColumn = crB.FirstColumn;
			int lastColumn = crB.LastColumn;
			if (CellRangeUtil.gt(crA.FirstRow, lastRow) || CellRangeUtil.lt(crA.LastRow, firstRow) || CellRangeUtil.gt(crA.FirstColumn, lastColumn) || CellRangeUtil.lt(crA.LastColumn, firstColumn))
			{
				return 1;
			}
			if (CellRangeUtil.Contains(crA, crB))
			{
				return 3;
			}
			if (CellRangeUtil.Contains(crB, crA))
			{
				return 4;
			}
			return 2;
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x0001D26C File Offset: 0x0001B46C
		public static CellRangeAddress[] MergeCellRanges(CellRangeAddress[] cellRanges)
		{
			if (cellRanges.Length < 1)
			{
				return cellRanges;
			}
			ArrayList temp = CellRangeUtil.MergeCellRanges(Arrays.AsList(cellRanges));
			return CellRangeUtil.ToArray(temp);
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x0001D294 File Offset: 0x0001B494
		private static ArrayList MergeCellRanges(ArrayList cellRangeList)
		{
			while (cellRangeList.Count > 1)
			{
				bool flag = false;
				for (int i = 0; i < cellRangeList.Count; i++)
				{
					CellRangeAddress range = (CellRangeAddress)cellRangeList[i];
					for (int j = i + 1; j < cellRangeList.Count; j++)
					{
						CellRangeAddress range2 = (CellRangeAddress)cellRangeList[j];
						CellRangeAddress[] array = CellRangeUtil.MergeRanges(range, range2);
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

		// Token: 0x06000BFF RID: 3071 RVA: 0x0001D34C File Offset: 0x0001B54C
		private static CellRangeAddress[] MergeRanges(CellRangeAddress range1, CellRangeAddress range2)
		{
			int num = CellRangeUtil.Intersect(range1, range2);
			switch (num)
			{
			case 1:
				if (CellRangeUtil.HasExactSharedBorder(range1, range2))
				{
					return new CellRangeAddress[]
					{
						CellRangeUtil.CreateEnclosingCellRange(range1, range2)
					};
				}
				return null;
			case 2:
				return CellRangeUtil.ResolveRangeOverlap(range1, range2);
			case 3:
				return new CellRangeAddress[]
				{
					range1
				};
			case 4:
				return new CellRangeAddress[]
				{
					range2
				};
			default:
				throw new InvalidOperationException("unexpected intersection result (" + num + ")");
			}
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x0001D3DC File Offset: 0x0001B5DC
		private static CellRangeAddress[] ResolveRangeOverlap(CellRangeAddress rangeA, CellRangeAddress rangeB)
		{
			if (rangeA.IsFullColumnRange)
			{
				if (rangeA.IsFullRowRange)
				{
					return null;
				}
				return CellRangeUtil.SliceUp(rangeA, rangeB);
			}
			else if (rangeA.IsFullRowRange)
			{
				if (rangeB.IsFullColumnRange)
				{
					return null;
				}
				return CellRangeUtil.SliceUp(rangeA, rangeB);
			}
			else
			{
				if (rangeB.IsFullColumnRange)
				{
					return CellRangeUtil.SliceUp(rangeB, rangeA);
				}
				if (rangeB.IsFullRowRange)
				{
					return CellRangeUtil.SliceUp(rangeB, rangeA);
				}
				return CellRangeUtil.SliceUp(rangeA, rangeB);
			}
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x0001D444 File Offset: 0x0001B644
		private static CellRangeAddress[] SliceUp(CellRangeAddress crA, CellRangeAddress crB)
		{
			ArrayList arrayList = new ArrayList();
			arrayList.Add(crB);
			if (!crA.IsFullColumnRange)
			{
				arrayList = CellRangeUtil.CutHorizontally(crA.FirstRow, arrayList);
				arrayList = CellRangeUtil.CutHorizontally(crA.LastRow + 1, arrayList);
			}
			if (!crA.IsFullRowRange)
			{
				arrayList = CellRangeUtil.CutVertically(crA.FirstColumn, arrayList);
				arrayList = CellRangeUtil.CutVertically(crA.LastColumn + 1, arrayList);
			}
			CellRangeAddress[] array = CellRangeUtil.ToArray(arrayList);
			arrayList.Clear();
			arrayList.Add(crA);
			foreach (CellRangeAddress cellRangeAddress in array)
			{
				if (CellRangeUtil.Intersect(crA, cellRangeAddress) != 4)
				{
					arrayList.Add(cellRangeAddress);
				}
			}
			return CellRangeUtil.ToArray(arrayList);
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x0001D4E8 File Offset: 0x0001B6E8
		private static ArrayList CutHorizontally(int cutRow, ArrayList input)
		{
			ArrayList arrayList = new ArrayList();
			foreach (CellRangeAddress cellRangeAddress in CellRangeUtil.ToArray(input))
			{
				if (cellRangeAddress.FirstRow < cutRow && cutRow < cellRangeAddress.LastRow)
				{
					arrayList.Add(new CellRangeAddress(cellRangeAddress.FirstRow, cutRow, cellRangeAddress.FirstColumn, cellRangeAddress.LastColumn));
					arrayList.Add(new CellRangeAddress(cutRow + 1, cellRangeAddress.LastRow, cellRangeAddress.FirstColumn, cellRangeAddress.LastColumn));
				}
				else
				{
					arrayList.Add(cellRangeAddress);
				}
			}
			return arrayList;
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x0001D574 File Offset: 0x0001B774
		private static ArrayList CutVertically(int cutColumn, ArrayList input)
		{
			ArrayList arrayList = new ArrayList();
			foreach (CellRangeAddress cellRangeAddress in CellRangeUtil.ToArray(input))
			{
				if (cellRangeAddress.FirstColumn < cutColumn && cutColumn < cellRangeAddress.LastColumn)
				{
					arrayList.Add(new CellRangeAddress(cellRangeAddress.FirstRow, cellRangeAddress.LastRow, cellRangeAddress.FirstColumn, cutColumn));
					arrayList.Add(new CellRangeAddress(cellRangeAddress.FirstRow, cellRangeAddress.LastRow, cutColumn + 1, cellRangeAddress.LastColumn));
				}
				else
				{
					arrayList.Add(cellRangeAddress);
				}
			}
			return arrayList;
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x0001D600 File Offset: 0x0001B800
		private static CellRangeAddress[] ToArray(ArrayList temp)
		{
			CellRangeAddress[] array = new CellRangeAddress[temp.Count];
			return (CellRangeAddress[])temp.ToArray(typeof(CellRangeAddress));
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x0001D630 File Offset: 0x0001B830
		public static bool Contains(CellRangeAddress crA, CellRangeAddress crB)
		{
			int firstRow = crB.FirstRow;
			int lastRow = crB.LastRow;
			int firstColumn = crB.FirstColumn;
			int lastColumn = crB.LastColumn;
			return CellRangeUtil.le(crA.FirstRow, firstRow) && CellRangeUtil.ge(crA.LastRow, lastRow) && CellRangeUtil.le(crA.FirstColumn, firstColumn) && CellRangeUtil.ge(crA.LastColumn, lastColumn);
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x0001D694 File Offset: 0x0001B894
		public static bool HasExactSharedBorder(CellRangeAddress crA, CellRangeAddress crB)
		{
			int firstRow = crB.FirstRow;
			int lastRow = crB.LastRow;
			int firstColumn = crB.FirstColumn;
			int lastColumn = crB.LastColumn;
			if ((crA.FirstRow > 0 && crA.FirstRow - 1 == lastRow) || (firstRow > 0 && firstRow - 1 == crA.LastRow))
			{
				return crA.FirstColumn == firstColumn && crA.LastColumn == lastColumn;
			}
			return ((crA.FirstColumn > 0 && crA.FirstColumn - 1 == lastColumn) || (firstColumn > 0 && crA.LastColumn == firstColumn - 1)) && crA.FirstRow == firstRow && crA.LastRow == lastRow;
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x0001D730 File Offset: 0x0001B930
		public static CellRangeAddress CreateEnclosingCellRange(CellRangeAddress crA, CellRangeAddress crB)
		{
			if (crB == null)
			{
				return crA.Copy();
			}
			return new CellRangeAddress(CellRangeUtil.lt(crB.FirstRow, crA.FirstRow) ? crB.FirstRow : crA.FirstRow, CellRangeUtil.gt(crB.LastRow, crA.LastRow) ? crB.LastRow : crA.LastRow, CellRangeUtil.lt(crB.FirstColumn, crA.FirstColumn) ? crB.FirstColumn : crA.FirstColumn, CellRangeUtil.gt(crB.LastColumn, crA.LastColumn) ? crB.LastColumn : crA.LastColumn);
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x0001D7D0 File Offset: 0x0001B9D0
		private static bool lt(int a, int b)
		{
			return a != -1 && (b == -1 || a < b);
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x0001D7E2 File Offset: 0x0001B9E2
		private static bool le(int a, int b)
		{
			return a == b || CellRangeUtil.lt(a, b);
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x0001D7F1 File Offset: 0x0001B9F1
		private static bool gt(int a, int b)
		{
			return CellRangeUtil.lt(b, a);
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x0001D7FA File Offset: 0x0001B9FA
		private static bool ge(int a, int b)
		{
			return !CellRangeUtil.lt(a, b);
		}

		// Token: 0x04000486 RID: 1158
		public const int NO_INTERSECTION = 1;

		// Token: 0x04000487 RID: 1159
		public const int OVERLAP = 2;

		// Token: 0x04000488 RID: 1160
		public const int INSIDE = 3;

		// Token: 0x04000489 RID: 1161
		public const int ENCLOSES = 4;
	}
}

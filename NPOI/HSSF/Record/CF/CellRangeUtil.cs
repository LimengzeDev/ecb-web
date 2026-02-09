using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.SS.Util;

namespace NPOI.HSSF.Record.CF
{
	// Token: 0x020001C6 RID: 454
	public class CellRangeUtil
	{
		// Token: 0x06000F80 RID: 3968 RVA: 0x0003B02F File Offset: 0x0003922F
		private CellRangeUtil()
		{
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x0003B038 File Offset: 0x00039238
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

		// Token: 0x06000F82 RID: 3970 RVA: 0x0003B0B4 File Offset: 0x000392B4
		public static CellRangeAddress[] MergeCellRanges(CellRangeAddress[] cellRanges)
		{
			if (cellRanges.Length < 1)
			{
				return cellRanges;
			}
			List<CellRangeAddress> cellRangeList = new List<CellRangeAddress>(cellRanges);
			List<CellRangeAddress> list = CellRangeUtil.MergeCellRanges(cellRangeList);
			return list.ToArray();
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x0003B0E0 File Offset: 0x000392E0
		private static List<CellRangeAddress> MergeCellRanges(List<CellRangeAddress> cellRangeList)
		{
			while (cellRangeList.Count > 1)
			{
				bool flag = false;
				for (int i = 0; i < cellRangeList.Count; i++)
				{
					CellRangeAddress range = cellRangeList[i];
					for (int j = i + 1; j < cellRangeList.Count; j++)
					{
						CellRangeAddress range2 = cellRangeList[j];
						CellRangeAddress[] array = CellRangeUtil.MergeRanges(range, range2);
						if (array != null)
						{
							flag = true;
							cellRangeList[i] = array[0];
							cellRangeList.RemoveAt(j--);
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

		// Token: 0x06000F84 RID: 3972 RVA: 0x0003B184 File Offset: 0x00039384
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
				return null;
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

		// Token: 0x06000F85 RID: 3973 RVA: 0x0003B20C File Offset: 0x0003940C
		private static CellRangeAddress[] ToArray(ArrayList temp)
		{
			CellRangeAddress[] array = new CellRangeAddress[temp.Count];
			return (CellRangeAddress[])temp.ToArray(typeof(CellRangeAddress));
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x0003B23C File Offset: 0x0003943C
		public static bool Contains(CellRangeAddress crA, CellRangeAddress crB)
		{
			int firstRow = crB.FirstRow;
			int lastRow = crB.LastRow;
			int firstColumn = crB.FirstColumn;
			int lastColumn = crB.LastColumn;
			return CellRangeUtil.le(crA.FirstRow, firstRow) && CellRangeUtil.ge(crA.LastRow, lastRow) && CellRangeUtil.le(crA.FirstColumn, firstColumn) && CellRangeUtil.ge(crA.LastColumn, lastColumn);
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x0003B2A0 File Offset: 0x000394A0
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

		// Token: 0x06000F88 RID: 3976 RVA: 0x0003B33C File Offset: 0x0003953C
		public static CellRangeAddress CreateEnclosingCellRange(CellRangeAddress crA, CellRangeAddress crB)
		{
			if (crB == null)
			{
				return crA.Copy();
			}
			return new CellRangeAddress(CellRangeUtil.lt(crB.FirstRow, crA.FirstRow) ? crB.FirstRow : crA.FirstRow, CellRangeUtil.gt(crB.LastRow, crA.LastRow) ? crB.LastRow : crA.LastRow, CellRangeUtil.lt(crB.FirstColumn, crA.FirstColumn) ? crB.FirstColumn : crA.FirstColumn, CellRangeUtil.gt(crB.LastColumn, crA.LastColumn) ? crB.LastColumn : crA.LastColumn);
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x0003B3DC File Offset: 0x000395DC
		private static bool lt(int a, int b)
		{
			return a != -1 && (b == -1 || a < b);
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x0003B3EE File Offset: 0x000395EE
		private static bool le(int a, int b)
		{
			return a == b || CellRangeUtil.lt(a, b);
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x0003B3FD File Offset: 0x000395FD
		private static bool gt(int a, int b)
		{
			return CellRangeUtil.lt(b, a);
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x0003B406 File Offset: 0x00039606
		private static bool ge(int a, int b)
		{
			return !CellRangeUtil.lt(a, b);
		}

		// Token: 0x040008FF RID: 2303
		public const int NO_INTERSECTION = 1;

		// Token: 0x04000900 RID: 2304
		public const int OVERLAP = 2;

		// Token: 0x04000901 RID: 2305
		public const int INSIDE = 3;

		// Token: 0x04000902 RID: 2306
		public const int ENCLOSES = 4;
	}
}

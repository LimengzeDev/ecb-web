using System;
using System.Collections.Generic;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.Util.Collections;
using NPOI.XSSF.Util;

namespace NPOI.XSSF.UserModel.Helpers
{
	// Token: 0x02000033 RID: 51
	public class ColumnHelper
	{
		// Token: 0x0600024F RID: 591 RVA: 0x0000B0D1 File Offset: 0x000092D1
		public ColumnHelper(CT_Worksheet worksheet)
		{
			this.worksheet = worksheet;
			this.CleanColumns();
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000B0E8 File Offset: 0x000092E8
		public void CleanColumns()
		{
			this.newCols = new CT_Cols();
			CT_Cols ct_Cols = new CT_Cols();
			List<CT_Cols> colsList = this.worksheet.GetColsList();
			if (colsList == null)
			{
				return;
			}
			foreach (CT_Cols ct_Cols2 in colsList)
			{
				foreach (CT_Col col in ct_Cols2.GetColList())
				{
					this.CloneCol(ct_Cols, col);
				}
			}
			ColumnHelper.SortColumns(ct_Cols);
			CT_Col[] flattenedColsArray = ct_Cols.GetColList().ToArray();
			this.SweepCleanColumns(this.newCols, flattenedColsArray, null);
			int count = colsList.Count;
			for (int i = count - 1; i >= 0; i--)
			{
				this.worksheet.RemoveCols(i);
			}
			this.worksheet.AddNewCols();
			this.worksheet.SetColsArray(0, this.newCols);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000B200 File Offset: 0x00009400
		public static void SortColumns(CT_Cols newCols)
		{
			List<CT_Col> colList = newCols.GetColList();
			colList.Sort(new CTColComparator());
			newCols.SetColArray(colList);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000B228 File Offset: 0x00009428
		public CT_Col CloneCol(CT_Cols cols, CT_Col col)
		{
			CT_Col ct_Col = cols.AddNewCol();
			ct_Col.min = col.min;
			ct_Col.max = col.max;
			this.SetColumnAttributes(col, ct_Col);
			return ct_Col;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000B25D File Offset: 0x0000945D
		public CT_Col GetColumn(long index, bool splitColumns)
		{
			return this.GetColumn1Based(index + 1L, splitColumns);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000B26C File Offset: 0x0000946C
		public CT_Col GetColumn1Based(long index1, bool splitColumns)
		{
			CT_Cols colsArray = this.worksheet.GetColsArray(0);
			foreach (CT_Col ct_Col in colsArray.GetColList().ToArray())
			{
				long num = (long)((ulong)ct_Col.min);
				long num2 = (long)((ulong)ct_Col.max);
				if (num <= index1 && num2 >= index1)
				{
					if (splitColumns)
					{
						if (num < index1)
						{
							this.insertCol(colsArray, num, index1 - 1L, new CT_Col[]
							{
								ct_Col
							});
						}
						if (num2 > index1)
						{
							this.insertCol(colsArray, index1 + 1L, num2, new CT_Col[]
							{
								ct_Col
							});
						}
						ct_Col.min = (uint)index1;
						ct_Col.max = (uint)index1;
					}
					return ct_Col;
				}
			}
			return null;
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000B320 File Offset: 0x00009520
		public CT_Cols AddCleanColIntoCols(CT_Cols cols, CT_Col col)
		{
			CT_Cols ct_Cols = new CT_Cols();
			foreach (CT_Col col2 in cols.GetColList())
			{
				this.CloneCol(ct_Cols, col2);
			}
			this.CloneCol(ct_Cols, col);
			ColumnHelper.SortColumns(ct_Cols);
			CT_Col[] array = ct_Cols.GetColList().ToArray();
			CT_Cols ct_Cols2 = new CT_Cols();
			this.SweepCleanColumns(ct_Cols2, array, col);
			array = ct_Cols2.GetColList().ToArray();
			cols.SetColArray(array);
			return ct_Cols2;
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000B3BC File Offset: 0x000095BC
		private void SweepCleanColumns(CT_Cols cols, CT_Col[] flattenedColsArray, CT_Col overrideColumn)
		{
			List<CT_Col> list = new List<CT_Col>(flattenedColsArray);
			ColumnHelper.TreeSet<CT_Col> treeSet = new ColumnHelper.TreeSet<CT_Col>(CTColComparator.BY_MAX);
			list.GetEnumerator();
			CT_Col overrideColumn2 = null;
			long num = 0L;
			long num2 = 0L;
			IList<CT_Col> list2 = new List<CT_Col>();
			int num3 = -1;
			while (num3 + 1 < list.Count)
			{
				num3++;
				CT_Col ct_Col = list[num3];
				long num4 = (long)((ulong)ct_Col.min);
				long num5 = (long)((ulong)ct_Col.max);
				long num6 = (num5 > num2) ? num5 : num2;
				if (num3 + 1 < list.Count)
				{
					num6 = (long)((ulong)list[num3 + 1].min);
				}
				IEnumerator<CT_Col> enumerator = treeSet.GetEnumerator();
				list2.Clear();
				while (enumerator.MoveNext())
				{
					CT_Col ct_Col2 = enumerator.Current;
					if (num4 <= (long)((ulong)ct_Col2.max))
					{
						break;
					}
					list2.Add(ct_Col2);
				}
				foreach (CT_Col item in list2)
				{
					treeSet.Remove(item);
				}
				if (treeSet.Count != 0 && num < num4)
				{
					CT_Col[] array = new CT_Col[treeSet.Count];
					treeSet.CopyTo(array);
					this.insertCol(cols, num, num4 - 1L, array, true, overrideColumn2);
				}
				treeSet.Add(ct_Col);
				if (num5 > num2)
				{
					num2 = num5;
				}
				if (ct_Col.Equals(overrideColumn))
				{
					overrideColumn2 = overrideColumn;
				}
				while (num4 <= num6 && treeSet.Count != 0)
				{
					HashSet<CT_Col> hashSet = new HashSet<CT_Col>();
					CT_Col ct_Col3 = treeSet.First();
					long num7 = (long)((ulong)ct_Col3.max);
					hashSet.Add(ct_Col3);
					for (;;)
					{
						CT_Col ct_Col4 = treeSet.Higher(ct_Col3);
						if (ct_Col4 == null || (ulong)ct_Col4.max != (ulong)num7)
						{
							break;
						}
						ct_Col3 = ct_Col4;
						hashSet.Add(ct_Col3);
						if (num5 > num2)
						{
							num2 = num5;
						}
						if (ct_Col.Equals(overrideColumn))
						{
							overrideColumn2 = overrideColumn;
						}
					}
					if (num7 < num6 || num3 + 1 >= list.Count)
					{
						CT_Col[] array2 = new CT_Col[treeSet.Count];
						treeSet.CopyTo(array2);
						this.insertCol(cols, num4, num7, array2, true, overrideColumn2);
						if (num3 + 1 < list.Count)
						{
							if (num6 > num7)
							{
								foreach (CT_Col item2 in hashSet)
								{
									treeSet.Remove(item2);
								}
								if (hashSet.Contains(overrideColumn))
								{
									overrideColumn2 = null;
								}
							}
						}
						else
						{
							foreach (CT_Col item3 in hashSet)
							{
								treeSet.Remove(item3);
							}
							if (hashSet.Contains(overrideColumn))
							{
								overrideColumn2 = null;
							}
						}
						num4 = (num = num7 + 1L);
					}
					else
					{
						num = num4;
						num4 = num6 + 1L;
					}
				}
			}
			ColumnHelper.SortColumns(cols);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000B6A8 File Offset: 0x000098A8
		private CT_Col insertCol(CT_Cols cols, long min, long max, CT_Col[] colsWithAttributes)
		{
			return this.insertCol(cols, min, max, colsWithAttributes, false, null);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000B6B8 File Offset: 0x000098B8
		private CT_Col insertCol(CT_Cols cols, long min, long max, CT_Col[] colsWithAttributes, bool ignoreExistsCheck, CT_Col overrideColumn)
		{
			if (ignoreExistsCheck || !this.columnExists(cols, min, max))
			{
				CT_Col ct_Col = cols.InsertNewCol(0);
				ct_Col.min = (uint)min;
				ct_Col.max = (uint)max;
				foreach (CT_Col fromCol in colsWithAttributes)
				{
					this.SetColumnAttributes(fromCol, ct_Col);
				}
				if (overrideColumn != null)
				{
					this.SetColumnAttributes(overrideColumn, ct_Col);
				}
				return ct_Col;
			}
			return null;
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000B719 File Offset: 0x00009919
		public bool columnExists(CT_Cols cols, long index)
		{
			return this.columnExists1Based(cols, index + 1L);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000B728 File Offset: 0x00009928
		private bool columnExists1Based(CT_Cols cols, long index1)
		{
			for (int i = 0; i < cols.sizeOfColArray(); i++)
			{
				if ((ulong)cols.GetColArray(i).min == (ulong)index1)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000B75C File Offset: 0x0000995C
		public void SetColumnAttributes(CT_Col fromCol, CT_Col toCol)
		{
			if (fromCol.IsSetBestFit())
			{
				toCol.bestFit = fromCol.bestFit;
			}
			if (fromCol.IsSetCustomWidth())
			{
				toCol.customWidth = fromCol.customWidth;
			}
			if (fromCol.IsSetHidden())
			{
				toCol.hidden = fromCol.hidden;
			}
			if (fromCol.IsSetStyle())
			{
				toCol.style = fromCol.style;
			}
			if (fromCol.IsSetWidth())
			{
				toCol.width = fromCol.width;
				toCol.widthSpecified = fromCol.widthSpecified;
			}
			if (fromCol.IsSetCollapsed())
			{
				toCol.collapsed = fromCol.collapsed;
				toCol.collapsedSpecified = fromCol.collapsedSpecified;
			}
			if (fromCol.IsSetPhonetic())
			{
				toCol.phonetic = fromCol.phonetic;
			}
			if (fromCol.IsSetOutlineLevel())
			{
				toCol.outlineLevel = fromCol.outlineLevel;
			}
			if (fromCol.IsSetCollapsed())
			{
				toCol.collapsed = fromCol.collapsed;
			}
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000B838 File Offset: 0x00009A38
		public void SetColBestFit(long index, bool bestFit)
		{
			CT_Col orCreateColumn1Based = this.GetOrCreateColumn1Based(index + 1L, false);
			orCreateColumn1Based.bestFit = bestFit;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000B858 File Offset: 0x00009A58
		public void SetCustomWidth(long index, bool width)
		{
			CT_Col orCreateColumn1Based = this.GetOrCreateColumn1Based(index + 1L, true);
			orCreateColumn1Based.customWidth = width;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000B878 File Offset: 0x00009A78
		public void SetColWidth(long index, double width)
		{
			CT_Col orCreateColumn1Based = this.GetOrCreateColumn1Based(index + 1L, true);
			orCreateColumn1Based.width = width;
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000B898 File Offset: 0x00009A98
		public void SetColHidden(long index, bool hidden)
		{
			CT_Col orCreateColumn1Based = this.GetOrCreateColumn1Based(index + 1L, true);
			orCreateColumn1Based.hidden = hidden;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000B8B8 File Offset: 0x00009AB8
		internal CT_Col GetOrCreateColumn1Based(long index1, bool splitColumns)
		{
			CT_Col ct_Col = this.GetColumn1Based(index1, splitColumns);
			if (ct_Col == null)
			{
				ct_Col = this.worksheet.GetColsArray(0).AddNewCol();
				ct_Col.min = (uint)index1;
				ct_Col.max = (uint)index1;
			}
			return ct_Col;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000B8F4 File Offset: 0x00009AF4
		public void SetColDefaultStyle(long index, ICellStyle style)
		{
			this.SetColDefaultStyle(index, (int)style.Index);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000B904 File Offset: 0x00009B04
		public void SetColDefaultStyle(long index, int styleId)
		{
			CT_Col orCreateColumn1Based = this.GetOrCreateColumn1Based(index + 1L, true);
			orCreateColumn1Based.style = new uint?((uint)styleId);
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000B92C File Offset: 0x00009B2C
		public int GetColDefaultStyle(long index)
		{
			if (this.GetColumn(index, false) != null)
			{
				return (int)this.GetColumn(index, false).style.Value;
			}
			return -1;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000B95C File Offset: 0x00009B5C
		private bool columnExists(CT_Cols cols, long min, long max)
		{
			for (int i = 0; i < cols.sizeOfColArray(); i++)
			{
				if ((ulong)cols.GetColArray(i).min == (ulong)min && (ulong)cols.GetColArray(i).max == (ulong)max)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000B9A0 File Offset: 0x00009BA0
		public int GetIndexOfColumn(CT_Cols cols, CT_Col col)
		{
			for (int i = 0; i < cols.sizeOfColArray(); i++)
			{
				if (cols.GetColArray(i).min == col.min && cols.GetColArray(i).max == col.max)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x040000B8 RID: 184
		private CT_Worksheet worksheet;

		// Token: 0x040000B9 RID: 185
		private CT_Cols newCols;

		// Token: 0x02000034 RID: 52
		public class TreeSet<T>
		{
			// Token: 0x06000266 RID: 614 RVA: 0x0000B9E9 File Offset: 0x00009BE9
			public TreeSet(IComparer<T> comparer)
			{
				this.innerObj = new SortedList<T, object>(comparer);
			}

			// Token: 0x06000267 RID: 615 RVA: 0x0000BA00 File Offset: 0x00009C00
			public T First()
			{
				IEnumerator<T> enumerator = this.innerObj.Keys.GetEnumerator();
				if (enumerator.MoveNext())
				{
					return enumerator.Current;
				}
				return default(T);
			}

			// Token: 0x06000268 RID: 616 RVA: 0x0000BA38 File Offset: 0x00009C38
			public T Higher(T element)
			{
				IEnumerator<T> enumerator = this.innerObj.Keys.GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (this.innerObj.Comparer.Compare(enumerator.Current, element) > 0)
					{
						return enumerator.Current;
					}
				}
				return default(T);
			}

			// Token: 0x06000269 RID: 617 RVA: 0x0000BA8A File Offset: 0x00009C8A
			public void Add(T item)
			{
				if (!this.innerObj.ContainsKey(item))
				{
					this.innerObj.Add(item, null);
				}
			}

			// Token: 0x0600026A RID: 618 RVA: 0x0000BAA7 File Offset: 0x00009CA7
			public bool Remove(T item)
			{
				return this.innerObj.Remove(item);
			}

			// Token: 0x1700006F RID: 111
			// (get) Token: 0x0600026B RID: 619 RVA: 0x0000BAB5 File Offset: 0x00009CB5
			public int Count
			{
				get
				{
					return this.innerObj.Count;
				}
			}

			// Token: 0x0600026C RID: 620 RVA: 0x0000BAC4 File Offset: 0x00009CC4
			public void CopyTo(T[] target)
			{
				for (int i = 0; i < this.innerObj.Count; i++)
				{
					target[i] = this.innerObj.Keys[i];
				}
			}

			// Token: 0x0600026D RID: 621 RVA: 0x0000BAFF File Offset: 0x00009CFF
			public IEnumerator<T> GetEnumerator()
			{
				return this.innerObj.Keys.GetEnumerator();
			}

			// Token: 0x040000BA RID: 186
			private SortedList<T, object> innerObj;
		}
	}
}

using System;
using System.Collections;
using System.Globalization;
using NPOI.HSSF.Model;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x0200019C RID: 412
	public class ColumnInfoRecordsAggregate : RecordAggregate
	{
		// Token: 0x06000D6B RID: 3435 RVA: 0x00034B7E File Offset: 0x00032D7E
		public ColumnInfoRecordsAggregate()
		{
			this.records = new ArrayList();
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x00034B94 File Offset: 0x00032D94
		public ColumnInfoRecordsAggregate(RecordStream rs) : this()
		{
			bool flag = true;
			ColumnInfoRecord columnInfoRecord = null;
			while (rs.PeekNextClass() == typeof(ColumnInfoRecord))
			{
				ColumnInfoRecord columnInfoRecord2 = (ColumnInfoRecord)rs.GetNext();
				this.records.Add(columnInfoRecord2);
				if (columnInfoRecord != null && ColumnInfoRecordsAggregate.CIRComparator.CompareColInfos(columnInfoRecord, columnInfoRecord2) > 0)
				{
					flag = false;
				}
				columnInfoRecord = columnInfoRecord2;
			}
			if (this.records.Count < 1)
			{
				throw new InvalidOperationException("No column info records found");
			}
			if (!flag)
			{
				this.records.Sort(ColumnInfoRecordsAggregate.CIRComparator.instance);
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000D6D RID: 3437 RVA: 0x00034C1A File Offset: 0x00032E1A
		public override short Sid
		{
			get
			{
				return -1012;
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000D6E RID: 3438 RVA: 0x00034C21 File Offset: 0x00032E21
		public int NumColumns
		{
			get
			{
				return this.records.Count;
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000D6F RID: 3439 RVA: 0x00034C30 File Offset: 0x00032E30
		public override int RecordSize
		{
			get
			{
				int num = 0;
				foreach (object obj in this.records)
				{
					num += ((ColumnInfoRecord)obj).RecordSize;
				}
				return num;
			}
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x00034C69 File Offset: 0x00032E69
		public IEnumerator GetEnumerator()
		{
			return this.records.GetEnumerator();
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x00034C78 File Offset: 0x00032E78
		public object Clone()
		{
			ColumnInfoRecordsAggregate columnInfoRecordsAggregate = new ColumnInfoRecordsAggregate();
			for (int i = 0; i < this.records.Count; i++)
			{
				ColumnInfoRecord columnInfoRecord = (ColumnInfoRecord)this.records[i];
				columnInfoRecord = (ColumnInfoRecord)columnInfoRecord.Clone();
				columnInfoRecordsAggregate.records.Add(columnInfoRecord);
			}
			return columnInfoRecordsAggregate;
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x00034CCD File Offset: 0x00032ECD
		public void InsertColumn(ColumnInfoRecord col)
		{
			this.records.Add(col);
			this.records.Sort(ColumnInfoRecordsAggregate.CIRComparator.instance);
		}

		// Token: 0x06000D73 RID: 3443 RVA: 0x00034CEC File Offset: 0x00032EEC
		public void InsertColumn(int idx, ColumnInfoRecord col)
		{
			this.records.Insert(idx, col);
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x00034CFC File Offset: 0x00032EFC
		public override int Serialize(int offset, byte[] data)
		{
			IEnumerator enumerator = this.records.GetEnumerator();
			int num = offset;
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				num += ((Record)obj).Serialize(num, data);
			}
			return num - offset;
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x00034D3C File Offset: 0x00032F3C
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			int count = this.records.Count;
			if (count < 1)
			{
				return;
			}
			ColumnInfoRecord columnInfoRecord = null;
			for (int i = 0; i < count; i++)
			{
				ColumnInfoRecord columnInfoRecord2 = (ColumnInfoRecord)this.records[i];
				rv.VisitRecord(columnInfoRecord2);
				if (columnInfoRecord != null && ColumnInfoRecordsAggregate.CIRComparator.CompareColInfos(columnInfoRecord, columnInfoRecord2) > 0)
				{
					throw new InvalidOperationException("Column info records are out of order");
				}
				columnInfoRecord = columnInfoRecord2;
			}
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x00034D9C File Offset: 0x00032F9C
		public int FindStartOfColumnOutlineGroup(int idx)
		{
			ColumnInfoRecord columnInfoRecord = (ColumnInfoRecord)this.records[idx];
			int outlineLevel = columnInfoRecord.OutlineLevel;
			while (idx != 0)
			{
				ColumnInfoRecord columnInfoRecord2 = (ColumnInfoRecord)this.records[idx - 1];
				if (columnInfoRecord.FirstColumn - 1 != columnInfoRecord2.LastColumn || columnInfoRecord2.OutlineLevel < outlineLevel)
				{
					break;
				}
				idx--;
				columnInfoRecord = columnInfoRecord2;
			}
			return idx;
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x00034DFC File Offset: 0x00032FFC
		public int FindEndOfColumnOutlineGroup(int idx)
		{
			ColumnInfoRecord columnInfoRecord = (ColumnInfoRecord)this.records[idx];
			int outlineLevel = columnInfoRecord.OutlineLevel;
			while (idx < this.records.Count - 1)
			{
				ColumnInfoRecord columnInfoRecord2 = (ColumnInfoRecord)this.records[idx + 1];
				if (columnInfoRecord.LastColumn + 1 != columnInfoRecord2.FirstColumn || columnInfoRecord2.OutlineLevel < outlineLevel)
				{
					break;
				}
				idx++;
				columnInfoRecord = columnInfoRecord2;
			}
			return idx;
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x00034E69 File Offset: 0x00033069
		public ColumnInfoRecord GetColInfo(int idx)
		{
			return (ColumnInfoRecord)this.records[idx];
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x00034E7C File Offset: 0x0003307C
		public bool IsColumnGroupCollapsed(int idx)
		{
			int num = this.FindEndOfColumnOutlineGroup(idx);
			int num2 = num + 1;
			if (num2 >= this.records.Count)
			{
				return false;
			}
			ColumnInfoRecord colInfo = this.GetColInfo(num2);
			return this.GetColInfo(num).IsAdjacentBefore(colInfo) && colInfo.IsCollapsed;
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x00034EC4 File Offset: 0x000330C4
		public bool IsColumnGroupHiddenByParent(int idx)
		{
			int num = 0;
			bool result = false;
			int num2 = this.FindEndOfColumnOutlineGroup(idx);
			if (num2 < this.records.Count)
			{
				ColumnInfoRecord colInfo = this.GetColInfo(num2 + 1);
				if (this.GetColInfo(num2).IsAdjacentBefore(colInfo))
				{
					num = colInfo.OutlineLevel;
					result = colInfo.IsHidden;
				}
			}
			int num3 = 0;
			bool result2 = false;
			int num4 = this.FindStartOfColumnOutlineGroup(idx);
			if (num4 > 0)
			{
				ColumnInfoRecord colInfo2 = this.GetColInfo(num4 - 1);
				if (colInfo2.IsAdjacentBefore(this.GetColInfo(num4)))
				{
					num3 = colInfo2.OutlineLevel;
					result2 = colInfo2.IsHidden;
				}
			}
			if (num > num3)
			{
				return result;
			}
			return result2;
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x00034F60 File Offset: 0x00033160
		public void CollapseColumn(int columnNumber)
		{
			int num = this.FindColInfoIdx(columnNumber, 0);
			if (num == -1)
			{
				return;
			}
			int num2 = this.FindStartOfColumnOutlineGroup(num);
			ColumnInfoRecord colInfo = this.GetColInfo(num2);
			int num3 = this.SetGroupHidden(num2, colInfo.OutlineLevel, true);
			this.SetColumn(num3 + 1, null, null, null, null, new bool?(true));
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x00034FD4 File Offset: 0x000331D4
		public void ExpandColumn(int columnNumber)
		{
			int num = this.FindColInfoIdx(columnNumber, 0);
			if (num == -1)
			{
				return;
			}
			if (!this.IsColumnGroupCollapsed(num))
			{
				return;
			}
			int num2 = this.FindStartOfColumnOutlineGroup(num);
			ColumnInfoRecord colInfo = this.GetColInfo(num2);
			int num3 = this.FindEndOfColumnOutlineGroup(num);
			this.GetColInfo(num3);
			if (!this.IsColumnGroupHiddenByParent(num))
			{
				for (int i = num2; i <= num3; i++)
				{
					if (colInfo.OutlineLevel == this.GetColInfo(i).OutlineLevel)
					{
						this.GetColInfo(i).IsHidden = false;
					}
				}
			}
			this.SetColumn(colInfo.LastColumn + 1, null, null, null, null, new bool?(false));
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x00035094 File Offset: 0x00033294
		private static void SetColumnInfoFields(ColumnInfoRecord ci, short? xfStyle, int? width, int? level, bool? hidden, bool? collapsed)
		{
			short? num = xfStyle;
			int? num2 = (num != null) ? new int?((int)num.GetValueOrDefault()) : null;
			if (num2 != null)
			{
				ci.XFIndex = (int)Convert.ToInt16(xfStyle, CultureInfo.InvariantCulture);
			}
			if (width != null)
			{
				ci.ColumnWidth = Convert.ToInt32(width, CultureInfo.InvariantCulture);
			}
			if (level != null)
			{
				ci.OutlineLevel = (int)((short)level.Value);
			}
			if (hidden != null)
			{
				ci.IsHidden = Convert.ToBoolean(hidden, CultureInfo.InvariantCulture);
			}
			if (collapsed != null)
			{
				ci.IsCollapsed = Convert.ToBoolean(collapsed, CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x0003515C File Offset: 0x0003335C
		private void AttemptMergeColInfoRecords(int colInfoIx)
		{
			int count = this.records.Count;
			if (colInfoIx < 0 || colInfoIx >= count)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"colInfoIx ",
					colInfoIx,
					" is out of range (0..",
					count - 1,
					")"
				}));
			}
			ColumnInfoRecord colInfo = this.GetColInfo(colInfoIx);
			int num = colInfoIx + 1;
			if (num < count && ColumnInfoRecordsAggregate.MergeColInfoRecords(colInfo, this.GetColInfo(num)))
			{
				this.records.RemoveAt(num);
			}
			if (colInfoIx > 0 && ColumnInfoRecordsAggregate.MergeColInfoRecords(this.GetColInfo(colInfoIx - 1), colInfo))
			{
				this.records.RemoveAt(colInfoIx);
			}
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x00035208 File Offset: 0x00033408
		private static bool MergeColInfoRecords(ColumnInfoRecord ciA, ColumnInfoRecord ciB)
		{
			if (ciA.IsAdjacentBefore(ciB) && ciA.FormatMatches(ciB))
			{
				ciA.LastColumn = ciB.LastColumn;
				return true;
			}
			return false;
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x0003522C File Offset: 0x0003342C
		private int SetGroupHidden(int pIdx, int level, bool hidden)
		{
			int i = pIdx;
			ColumnInfoRecord columnInfoRecord = this.GetColInfo(i);
			while (i < this.records.Count)
			{
				columnInfoRecord.IsHidden = hidden;
				if (i + 1 < this.records.Count)
				{
					ColumnInfoRecord colInfo = this.GetColInfo(i + 1);
					if (!columnInfoRecord.IsAdjacentBefore(colInfo) || colInfo.OutlineLevel < level)
					{
						break;
					}
					columnInfoRecord = colInfo;
				}
				i++;
			}
			return columnInfoRecord.LastColumn;
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x00035294 File Offset: 0x00033494
		public void SetColumn(int targetColumnIx, short? xfIndex, int? width, int? level, bool? hidden, bool? collapsed)
		{
			ColumnInfoRecord columnInfoRecord = null;
			int i;
			for (i = 0; i < this.records.Count; i++)
			{
				ColumnInfoRecord columnInfoRecord2 = (ColumnInfoRecord)this.records[i];
				if (columnInfoRecord2.ContainsColumn(targetColumnIx))
				{
					columnInfoRecord = columnInfoRecord2;
					break;
				}
				if (columnInfoRecord2.FirstColumn > targetColumnIx)
				{
					break;
				}
			}
			if (columnInfoRecord == null)
			{
				ColumnInfoRecord columnInfoRecord3 = new ColumnInfoRecord();
				columnInfoRecord3.FirstColumn = targetColumnIx;
				columnInfoRecord3.LastColumn = targetColumnIx;
				ColumnInfoRecordsAggregate.SetColumnInfoFields(columnInfoRecord3, xfIndex, width, level, hidden, collapsed);
				this.InsertColumn(i, columnInfoRecord3);
				this.AttemptMergeColInfoRecords(i);
				return;
			}
			bool flag = columnInfoRecord.XFIndex != (int)xfIndex;
			bool flag2 = columnInfoRecord.ColumnWidth != width;
			bool flag3 = columnInfoRecord.OutlineLevel != level;
			bool flag4 = columnInfoRecord.IsHidden != hidden;
			bool flag5 = columnInfoRecord.IsCollapsed != collapsed;
			if (!flag && !flag2 && !flag3 && !flag4 && !flag5)
			{
				return;
			}
			if (columnInfoRecord.FirstColumn == targetColumnIx && columnInfoRecord.LastColumn == targetColumnIx)
			{
				ColumnInfoRecordsAggregate.SetColumnInfoFields(columnInfoRecord, xfIndex, width, level, hidden, collapsed);
				this.AttemptMergeColInfoRecords(i);
				return;
			}
			if (columnInfoRecord.FirstColumn == targetColumnIx || columnInfoRecord.LastColumn == targetColumnIx)
			{
				if (columnInfoRecord.FirstColumn == targetColumnIx)
				{
					columnInfoRecord.FirstColumn = targetColumnIx + 1;
				}
				else
				{
					columnInfoRecord.LastColumn = targetColumnIx - 1;
					i++;
				}
				ColumnInfoRecord columnInfoRecord4 = this.CopyColInfo(columnInfoRecord);
				columnInfoRecord4.FirstColumn = targetColumnIx;
				columnInfoRecord4.LastColumn = targetColumnIx;
				ColumnInfoRecordsAggregate.SetColumnInfoFields(columnInfoRecord4, xfIndex, width, level, hidden, collapsed);
				this.InsertColumn(i, columnInfoRecord4);
				this.AttemptMergeColInfoRecords(i);
				return;
			}
			ColumnInfoRecord columnInfoRecord5 = columnInfoRecord;
			ColumnInfoRecord columnInfoRecord6 = this.CopyColInfo(columnInfoRecord);
			ColumnInfoRecord columnInfoRecord7 = this.CopyColInfo(columnInfoRecord);
			int lastColumn = columnInfoRecord.LastColumn;
			columnInfoRecord5.LastColumn = targetColumnIx - 1;
			columnInfoRecord6.FirstColumn = targetColumnIx;
			columnInfoRecord6.LastColumn = targetColumnIx;
			ColumnInfoRecordsAggregate.SetColumnInfoFields(columnInfoRecord6, xfIndex, width, level, hidden, collapsed);
			this.InsertColumn(++i, columnInfoRecord6);
			columnInfoRecord7.FirstColumn = targetColumnIx + 1;
			columnInfoRecord7.LastColumn = lastColumn;
			this.InsertColumn(i + 1, columnInfoRecord7);
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x000354F7 File Offset: 0x000336F7
		private ColumnInfoRecord CopyColInfo(ColumnInfoRecord ci)
		{
			return (ColumnInfoRecord)ci.Clone();
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x00035504 File Offset: 0x00033704
		private void SetColumnInfoFields(ColumnInfoRecord ci, short xfStyle, short width, int level, bool hidden, bool collapsed)
		{
			ci.XFIndex = (int)xfStyle;
			ci.ColumnWidth = (int)width;
			ci.OutlineLevel = (int)((short)level);
			ci.IsHidden = hidden;
			ci.IsCollapsed = collapsed;
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x00035530 File Offset: 0x00033730
		public void CollapseColInfoRecords(int columnIdx)
		{
			if (columnIdx == 0)
			{
				return;
			}
			ColumnInfoRecord columnInfoRecord = (ColumnInfoRecord)this.records[columnIdx - 1];
			ColumnInfoRecord columnInfoRecord2 = (ColumnInfoRecord)this.records[columnIdx];
			if (columnInfoRecord.LastColumn != columnInfoRecord2.FirstColumn - 1)
			{
				return;
			}
			bool flag = columnInfoRecord.XFIndex == columnInfoRecord2.XFIndex && columnInfoRecord.Options == columnInfoRecord2.Options && columnInfoRecord.ColumnWidth == columnInfoRecord2.ColumnWidth;
			if (flag)
			{
				columnInfoRecord.LastColumn = columnInfoRecord2.LastColumn;
				this.records.Remove(columnIdx);
			}
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x000355CC File Offset: 0x000337CC
		public void GroupColumnRange(int fromColumnIx, int toColumnIx, bool indent)
		{
			int fromColInfoIdx = 0;
			for (int i = fromColumnIx; i <= toColumnIx; i++)
			{
				int num = 1;
				int num2 = this.FindColInfoIdx(i, fromColInfoIdx);
				if (num2 != -1)
				{
					num = this.GetColInfo(num2).OutlineLevel;
					if (indent)
					{
						num++;
					}
					else
					{
						num--;
					}
					num = Math.Max(0, num);
					num = Math.Min(7, num);
					fromColInfoIdx = Math.Max(0, num2 - 1);
				}
				this.SetColumn(i, null, null, new int?(num), null, null);
			}
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x00035660 File Offset: 0x00033860
		public ColumnInfoRecord FindColumnInfo(int columnIndex)
		{
			int count = this.records.Count;
			for (int i = 0; i < count; i++)
			{
				ColumnInfoRecord colInfo = this.GetColInfo(i);
				if (colInfo.ContainsColumn(columnIndex))
				{
					return colInfo;
				}
			}
			return null;
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x0003569C File Offset: 0x0003389C
		private int FindColInfoIdx(int columnIx, int fromColInfoIdx)
		{
			if (columnIx < 0)
			{
				throw new ArgumentException("column parameter out of range: " + columnIx);
			}
			if (fromColInfoIdx < 0)
			{
				throw new ArgumentException("fromIdx parameter out of range: " + fromColInfoIdx);
			}
			for (int i = fromColInfoIdx; i < this.records.Count; i++)
			{
				ColumnInfoRecord colInfo = this.GetColInfo(i);
				if (colInfo.ContainsColumn(columnIx))
				{
					return i;
				}
				if (colInfo.FirstColumn > columnIx)
				{
					break;
				}
			}
			return -1;
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000D88 RID: 3464 RVA: 0x00035710 File Offset: 0x00033910
		public int MaxOutlineLevel
		{
			get
			{
				int num = 0;
				int count = this.records.Count;
				for (int i = 0; i < count; i++)
				{
					ColumnInfoRecord colInfo = this.GetColInfo(i);
					num = Math.Max(colInfo.OutlineLevel, num);
				}
				return num;
			}
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x00035750 File Offset: 0x00033950
		public int GetOutlineLevel(int columnIndex)
		{
			ColumnInfoRecord columnInfoRecord = this.FindColumnInfo(columnIndex);
			if (columnInfoRecord != null)
			{
				return columnInfoRecord.OutlineLevel;
			}
			return 0;
		}

		// Token: 0x04000823 RID: 2083
		private ArrayList records;

		// Token: 0x0200019D RID: 413
		private class CIRComparator : IComparer
		{
			// Token: 0x06000D8A RID: 3466 RVA: 0x00035770 File Offset: 0x00033970
			private CIRComparator()
			{
			}

			// Token: 0x06000D8B RID: 3467 RVA: 0x00035778 File Offset: 0x00033978
			public int Compare(object a, object b)
			{
				return ColumnInfoRecordsAggregate.CIRComparator.CompareColInfos((ColumnInfoRecord)a, (ColumnInfoRecord)b);
			}

			// Token: 0x06000D8C RID: 3468 RVA: 0x0003578B File Offset: 0x0003398B
			public static int CompareColInfos(ColumnInfoRecord a, ColumnInfoRecord b)
			{
				return a.FirstColumn - b.FirstColumn;
			}

			// Token: 0x04000824 RID: 2084
			public static IComparer instance = new ColumnInfoRecordsAggregate.CIRComparator();
		}
	}
}

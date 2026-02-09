using System;
using System.Collections;
using NPOI.HSSF.Model;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x0200033C RID: 828
	public class ColumnInfoRecordsAggregate : RecordAggregate
	{
		// Token: 0x06001F3A RID: 7994 RVA: 0x0005A421 File Offset: 0x00058621
		public override void Dispose()
		{
			this.records = null;
		}

		// Token: 0x06001F3B RID: 7995 RVA: 0x0005A42A File Offset: 0x0005862A
		public ColumnInfoRecordsAggregate()
		{
			this.records = new ArrayList();
		}

		// Token: 0x06001F3C RID: 7996 RVA: 0x0005A440 File Offset: 0x00058640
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

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06001F3D RID: 7997 RVA: 0x0005A4C1 File Offset: 0x000586C1
		public override short Sid
		{
			get
			{
				return -1012;
			}
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06001F3E RID: 7998 RVA: 0x0005A4C8 File Offset: 0x000586C8
		public int NumColumns
		{
			get
			{
				return this.records.Count;
			}
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06001F3F RID: 7999 RVA: 0x0005A4D8 File Offset: 0x000586D8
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

		// Token: 0x06001F40 RID: 8000 RVA: 0x0005A511 File Offset: 0x00058711
		public IEnumerator GetEnumerator()
		{
			return this.records.GetEnumerator();
		}

		// Token: 0x06001F41 RID: 8001 RVA: 0x0005A520 File Offset: 0x00058720
		public object Clone()
		{
			ColumnInfoRecordsAggregate result = new ColumnInfoRecordsAggregate();
			for (int i = 0; i < this.records.Count; i++)
			{
				ColumnInfoRecord columnInfoRecord = (ColumnInfoRecord)this.records[i];
				columnInfoRecord = (ColumnInfoRecord)columnInfoRecord.Clone();
			}
			return result;
		}

		// Token: 0x06001F42 RID: 8002 RVA: 0x0005A568 File Offset: 0x00058768
		public void InsertColumn(ColumnInfoRecord col)
		{
			this.records.Add(col);
			this.records.Sort(ColumnInfoRecordsAggregate.CIRComparator.instance);
		}

		// Token: 0x06001F43 RID: 8003 RVA: 0x0005A587 File Offset: 0x00058787
		public void InsertColumn(int idx, ColumnInfoRecord col)
		{
			this.records.Insert(idx, col);
		}

		// Token: 0x06001F44 RID: 8004 RVA: 0x0005A598 File Offset: 0x00058798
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

		// Token: 0x06001F45 RID: 8005 RVA: 0x0005A5D8 File Offset: 0x000587D8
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

		// Token: 0x06001F46 RID: 8006 RVA: 0x0005A638 File Offset: 0x00058838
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

		// Token: 0x06001F47 RID: 8007 RVA: 0x0005A698 File Offset: 0x00058898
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

		// Token: 0x06001F48 RID: 8008 RVA: 0x0005A705 File Offset: 0x00058905
		public ColumnInfoRecord GetColInfo(int idx)
		{
			return (ColumnInfoRecord)this.records[idx];
		}

		// Token: 0x06001F49 RID: 8009 RVA: 0x0005A718 File Offset: 0x00058918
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

		// Token: 0x06001F4A RID: 8010 RVA: 0x0005A760 File Offset: 0x00058960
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

		// Token: 0x06001F4B RID: 8011 RVA: 0x0005A7FC File Offset: 0x000589FC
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

		// Token: 0x06001F4C RID: 8012 RVA: 0x0005A870 File Offset: 0x00058A70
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

		// Token: 0x06001F4D RID: 8013 RVA: 0x0005A930 File Offset: 0x00058B30
		private static void SetColumnInfoFields(ColumnInfoRecord ci, short? xfStyle, int? width, int? level, bool? hidden, bool? collapsed)
		{
			short? num = xfStyle;
			int? num2 = (num != null) ? new int?((int)num.GetValueOrDefault()) : null;
			if (num2 != null)
			{
				ci.XFIndex = (int)Convert.ToInt16(xfStyle);
			}
			if (width != null)
			{
				ci.ColumnWidth = Convert.ToInt32(width);
			}
			if (level != null)
			{
				ci.OutlineLevel = (int)((short)level.Value);
			}
			if (hidden != null)
			{
				ci.IsHidden = Convert.ToBoolean(hidden);
			}
			if (collapsed != null)
			{
				ci.IsCollapsed = Convert.ToBoolean(collapsed);
			}
		}

		// Token: 0x06001F4E RID: 8014 RVA: 0x0005A9E4 File Offset: 0x00058BE4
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

		// Token: 0x06001F4F RID: 8015 RVA: 0x0005AA90 File Offset: 0x00058C90
		private static bool MergeColInfoRecords(ColumnInfoRecord ciA, ColumnInfoRecord ciB)
		{
			if (ciA.IsAdjacentBefore(ciB) && ciA.FormatMatches(ciB))
			{
				ciA.LastColumn = ciB.LastColumn;
				return true;
			}
			return false;
		}

		// Token: 0x06001F50 RID: 8016 RVA: 0x0005AAB4 File Offset: 0x00058CB4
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

		// Token: 0x06001F51 RID: 8017 RVA: 0x0005AB1C File Offset: 0x00058D1C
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

		// Token: 0x06001F52 RID: 8018 RVA: 0x0005AD7F File Offset: 0x00058F7F
		private ColumnInfoRecord CopyColInfo(ColumnInfoRecord ci)
		{
			return (ColumnInfoRecord)ci.Clone();
		}

		// Token: 0x06001F53 RID: 8019 RVA: 0x0005AD8C File Offset: 0x00058F8C
		private void SetColumnInfoFields(ColumnInfoRecord ci, short xfStyle, short width, int level, bool hidden, bool collapsed)
		{
			ci.XFIndex = (int)xfStyle;
			ci.ColumnWidth = (int)width;
			ci.OutlineLevel = (int)((short)level);
			ci.IsHidden = hidden;
			ci.IsCollapsed = collapsed;
		}

		// Token: 0x06001F54 RID: 8020 RVA: 0x0005ADB8 File Offset: 0x00058FB8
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

		// Token: 0x06001F55 RID: 8021 RVA: 0x0005AE54 File Offset: 0x00059054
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

		// Token: 0x06001F56 RID: 8022 RVA: 0x0005AEE8 File Offset: 0x000590E8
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

		// Token: 0x06001F57 RID: 8023 RVA: 0x0005AF24 File Offset: 0x00059124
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

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x06001F58 RID: 8024 RVA: 0x0005AF98 File Offset: 0x00059198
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

		// Token: 0x04000F15 RID: 3861
		private ArrayList records;

		// Token: 0x0200033D RID: 829
		private class CIRComparator : IComparer
		{
			// Token: 0x06001F59 RID: 8025 RVA: 0x0005AFD5 File Offset: 0x000591D5
			private CIRComparator()
			{
			}

			// Token: 0x06001F5A RID: 8026 RVA: 0x0005AFDD File Offset: 0x000591DD
			public int Compare(object a, object b)
			{
				return ColumnInfoRecordsAggregate.CIRComparator.CompareColInfos((ColumnInfoRecord)a, (ColumnInfoRecord)b);
			}

			// Token: 0x06001F5B RID: 8027 RVA: 0x0005AFF0 File Offset: 0x000591F0
			public static int CompareColInfos(ColumnInfoRecord a, ColumnInfoRecord b)
			{
				return a.FirstColumn - b.FirstColumn;
			}

			// Token: 0x04000F16 RID: 3862
			public static IComparer instance = new ColumnInfoRecordsAggregate.CIRComparator();
		}
	}
}

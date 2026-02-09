using System;
using System.Collections;
using NPOI.HSSF.Model;
using NPOI.SS.Formula;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x0200019E RID: 414
	public class ConditionalFormattingTable : RecordAggregate
	{
		// Token: 0x06000D8E RID: 3470 RVA: 0x000357A6 File Offset: 0x000339A6
		public ConditionalFormattingTable()
		{
			this._cfHeaders = new ArrayList();
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x000357BC File Offset: 0x000339BC
		public ConditionalFormattingTable(RecordStream rs)
		{
			IList list = new ArrayList();
			while (rs.PeekNextClass() == typeof(CFHeaderRecord))
			{
				list.Add(CFRecordsAggregate.CreateCFAggregate(rs));
			}
			this._cfHeaders = list;
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x00035804 File Offset: 0x00033A04
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			for (int i = 0; i < this._cfHeaders.Count; i++)
			{
				CFRecordsAggregate cfrecordsAggregate = (CFRecordsAggregate)this._cfHeaders[i];
				cfrecordsAggregate.VisitContainedRecords(rv);
			}
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x00035840 File Offset: 0x00033A40
		public int Add(CFRecordsAggregate cfAggregate)
		{
			this._cfHeaders.Add(cfAggregate);
			return this._cfHeaders.Count - 1;
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000D92 RID: 3474 RVA: 0x0003585C File Offset: 0x00033A5C
		public int Count
		{
			get
			{
				return this._cfHeaders.Count;
			}
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x00035869 File Offset: 0x00033A69
		public CFRecordsAggregate Get(int index)
		{
			this.CheckIndex(index);
			return (CFRecordsAggregate)this._cfHeaders[index];
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x00035883 File Offset: 0x00033A83
		public void Remove(int index)
		{
			this.CheckIndex(index);
			this._cfHeaders.RemoveAt(index);
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x00035898 File Offset: 0x00033A98
		private void CheckIndex(int index)
		{
			if (index < 0 || index >= this._cfHeaders.Count)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Specified CF index ",
					index,
					" is outside the allowable range (0..",
					this._cfHeaders.Count - 1,
					")"
				}));
			}
		}

		// Token: 0x06000D96 RID: 3478 RVA: 0x00035900 File Offset: 0x00033B00
		public void UpdateFormulasAfterCellShift(FormulaShifter shifter, int externSheetIndex)
		{
			for (int i = 0; i < this._cfHeaders.Count; i++)
			{
				CFRecordsAggregate cfrecordsAggregate = (CFRecordsAggregate)this._cfHeaders[i];
				if (!cfrecordsAggregate.UpdateFormulasAfterCellShift(shifter, externSheetIndex))
				{
					this._cfHeaders.RemoveAt(i);
					i--;
				}
			}
		}

		// Token: 0x04000825 RID: 2085
		private IList _cfHeaders;
	}
}

using System;
using System.Collections;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Formula;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x020002D5 RID: 725
	public class ConditionalFormattingTable : RecordAggregate
	{
		// Token: 0x06001A7E RID: 6782 RVA: 0x0004A439 File Offset: 0x00048639
		public ConditionalFormattingTable()
		{
			this._cfHeaders = new ArrayList();
		}

		// Token: 0x06001A7F RID: 6783 RVA: 0x0004A44C File Offset: 0x0004864C
		public override void Dispose()
		{
			this._cfHeaders = null;
		}

		// Token: 0x06001A80 RID: 6784 RVA: 0x0004A458 File Offset: 0x00048658
		public ConditionalFormattingTable(RecordStream rs)
		{
			IList list = new ArrayList();
			while (rs.PeekNextClass() == typeof(CFHeaderRecord))
			{
				list.Add(CFRecordsAggregate.CreateCFAggregate(rs));
			}
			this._cfHeaders = list;
		}

		// Token: 0x06001A81 RID: 6785 RVA: 0x0004A49C File Offset: 0x0004869C
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			for (int i = 0; i < this._cfHeaders.Count; i++)
			{
				CFRecordsAggregate cfrecordsAggregate = (CFRecordsAggregate)this._cfHeaders[i];
				cfrecordsAggregate.VisitContainedRecords(rv);
			}
		}

		// Token: 0x06001A82 RID: 6786 RVA: 0x0004A4D8 File Offset: 0x000486D8
		public int Add(CFRecordsAggregate cfAggregate)
		{
			this._cfHeaders.Add(cfAggregate);
			return this._cfHeaders.Count - 1;
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06001A83 RID: 6787 RVA: 0x0004A4F4 File Offset: 0x000486F4
		public int Count
		{
			get
			{
				return this._cfHeaders.Count;
			}
		}

		// Token: 0x06001A84 RID: 6788 RVA: 0x0004A501 File Offset: 0x00048701
		public CFRecordsAggregate Get(int index)
		{
			this.CheckIndex(index);
			return (CFRecordsAggregate)this._cfHeaders[index];
		}

		// Token: 0x06001A85 RID: 6789 RVA: 0x0004A51B File Offset: 0x0004871B
		public void Remove(int index)
		{
			this.CheckIndex(index);
			this._cfHeaders.RemoveAt(index);
		}

		// Token: 0x06001A86 RID: 6790 RVA: 0x0004A530 File Offset: 0x00048730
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

		// Token: 0x06001A87 RID: 6791 RVA: 0x0004A598 File Offset: 0x00048798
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

		// Token: 0x04000C8F RID: 3215
		private IList _cfHeaders;
	}
}

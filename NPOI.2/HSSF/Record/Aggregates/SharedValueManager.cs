using System;
using System.Collections.Generic;
using System.Text;
using NPOI.SS.Util;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x020000D7 RID: 215
	[Serializable]
	public class SharedValueManager : IDisposable
	{
		// Token: 0x060006FB RID: 1787 RVA: 0x00010210 File Offset: 0x0000E410
		private SharedValueManager(SharedFormulaRecord[] sharedFormulaRecords, CellReference[] firstCells, ArrayRecord[] arrayRecords, TableRecord[] tableRecords)
		{
			int num = sharedFormulaRecords.Length;
			if (num != firstCells.Length)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"array sizes don't match: ",
					num,
					"!=",
					firstCells.Length,
					"."
				}));
			}
			this._arrayRecords = arrayRecords;
			this._tableRecords = tableRecords;
			Dictionary<SharedFormulaRecord, SharedValueManager.SharedFormulaGroup> dictionary = new Dictionary<SharedFormulaRecord, SharedValueManager.SharedFormulaGroup>(num * 3 / 2);
			for (int i = 0; i < num; i++)
			{
				SharedFormulaRecord sharedFormulaRecord = sharedFormulaRecords[i];
				dictionary[sharedFormulaRecord] = new SharedValueManager.SharedFormulaGroup(sharedFormulaRecord, firstCells[i]);
			}
			this._groupsBySharedFormulaRecord = dictionary;
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x000102BF File Offset: 0x0000E4BF
		public static SharedValueManager Create(SharedFormulaRecord[] sharedFormulaRecords, CellReference[] firstCells, ArrayRecord[] arrayRecords, TableRecord[] tableRecords)
		{
			if (sharedFormulaRecords.Length + firstCells.Length + arrayRecords.Length + tableRecords.Length < 1)
			{
				return SharedValueManager.EMPTY;
			}
			return new SharedValueManager(sharedFormulaRecords, firstCells, arrayRecords, tableRecords);
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x000102E4 File Offset: 0x0000E4E4
		public SharedFormulaRecord LinkSharedFormulaRecord(CellReference firstCell, FormulaRecordAggregate agg)
		{
			SharedValueManager.SharedFormulaGroup sharedFormulaGroup = SharedValueManager.FindFormulaGroup(this.GetGroups(), firstCell);
			sharedFormulaGroup.Add(agg);
			return sharedFormulaGroup.SFR;
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x0001030C File Offset: 0x0000E50C
		private static SharedValueManager.SharedFormulaGroup FindFormulaGroup(SharedValueManager.SharedFormulaGroup[] groups, CellReference firstCell)
		{
			int row = firstCell.Row;
			int col = (int)firstCell.Col;
			foreach (SharedValueManager.SharedFormulaGroup sharedFormulaGroup in groups)
			{
				if (sharedFormulaGroup.IsFirstCell(row, col))
				{
					return sharedFormulaGroup;
				}
			}
			throw new Exception("Failed to find a matching shared formula record");
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00010350 File Offset: 0x0000E550
		private SharedValueManager.SharedFormulaGroup[] GetGroups()
		{
			if (this._groups == null)
			{
				SharedValueManager.SharedFormulaGroup[] array = new SharedValueManager.SharedFormulaGroup[this._groupsBySharedFormulaRecord.Count];
				this._groupsBySharedFormulaRecord.Values.CopyTo(array, 0);
				Array.Sort<SharedValueManager.SharedFormulaGroup>(array, this.SVGComparator);
				this._groups = array;
			}
			return this._groups;
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x000103A4 File Offset: 0x0000E5A4
		public SharedValueRecordBase GetRecordForFirstCell(FormulaRecordAggregate agg)
		{
			CellReference expReference = agg.FormulaRecord.Formula.ExpReference;
			if (expReference == null)
			{
				return null;
			}
			int row = expReference.Row;
			int col = (int)expReference.Col;
			if (agg.Row != row || agg.Column != col)
			{
				return null;
			}
			foreach (SharedValueManager.SharedFormulaGroup sharedFormulaGroup in this.GetGroups())
			{
				if (sharedFormulaGroup.IsFirstCell(row, col))
				{
					return sharedFormulaGroup.SFR;
				}
			}
			for (int j = 0; j < this._tableRecords.Length; j++)
			{
				TableRecord tableRecord = this._tableRecords[j];
				if (tableRecord.IsFirstCell(row, col))
				{
					return tableRecord;
				}
			}
			for (int k = 0; k < this._arrayRecords.Length; k++)
			{
				ArrayRecord arrayRecord = this._arrayRecords[k];
				if (arrayRecord.IsFirstCell(row, col))
				{
					return arrayRecord;
				}
			}
			return null;
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x0001047C File Offset: 0x0000E67C
		public void Unlink(SharedFormulaRecord sharedFormulaRecord)
		{
			SharedValueManager.SharedFormulaGroup sharedFormulaGroup = this._groupsBySharedFormulaRecord[sharedFormulaRecord];
			this._groupsBySharedFormulaRecord.Remove(sharedFormulaRecord);
			this._groups = null;
			if (sharedFormulaGroup == null)
			{
				throw new InvalidOperationException("Failed to find formulas for shared formula");
			}
			sharedFormulaGroup.UnlinkSharedFormulas();
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x000104BE File Offset: 0x0000E6BE
		public void Dispose()
		{
			this._arrayRecords = null;
			this._tableRecords = null;
		}

		// Token: 0x0400031B RID: 795
		public static SharedValueManager EMPTY = new SharedValueManager(new SharedFormulaRecord[0], new CellReference[0], new ArrayRecord[0], new TableRecord[0]);

		// Token: 0x0400031C RID: 796
		private ArrayRecord[] _arrayRecords;

		// Token: 0x0400031D RID: 797
		private TableRecord[] _tableRecords;

		// Token: 0x0400031E RID: 798
		private Dictionary<SharedFormulaRecord, SharedValueManager.SharedFormulaGroup> _groupsBySharedFormulaRecord;

		// Token: 0x0400031F RID: 799
		private SharedValueManager.SharedFormulaGroup[] _groups;

		// Token: 0x04000320 RID: 800
		private SharedValueManager.SharedFormulaGroupComparator SVGComparator = new SharedValueManager.SharedFormulaGroupComparator();

		// Token: 0x020000D8 RID: 216
		private class SharedFormulaGroup
		{
			// Token: 0x06000704 RID: 1796 RVA: 0x000104F4 File Offset: 0x0000E6F4
			public SharedFormulaGroup(SharedFormulaRecord sfr, CellReference firstCell)
			{
				if (!sfr.IsInRange(firstCell.Row, (int)firstCell.Col))
				{
					throw new ArgumentException(string.Concat(new string[]
					{
						"First formula cell ",
						firstCell.FormatAsString(),
						" is not shared formula range ",
						sfr.Range.ToString(),
						"."
					}));
				}
				this._sfr = sfr;
				this._firstCell = firstCell;
				int num = sfr.LastColumn - sfr.FirstColumn + 1;
				int num2 = sfr.LastRow - sfr.FirstRow + 1;
				this._frAggs = new FormulaRecordAggregate[num * num2];
				this._numberOfFormulas = 0;
			}

			// Token: 0x06000705 RID: 1797 RVA: 0x000105A0 File Offset: 0x0000E7A0
			public void Add(FormulaRecordAggregate agg)
			{
				if (this._numberOfFormulas == 0 && (this._firstCell.Row != agg.Row || (int)this._firstCell.Col != agg.Column))
				{
					throw new InvalidOperationException("shared formula coding error");
				}
				if (this._numberOfFormulas >= this._frAggs.Length)
				{
					throw new Exception("Too many formula records for shared formula group");
				}
				this._frAggs[this._numberOfFormulas++] = agg;
			}

			// Token: 0x06000706 RID: 1798 RVA: 0x0001061C File Offset: 0x0000E81C
			public void UnlinkSharedFormulas()
			{
				for (int i = 0; i < this._numberOfFormulas; i++)
				{
					this._frAggs[i].UnlinkSharedFormula();
				}
			}

			// Token: 0x17000258 RID: 600
			// (get) Token: 0x06000707 RID: 1799 RVA: 0x00010647 File Offset: 0x0000E847
			public SharedFormulaRecord SFR
			{
				get
				{
					return this._sfr;
				}
			}

			// Token: 0x06000708 RID: 1800 RVA: 0x00010650 File Offset: 0x0000E850
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder(64);
				stringBuilder.Append(base.GetType().Name).Append(" [");
				stringBuilder.Append(this._sfr.Range.ToString());
				stringBuilder.Append("]");
				return stringBuilder.ToString();
			}

			// Token: 0x06000709 RID: 1801 RVA: 0x000106AA File Offset: 0x0000E8AA
			public bool IsFirstCell(int row, int column)
			{
				return this._firstCell.Row == row && (int)this._firstCell.Col == column;
			}

			// Token: 0x04000321 RID: 801
			private SharedFormulaRecord _sfr;

			// Token: 0x04000322 RID: 802
			private FormulaRecordAggregate[] _frAggs;

			// Token: 0x04000323 RID: 803
			private int _numberOfFormulas;

			// Token: 0x04000324 RID: 804
			private CellReference _firstCell;
		}

		// Token: 0x020000D9 RID: 217
		private class SharedFormulaGroupComparator : Comparer<SharedValueManager.SharedFormulaGroup>
		{
			// Token: 0x0600070A RID: 1802 RVA: 0x000106CC File Offset: 0x0000E8CC
			public override int Compare(SharedValueManager.SharedFormulaGroup a, SharedValueManager.SharedFormulaGroup b)
			{
				CellRangeAddress8Bit range = a.SFR.Range;
				CellRangeAddress8Bit range2 = b.SFR.Range;
				int num = range.FirstRow - range2.FirstRow;
				if (num != 0)
				{
					return num;
				}
				num = range.FirstColumn - range2.FirstColumn;
				if (num != 0)
				{
					return num;
				}
				return 0;
			}
		}
	}
}

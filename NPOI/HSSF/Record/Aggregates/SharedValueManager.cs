using System;
using System.Collections.Generic;
using System.Text;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x020001A9 RID: 425
	[Serializable]
	public class SharedValueManager
	{
		// Token: 0x06000E26 RID: 3622 RVA: 0x0003795C File Offset: 0x00035B5C
		private SharedValueManager(SharedFormulaRecord[] sharedFormulaRecords, CellReference[] firstCells, List<ArrayRecord> arrayRecords, List<TableRecord> tableRecords)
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
			this._arrayRecords = new List<ArrayRecord>();
			this._arrayRecords.AddRange(arrayRecords);
			this._tableRecords = tableRecords;
			Dictionary<SharedFormulaRecord, SharedValueManager.SharedFormulaGroup> dictionary = new Dictionary<SharedFormulaRecord, SharedValueManager.SharedFormulaGroup>(num * 3 / 2);
			for (int i = 0; i < num; i++)
			{
				SharedFormulaRecord sharedFormulaRecord = sharedFormulaRecords[i];
				dictionary[sharedFormulaRecord] = new SharedValueManager.SharedFormulaGroup(sharedFormulaRecord, firstCells[i]);
			}
			this._groupsBySharedFormulaRecord = dictionary;
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x00037A1B File Offset: 0x00035C1B
		public static SharedValueManager CreateEmpty()
		{
			return new SharedValueManager(new SharedFormulaRecord[0], new CellReference[0], new List<ArrayRecord>(), new List<TableRecord>());
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x00037A38 File Offset: 0x00035C38
		public static SharedValueManager Create(SharedFormulaRecord[] sharedFormulaRecords, CellReference[] firstCells, List<ArrayRecord> arrayRecords, List<TableRecord> tableRecords)
		{
			if (sharedFormulaRecords.Length + firstCells.Length + arrayRecords.Count + tableRecords.Count < 1)
			{
				return SharedValueManager.EMPTY;
			}
			return new SharedValueManager(sharedFormulaRecords, firstCells, arrayRecords, tableRecords);
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x00037A64 File Offset: 0x00035C64
		public SharedFormulaRecord LinkSharedFormulaRecord(CellReference firstCell, FormulaRecordAggregate agg)
		{
			SharedValueManager.SharedFormulaGroup sharedFormulaGroup = this.FindFormulaGroupForCell(firstCell);
			if (sharedFormulaGroup == null)
			{
				throw new RuntimeException("Failed to find a matching shared formula record");
			}
			sharedFormulaGroup.Add(agg);
			return sharedFormulaGroup.SFR;
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x00037A94 File Offset: 0x00035C94
		private SharedValueManager.SharedFormulaGroup FindFormulaGroupForCell(CellReference cellRef)
		{
			if (this._groupsCache == null)
			{
				this._groupsCache = new Dictionary<int, SharedValueManager.SharedFormulaGroup>(this._groupsBySharedFormulaRecord.Count);
				foreach (SharedValueManager.SharedFormulaGroup sharedFormulaGroup in this._groupsBySharedFormulaRecord.Values)
				{
					this._groupsCache.Add(this.GetKeyForCache(sharedFormulaGroup.FirstCell), sharedFormulaGroup);
				}
			}
			int keyForCache = this.GetKeyForCache(cellRef);
			SharedValueManager.SharedFormulaGroup result = null;
			if (this._groupsCache.ContainsKey(keyForCache))
			{
				result = this._groupsCache[keyForCache];
			}
			return result;
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x00037B44 File Offset: 0x00035D44
		private int GetKeyForCache(CellReference cellRef)
		{
			return (int)(cellRef.Col + 1) << 16 | cellRef.Row;
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x00037B58 File Offset: 0x00035D58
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
			if (this._groupsBySharedFormulaRecord.Count != 0)
			{
				SharedValueManager.SharedFormulaGroup sharedFormulaGroup = this.FindFormulaGroupForCell(expReference);
				if (sharedFormulaGroup != null)
				{
					return sharedFormulaGroup.SFR;
				}
			}
			for (int i = 0; i < this._tableRecords.Count; i++)
			{
				TableRecord tableRecord = this._tableRecords[i];
				if (tableRecord.IsFirstCell(row, col))
				{
					return tableRecord;
				}
			}
			foreach (ArrayRecord arrayRecord in this._arrayRecords)
			{
				if (arrayRecord.IsFirstCell(row, col))
				{
					return arrayRecord;
				}
			}
			return null;
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x00037C4C File Offset: 0x00035E4C
		public void Unlink(SharedFormulaRecord sharedFormulaRecord)
		{
			SharedValueManager.SharedFormulaGroup sharedFormulaGroup = this._groupsBySharedFormulaRecord[sharedFormulaRecord];
			this._groupsBySharedFormulaRecord.Remove(sharedFormulaRecord);
			this._groupsCache = null;
			if (sharedFormulaGroup == null)
			{
				throw new InvalidOperationException("Failed to find formulas for shared formula");
			}
			sharedFormulaGroup.UnlinkSharedFormulas();
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x00037C8E File Offset: 0x00035E8E
		public void AddArrayRecord(ArrayRecord ar)
		{
			this._arrayRecords.Add(ar);
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x00037C9C File Offset: 0x00035E9C
		public CellRangeAddress8Bit RemoveArrayFormula(int rowIndex, int columnIndex)
		{
			foreach (ArrayRecord arrayRecord in this._arrayRecords)
			{
				if (arrayRecord.IsInRange(rowIndex, columnIndex))
				{
					this._arrayRecords.Remove(arrayRecord);
					return arrayRecord.Range;
				}
			}
			string str = new CellReference(rowIndex, columnIndex, false, false).FormatAsString();
			throw new ArgumentException("Specified cell " + str + " is not part of an array formula.");
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x00037D30 File Offset: 0x00035F30
		public ArrayRecord GetArrayRecord(int firstRow, int firstColumn)
		{
			foreach (ArrayRecord arrayRecord in this._arrayRecords)
			{
				if (arrayRecord.IsFirstCell(firstRow, firstColumn))
				{
					return arrayRecord;
				}
			}
			return null;
		}

		// Token: 0x04000853 RID: 2131
		public static readonly SharedValueManager EMPTY = new SharedValueManager(new SharedFormulaRecord[0], new CellReference[0], new List<ArrayRecord>(), new List<TableRecord>());

		// Token: 0x04000854 RID: 2132
		private List<ArrayRecord> _arrayRecords;

		// Token: 0x04000855 RID: 2133
		private List<TableRecord> _tableRecords;

		// Token: 0x04000856 RID: 2134
		private Dictionary<SharedFormulaRecord, SharedValueManager.SharedFormulaGroup> _groupsBySharedFormulaRecord;

		// Token: 0x04000857 RID: 2135
		[NonSerialized]
		private Dictionary<int, SharedValueManager.SharedFormulaGroup> _groupsCache;

		// Token: 0x04000858 RID: 2136
		[NonSerialized]
		private SharedValueManager.SharedFormulaGroupComparator SVGComparator = new SharedValueManager.SharedFormulaGroupComparator();

		// Token: 0x020001AA RID: 426
		private class SharedFormulaGroup
		{
			// Token: 0x170003BA RID: 954
			// (get) Token: 0x06000E32 RID: 3634 RVA: 0x00037DB2 File Offset: 0x00035FB2
			internal CellReference FirstCell
			{
				get
				{
					return this._firstCell;
				}
			}

			// Token: 0x06000E33 RID: 3635 RVA: 0x00037DBC File Offset: 0x00035FBC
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

			// Token: 0x06000E34 RID: 3636 RVA: 0x00037E68 File Offset: 0x00036068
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

			// Token: 0x06000E35 RID: 3637 RVA: 0x00037EE4 File Offset: 0x000360E4
			public void UnlinkSharedFormulas()
			{
				for (int i = 0; i < this._numberOfFormulas; i++)
				{
					this._frAggs[i].UnlinkSharedFormula();
				}
			}

			// Token: 0x170003BB RID: 955
			// (get) Token: 0x06000E36 RID: 3638 RVA: 0x00037F0F File Offset: 0x0003610F
			public SharedFormulaRecord SFR
			{
				get
				{
					return this._sfr;
				}
			}

			// Token: 0x06000E37 RID: 3639 RVA: 0x00037F18 File Offset: 0x00036118
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder(64);
				stringBuilder.Append(base.GetType().Name).Append(" [");
				stringBuilder.Append(this._sfr.Range.ToString());
				stringBuilder.Append("]");
				return stringBuilder.ToString();
			}

			// Token: 0x06000E38 RID: 3640 RVA: 0x00037F72 File Offset: 0x00036172
			public bool IsFirstCell(int row, int column)
			{
				return this._firstCell.Row == row && (int)this._firstCell.Col == column;
			}

			// Token: 0x04000859 RID: 2137
			private SharedFormulaRecord _sfr;

			// Token: 0x0400085A RID: 2138
			private FormulaRecordAggregate[] _frAggs;

			// Token: 0x0400085B RID: 2139
			private int _numberOfFormulas;

			// Token: 0x0400085C RID: 2140
			private CellReference _firstCell;
		}

		// Token: 0x020001AB RID: 427
		private class SharedFormulaGroupComparator : Comparer<SharedValueManager.SharedFormulaGroup>
		{
			// Token: 0x06000E39 RID: 3641 RVA: 0x00037F94 File Offset: 0x00036194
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

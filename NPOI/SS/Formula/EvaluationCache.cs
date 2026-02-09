using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula
{
	// Token: 0x020003CF RID: 975
	public class EvaluationCache
	{
		// Token: 0x060026CE RID: 9934 RVA: 0x0007C8A8 File Offset: 0x0007AAA8
		public EvaluationCache(IEvaluationListener evaluationListener)
		{
			this._evaluationListener = evaluationListener;
			this._plainCellCache = new PlainCellCache();
			this._formulaCellCache = new FormulaCellCache();
		}

		// Token: 0x060026CF RID: 9935 RVA: 0x0007C8D0 File Offset: 0x0007AAD0
		public void NotifyUpdateCell(int bookIndex, int sheetIndex, IEvaluationCell cell)
		{
			FormulaCellCacheEntry formulaCellCacheEntry = this._formulaCellCache.Get(cell);
			int rowIndex = cell.RowIndex;
			int columnIndex = cell.ColumnIndex;
			Loc key = new Loc(bookIndex, sheetIndex, cell.RowIndex, cell.ColumnIndex);
			PlainValueCellCacheEntry plainValueCellCacheEntry = this._plainCellCache.Get(key);
			if (cell.CellType == CellType.Formula)
			{
				if (formulaCellCacheEntry == null)
				{
					formulaCellCacheEntry = new FormulaCellCacheEntry();
					if (plainValueCellCacheEntry == null)
					{
						if (this._evaluationListener != null)
						{
							this._evaluationListener.OnChangeFromBlankValue(sheetIndex, rowIndex, columnIndex, cell, formulaCellCacheEntry);
						}
						this.UpdateAnyBlankReferencingFormulas(bookIndex, sheetIndex, rowIndex, columnIndex);
					}
					this._formulaCellCache.Put(cell, formulaCellCacheEntry);
				}
				else
				{
					formulaCellCacheEntry.RecurseClearCachedFormulaResults(this._evaluationListener);
					formulaCellCacheEntry.ClearFormulaEntry();
				}
				if (plainValueCellCacheEntry == null)
				{
					return;
				}
				plainValueCellCacheEntry.RecurseClearCachedFormulaResults(this._evaluationListener);
				this._plainCellCache.Remove(key);
				return;
			}
			else
			{
				ValueEval valueFromNonFormulaCell = WorkbookEvaluator.GetValueFromNonFormulaCell(cell);
				if (plainValueCellCacheEntry == null)
				{
					if (valueFromNonFormulaCell != BlankEval.instance)
					{
						plainValueCellCacheEntry = new PlainValueCellCacheEntry(valueFromNonFormulaCell);
						if (formulaCellCacheEntry == null)
						{
							if (this._evaluationListener != null)
							{
								this._evaluationListener.OnChangeFromBlankValue(sheetIndex, rowIndex, columnIndex, cell, plainValueCellCacheEntry);
							}
							this.UpdateAnyBlankReferencingFormulas(bookIndex, sheetIndex, rowIndex, columnIndex);
						}
						this._plainCellCache.Put(key, plainValueCellCacheEntry);
					}
				}
				else
				{
					if (plainValueCellCacheEntry.UpdateValue(valueFromNonFormulaCell))
					{
						plainValueCellCacheEntry.RecurseClearCachedFormulaResults(this._evaluationListener);
					}
					if (valueFromNonFormulaCell == BlankEval.instance)
					{
						this._plainCellCache.Remove(key);
					}
				}
				if (formulaCellCacheEntry == null)
				{
					return;
				}
				this._formulaCellCache.Remove(cell);
				formulaCellCacheEntry.SetSensitiveInputCells(null);
				formulaCellCacheEntry.RecurseClearCachedFormulaResults(this._evaluationListener);
				return;
			}
		}

		// Token: 0x060026D0 RID: 9936 RVA: 0x0007CA38 File Offset: 0x0007AC38
		private void UpdateAnyBlankReferencingFormulas(int bookIndex, int sheetIndex, int rowIndex, int columnIndex)
		{
			BookSheetKey bsk = new BookSheetKey(bookIndex, sheetIndex);
			this._formulaCellCache.ApplyOperation(new EvaluationCache.EntryOperation(bsk, rowIndex, columnIndex, this._evaluationListener));
		}

		// Token: 0x060026D1 RID: 9937 RVA: 0x0007CA68 File Offset: 0x0007AC68
		public PlainValueCellCacheEntry GetPlainValueEntry(int bookIndex, int sheetIndex, int rowIndex, int columnIndex, ValueEval value)
		{
			Loc key = new Loc(bookIndex, sheetIndex, rowIndex, columnIndex);
			PlainValueCellCacheEntry plainValueCellCacheEntry = this._plainCellCache.Get(key);
			if (plainValueCellCacheEntry == null)
			{
				plainValueCellCacheEntry = new PlainValueCellCacheEntry(value);
				this._plainCellCache.Put(key, plainValueCellCacheEntry);
				if (this._evaluationListener != null)
				{
					this._evaluationListener.OnReadPlainValue(sheetIndex, rowIndex, columnIndex, plainValueCellCacheEntry);
				}
			}
			else
			{
				if (!this.AreValuesEqual(plainValueCellCacheEntry.GetValue(), value))
				{
					throw new InvalidOperationException("value changed");
				}
				if (this._evaluationListener != null)
				{
					this._evaluationListener.OnCacheHit(sheetIndex, rowIndex, columnIndex, value);
				}
			}
			return plainValueCellCacheEntry;
		}

		// Token: 0x060026D2 RID: 9938 RVA: 0x0007CAF4 File Offset: 0x0007ACF4
		private bool AreValuesEqual(ValueEval a, ValueEval b)
		{
			if (a == null)
			{
				return false;
			}
			Type type = a.GetType();
			if (type != b.GetType())
			{
				return false;
			}
			if (a == BlankEval.instance)
			{
				return b == a;
			}
			if (type == typeof(NumberEval))
			{
				return ((NumberEval)a).NumberValue == ((NumberEval)b).NumberValue;
			}
			if (type == typeof(StringEval))
			{
				return ((StringEval)a).StringValue.Equals(((StringEval)b).StringValue);
			}
			if (type == typeof(BoolEval))
			{
				return ((BoolEval)a).BooleanValue == ((BoolEval)b).BooleanValue;
			}
			if (type == typeof(ErrorEval))
			{
				return ((ErrorEval)a).ErrorCode == ((ErrorEval)b).ErrorCode;
			}
			throw new InvalidOperationException("Unexpected value class (" + type.Name + ")");
		}

		// Token: 0x060026D3 RID: 9939 RVA: 0x0007CBF4 File Offset: 0x0007ADF4
		public FormulaCellCacheEntry GetOrCreateFormulaCellEntry(IEvaluationCell cell)
		{
			FormulaCellCacheEntry formulaCellCacheEntry = this._formulaCellCache.Get(cell);
			if (formulaCellCacheEntry == null)
			{
				formulaCellCacheEntry = new FormulaCellCacheEntry();
				this._formulaCellCache.Put(cell, formulaCellCacheEntry);
			}
			return formulaCellCacheEntry;
		}

		// Token: 0x060026D4 RID: 9940 RVA: 0x0007CC25 File Offset: 0x0007AE25
		public void Clear()
		{
			if (this._evaluationListener != null)
			{
				this._evaluationListener.OnClearWholeCache();
			}
			this._plainCellCache.Clear();
			this._formulaCellCache.Clear();
		}

		// Token: 0x060026D5 RID: 9941 RVA: 0x0007CC50 File Offset: 0x0007AE50
		public void NotifyDeleteCell(int bookIndex, int sheetIndex, IEvaluationCell cell)
		{
			if (cell.CellType == CellType.Formula)
			{
				FormulaCellCacheEntry formulaCellCacheEntry = this._formulaCellCache.Remove(cell);
				if (formulaCellCacheEntry == null)
				{
					return;
				}
				formulaCellCacheEntry.SetSensitiveInputCells(null);
				formulaCellCacheEntry.RecurseClearCachedFormulaResults(this._evaluationListener);
				return;
			}
			else
			{
				Loc key = new Loc(bookIndex, sheetIndex, cell.RowIndex, cell.ColumnIndex);
				PlainValueCellCacheEntry plainValueCellCacheEntry = this._plainCellCache.Get(key);
				if (plainValueCellCacheEntry == null)
				{
					return;
				}
				plainValueCellCacheEntry.RecurseClearCachedFormulaResults(this._evaluationListener);
				return;
			}
		}

		// Token: 0x040012C2 RID: 4802
		private PlainCellCache _plainCellCache;

		// Token: 0x040012C3 RID: 4803
		private FormulaCellCache _formulaCellCache;

		// Token: 0x040012C4 RID: 4804
		private IEvaluationListener _evaluationListener;

		// Token: 0x020003D1 RID: 977
		public class EntryOperation : IEntryOperation
		{
			// Token: 0x060026D7 RID: 9943 RVA: 0x0007CCBC File Offset: 0x0007AEBC
			public EntryOperation(BookSheetKey bsk, int rowIndex, int columnIndex, IEvaluationListener evaluationListener)
			{
				this.bsk = bsk;
				this.evaluationListener = evaluationListener;
				this.rowIndex = rowIndex;
				this.columnIndex = columnIndex;
			}

			// Token: 0x060026D8 RID: 9944 RVA: 0x0007CCE1 File Offset: 0x0007AEE1
			public void ProcessEntry(FormulaCellCacheEntry entry)
			{
				entry.NotifyUpdatedBlankCell(this.bsk, this.rowIndex, this.columnIndex, this.evaluationListener);
			}

			// Token: 0x040012C5 RID: 4805
			private BookSheetKey bsk;

			// Token: 0x040012C6 RID: 4806
			private int rowIndex;

			// Token: 0x040012C7 RID: 4807
			private int columnIndex;

			// Token: 0x040012C8 RID: 4808
			private IEvaluationListener evaluationListener;
		}
	}
}

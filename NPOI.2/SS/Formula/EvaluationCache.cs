using System;
using NPOI.HSSF.Record.Formula.Eval;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula
{
	// Token: 0x0200028B RID: 651
	public class EvaluationCache
	{
		// Token: 0x060017A0 RID: 6048 RVA: 0x000423BB File Offset: 0x000405BB
		public EvaluationCache(IEvaluationListener evaluationListener)
		{
			this._evaluationListener = evaluationListener;
			this._plainCellCache = new PlainCellCache();
			this._formulaCellCache = new FormulaCellCache();
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x000423E0 File Offset: 0x000405E0
		public void NotifyUpdateCell(int bookIndex, int sheetIndex, EvaluationCell cell)
		{
			FormulaCellCacheEntry formulaCellCacheEntry = this._formulaCellCache.Get(cell);
			Loc key = new Loc(bookIndex, sheetIndex, cell.RowIndex, cell.ColumnIndex);
			PlainValueCellCacheEntry plainValueCellCacheEntry = this._plainCellCache.Get(key);
			if (cell.CellType == CellType.FORMULA)
			{
				if (formulaCellCacheEntry == null)
				{
					if (plainValueCellCacheEntry == null)
					{
						this.UpdateAnyBlankReferencingFormulas(bookIndex, sheetIndex, cell.RowIndex, cell.ColumnIndex);
					}
					formulaCellCacheEntry = new FormulaCellCacheEntry();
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
					if (formulaCellCacheEntry == null)
					{
						this.UpdateAnyBlankReferencingFormulas(bookIndex, sheetIndex, cell.RowIndex, cell.ColumnIndex);
					}
					plainValueCellCacheEntry = new PlainValueCellCacheEntry(valueFromNonFormulaCell);
					this._plainCellCache.Put(key, plainValueCellCacheEntry);
					if (this._evaluationListener != null)
					{
						this._evaluationListener.OnReadPlainValue(sheetIndex, cell.RowIndex, cell.ColumnIndex, plainValueCellCacheEntry);
					}
				}
				else if (plainValueCellCacheEntry.UpdateValue(valueFromNonFormulaCell))
				{
					plainValueCellCacheEntry.RecurseClearCachedFormulaResults(this._evaluationListener);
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

		// Token: 0x060017A2 RID: 6050 RVA: 0x00042514 File Offset: 0x00040714
		private void UpdateAnyBlankReferencingFormulas(int bookIndex, int sheetIndex, int rowIndex, int columnIndex)
		{
			BookSheetKey bsk = new BookSheetKey(bookIndex, sheetIndex);
			this._formulaCellCache.ApplyOperation(new EvaluationCache.EntryOperation(bsk, rowIndex, columnIndex, this._evaluationListener));
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x00042544 File Offset: 0x00040744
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
					throw new InvalidOperationException("value Changed");
				}
				if (this._evaluationListener != null)
				{
					this._evaluationListener.OnCacheHit(sheetIndex, rowIndex, columnIndex, value);
				}
			}
			return plainValueCellCacheEntry;
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x000425D0 File Offset: 0x000407D0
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

		// Token: 0x060017A5 RID: 6053 RVA: 0x000426B8 File Offset: 0x000408B8
		public FormulaCellCacheEntry GetOrCreateFormulaCellEntry(EvaluationCell cell)
		{
			FormulaCellCacheEntry formulaCellCacheEntry = this._formulaCellCache.Get(cell);
			if (formulaCellCacheEntry == null)
			{
				formulaCellCacheEntry = new FormulaCellCacheEntry();
				this._formulaCellCache.Put(cell, formulaCellCacheEntry);
			}
			return formulaCellCacheEntry;
		}

		// Token: 0x060017A6 RID: 6054 RVA: 0x000426E9 File Offset: 0x000408E9
		public void Clear()
		{
			if (this._evaluationListener != null)
			{
				this._evaluationListener.OnClearWholeCache();
			}
			this._plainCellCache.Clear();
			this._formulaCellCache.Clear();
		}

		// Token: 0x060017A7 RID: 6055 RVA: 0x00042714 File Offset: 0x00040914
		public void NotifyDeleteCell(int bookIndex, int sheetIndex, EvaluationCell cell)
		{
			if (cell.CellType == CellType.FORMULA)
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

		// Token: 0x04000B4D RID: 2893
		private PlainCellCache _plainCellCache;

		// Token: 0x04000B4E RID: 2894
		private FormulaCellCache _formulaCellCache;

		// Token: 0x04000B4F RID: 2895
		private IEvaluationListener _evaluationListener;

		// Token: 0x0200028C RID: 652
		public class EntryOperation : IEntryOperation
		{
			// Token: 0x060017A8 RID: 6056 RVA: 0x00042780 File Offset: 0x00040980
			public EntryOperation(BookSheetKey bsk, int rowIndex, int columnIndex, IEvaluationListener evaluationListener)
			{
				this.bsk = bsk;
				this.evaluationListener = evaluationListener;
				this.rowIndex = rowIndex;
				this.columnIndex = columnIndex;
			}

			// Token: 0x060017A9 RID: 6057 RVA: 0x000427A5 File Offset: 0x000409A5
			public void ProcessEntry(FormulaCellCacheEntry entry)
			{
				entry.NotifyUpdatedBlankCell(this.bsk, this.rowIndex, this.columnIndex, this.evaluationListener);
			}

			// Token: 0x04000B50 RID: 2896
			private BookSheetKey bsk;

			// Token: 0x04000B51 RID: 2897
			private int rowIndex;

			// Token: 0x04000B52 RID: 2898
			private int columnIndex;

			// Token: 0x04000B53 RID: 2899
			private IEvaluationListener evaluationListener;
		}
	}
}

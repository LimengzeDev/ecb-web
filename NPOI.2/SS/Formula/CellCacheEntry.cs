using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.SS.Formula
{
	// Token: 0x02000160 RID: 352
	public abstract class CellCacheEntry : ICacheEntry
	{
		// Token: 0x06000D36 RID: 3382 RVA: 0x00021158 File Offset: 0x0001F358
		protected CellCacheEntry()
		{
			this._consumingCells = new FormulaCellCacheEntrySet();
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x0002116B File Offset: 0x0001F36B
		protected void ClearValue()
		{
			this._value = null;
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x00021174 File Offset: 0x0001F374
		public bool UpdateValue(ValueEval value)
		{
			if (value == null)
			{
				throw new ArgumentException("Did not expect To Update To null");
			}
			bool result = !CellCacheEntry.AreValuesEqual(this._value, value);
			this._value = value;
			return result;
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x000211A7 File Offset: 0x0001F3A7
		public ValueEval GetValue()
		{
			return this._value;
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x000211B0 File Offset: 0x0001F3B0
		private static bool AreValuesEqual(ValueEval a, ValueEval b)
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

		// Token: 0x06000D3B RID: 3387 RVA: 0x00021296 File Offset: 0x0001F496
		public void AddConsumingCell(FormulaCellCacheEntry cellLoc)
		{
			this._consumingCells.Add(cellLoc);
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x000212A4 File Offset: 0x0001F4A4
		public FormulaCellCacheEntry[] GetConsumingCells()
		{
			return this._consumingCells.ToArray();
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x000212B1 File Offset: 0x0001F4B1
		public void ClearConsumingCell(FormulaCellCacheEntry cce)
		{
			if (!this._consumingCells.Remove(cce))
			{
				throw new InvalidOperationException("Specified formula cell is not consumed by this cell");
			}
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x000212CC File Offset: 0x0001F4CC
		public void RecurseClearCachedFormulaResults(IEvaluationListener listener)
		{
			if (listener == null)
			{
				this.RecurseClearCachedFormulaResults();
				return;
			}
			listener.OnClearCachedValue(this);
			this.RecurseClearCachedFormulaResults(listener, 1);
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x000212E8 File Offset: 0x0001F4E8
		protected void RecurseClearCachedFormulaResults()
		{
			foreach (FormulaCellCacheEntry formulaCellCacheEntry in this.GetConsumingCells())
			{
				formulaCellCacheEntry.ClearFormulaEntry();
				formulaCellCacheEntry.RecurseClearCachedFormulaResults();
			}
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x0002131C File Offset: 0x0001F51C
		protected void RecurseClearCachedFormulaResults(IEvaluationListener listener, int depth)
		{
			FormulaCellCacheEntry[] consumingCells = this.GetConsumingCells();
			listener.SortDependentCachedValues(consumingCells);
			foreach (FormulaCellCacheEntry formulaCellCacheEntry in consumingCells)
			{
				listener.OnClearDependentCachedValue(formulaCellCacheEntry, depth);
				formulaCellCacheEntry.ClearFormulaEntry();
				formulaCellCacheEntry.RecurseClearCachedFormulaResults(listener, depth + 1);
			}
		}

		// Token: 0x040004E6 RID: 1254
		public static CellCacheEntry[] EMPTY_ARRAY = new CellCacheEntry[0];

		// Token: 0x040004E7 RID: 1255
		private FormulaCellCacheEntrySet _consumingCells;

		// Token: 0x040004E8 RID: 1256
		private ValueEval _value;
	}
}

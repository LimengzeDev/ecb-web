using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula
{
	// Token: 0x020003CB RID: 971
	public abstract class CellCacheEntry : ICacheEntry
	{
		// Token: 0x060026AE RID: 9902 RVA: 0x0007C0B0 File Offset: 0x0007A2B0
		protected CellCacheEntry()
		{
			this._consumingCells = new FormulaCellCacheEntrySet();
		}

		// Token: 0x060026AF RID: 9903 RVA: 0x0007C0C3 File Offset: 0x0007A2C3
		protected void ClearValue()
		{
			this._value = null;
		}

		// Token: 0x060026B0 RID: 9904 RVA: 0x0007C0CC File Offset: 0x0007A2CC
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

		// Token: 0x060026B1 RID: 9905 RVA: 0x0007C0FF File Offset: 0x0007A2FF
		public ValueEval GetValue()
		{
			return this._value;
		}

		// Token: 0x060026B2 RID: 9906 RVA: 0x0007C108 File Offset: 0x0007A308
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

		// Token: 0x060026B3 RID: 9907 RVA: 0x0007C207 File Offset: 0x0007A407
		public void AddConsumingCell(FormulaCellCacheEntry cellLoc)
		{
			this._consumingCells.Add(cellLoc);
		}

		// Token: 0x060026B4 RID: 9908 RVA: 0x0007C215 File Offset: 0x0007A415
		public FormulaCellCacheEntry[] GetConsumingCells()
		{
			return this._consumingCells.ToArray();
		}

		// Token: 0x060026B5 RID: 9909 RVA: 0x0007C222 File Offset: 0x0007A422
		public void ClearConsumingCell(FormulaCellCacheEntry cce)
		{
			if (!this._consumingCells.Remove(cce))
			{
				throw new InvalidOperationException("Specified formula cell is not consumed by this cell");
			}
		}

		// Token: 0x060026B6 RID: 9910 RVA: 0x0007C23D File Offset: 0x0007A43D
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

		// Token: 0x060026B7 RID: 9911 RVA: 0x0007C258 File Offset: 0x0007A458
		protected void RecurseClearCachedFormulaResults()
		{
			foreach (FormulaCellCacheEntry formulaCellCacheEntry in this.GetConsumingCells())
			{
				formulaCellCacheEntry.ClearFormulaEntry();
				formulaCellCacheEntry.RecurseClearCachedFormulaResults();
			}
		}

		// Token: 0x060026B8 RID: 9912 RVA: 0x0007C28C File Offset: 0x0007A48C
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

		// Token: 0x040012B8 RID: 4792
		public static CellCacheEntry[] EMPTY_ARRAY = new CellCacheEntry[0];

		// Token: 0x040012B9 RID: 4793
		private FormulaCellCacheEntrySet _consumingCells;

		// Token: 0x040012BA RID: 4794
		private ValueEval _value;
	}
}

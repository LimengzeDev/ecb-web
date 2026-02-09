using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000268 RID: 616
	internal class BooleanLookupComparer : LookupValueComparerBase
	{
		// Token: 0x06001666 RID: 5734 RVA: 0x0003CDDB File Offset: 0x0003AFDB
		public BooleanLookupComparer(BoolEval be) : base(be)
		{
			this._value = be.BooleanValue;
		}

		// Token: 0x06001667 RID: 5735 RVA: 0x0003CDF0 File Offset: 0x0003AFF0
		protected override CompareResult CompareSameType(ValueEval other)
		{
			BoolEval boolEval = (BoolEval)other;
			bool booleanValue = boolEval.BooleanValue;
			if (this._value == booleanValue)
			{
				return CompareResult.EQUAL;
			}
			if (this._value)
			{
				return CompareResult.GREATER_THAN;
			}
			return CompareResult.LESS_THAN;
		}

		// Token: 0x06001668 RID: 5736 RVA: 0x0003CE2D File Offset: 0x0003B02D
		protected override string GetValueAsString()
		{
			return this._value.ToString();
		}

		// Token: 0x040009EF RID: 2543
		private bool _value;
	}
}

using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200046A RID: 1130
	internal class BooleanLookupComparer : LookupValueComparerBase
	{
		// Token: 0x0600294D RID: 10573 RVA: 0x00085DD3 File Offset: 0x00083FD3
		public BooleanLookupComparer(BoolEval be) : base(be)
		{
			this._value = be.BooleanValue;
		}

		// Token: 0x0600294E RID: 10574 RVA: 0x00085DE8 File Offset: 0x00083FE8
		protected override CompareResult CompareSameType(ValueEval other)
		{
			BoolEval boolEval = (BoolEval)other;
			bool booleanValue = boolEval.BooleanValue;
			if (this._value == booleanValue)
			{
				return CompareResult.Equal;
			}
			if (this._value)
			{
				return CompareResult.GreaterThan;
			}
			return CompareResult.LessThan;
		}

		// Token: 0x0600294F RID: 10575 RVA: 0x00085E25 File Offset: 0x00084025
		protected override string GetValueAsString()
		{
			return this._value.ToString();
		}

		// Token: 0x040013A5 RID: 5029
		private bool _value;
	}
}

using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000A1 RID: 161
	public class DMin : IDStarAlgorithm
	{
		// Token: 0x060003B3 RID: 947 RVA: 0x0000E4C0 File Offset: 0x0000C6C0
		public void Reset()
		{
			this.minimumValue = null;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0000E4CC File Offset: 0x0000C6CC
		public bool ProcessMatch(ValueEval eval)
		{
			if (eval is NumericValueEval)
			{
				if (this.minimumValue == null)
				{
					this.minimumValue = eval;
				}
				else
				{
					double numberValue = ((NumericValueEval)eval).NumberValue;
					double numberValue2 = ((NumericValueEval)this.minimumValue).NumberValue;
					if (numberValue < numberValue2)
					{
						this.minimumValue = eval;
					}
				}
			}
			return true;
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x0000E51B File Offset: 0x0000C71B
		public ValueEval Result
		{
			get
			{
				if (this.minimumValue == null)
				{
					return NumberEval.ZERO;
				}
				return this.minimumValue;
			}
		}

		// Token: 0x04000311 RID: 785
		private ValueEval minimumValue;
	}
}

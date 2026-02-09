using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000A0 RID: 160
	public class DGet : IDStarAlgorithm
	{
		// Token: 0x060003AF RID: 943 RVA: 0x0000E478 File Offset: 0x0000C678
		public void Reset()
		{
			this.result = null;
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0000E481 File Offset: 0x0000C681
		public bool ProcessMatch(ValueEval eval)
		{
			if (this.result == null)
			{
				this.result = eval;
				return true;
			}
			this.result = ErrorEval.NUM_ERROR;
			return false;
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x0000E4A2 File Offset: 0x0000C6A2
		public ValueEval Result
		{
			get
			{
				if (this.result == null)
				{
					return ErrorEval.VALUE_INVALID;
				}
				return this.result;
			}
		}

		// Token: 0x04000310 RID: 784
		private ValueEval result;
	}
}

using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200045E RID: 1118
	public class SimpleValueVector : ValueVector
	{
		// Token: 0x06002915 RID: 10517 RVA: 0x000852CF File Offset: 0x000834CF
		public SimpleValueVector(ValueEval[] values)
		{
			this._values = values;
		}

		// Token: 0x06002916 RID: 10518 RVA: 0x000852DE File Offset: 0x000834DE
		public ValueEval GetItem(int index)
		{
			return this._values[index];
		}

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x06002917 RID: 10519 RVA: 0x000852E8 File Offset: 0x000834E8
		public int Size
		{
			get
			{
				return this._values.Length;
			}
		}

		// Token: 0x0400138C RID: 5004
		private ValueEval[] _values;
	}
}

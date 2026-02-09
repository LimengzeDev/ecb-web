using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200009F RID: 159
	public interface IDStarAlgorithm
	{
		// Token: 0x060003AC RID: 940
		void Reset();

		// Token: 0x060003AD RID: 941
		bool ProcessMatch(ValueEval Eval);

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060003AE RID: 942
		ValueEval Result { get; }
	}
}

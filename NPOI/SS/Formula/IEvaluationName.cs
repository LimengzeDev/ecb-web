using System;
using NPOI.SS.Formula.PTG;

namespace NPOI.SS.Formula
{
	// Token: 0x0200035F RID: 863
	public interface IEvaluationName
	{
		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x060021B0 RID: 8624
		string NameText { get; }

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x060021B1 RID: 8625
		bool IsFunctionName { get; }

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x060021B2 RID: 8626
		bool HasFormula { get; }

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x060021B3 RID: 8627
		Ptg[] NameDefinition { get; }

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x060021B4 RID: 8628
		bool IsRange { get; }

		// Token: 0x060021B5 RID: 8629
		NamePtg CreatePtg();
	}
}

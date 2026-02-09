using System;
using NPOI.HSSF.Record.Formula;

namespace NPOI.SS.Formula
{
	// Token: 0x0200006B RID: 107
	public interface EvaluationName
	{
		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000358 RID: 856
		string NameText { get; }

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000359 RID: 857
		bool IsFunctionName { get; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600035A RID: 858
		bool HasFormula { get; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600035B RID: 859
		Ptg[] NameDefinition { get; }

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600035C RID: 860
		bool IsRange { get; }

		// Token: 0x0600035D RID: 861
		NamePtg CreatePtg();
	}
}

using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000432 RID: 1074
	public interface I_MatchAreaPredicate : IMatchPredicate
	{
		// Token: 0x06002872 RID: 10354
		bool Matches(TwoDEval x, int rowIndex, int columnIndex);
	}
}

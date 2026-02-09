using System;

namespace NPOI.SS.Formula
{
	// Token: 0x0200012E RID: 302
	public class TotallyImmutable : IStabilityClassifier
	{
		// Token: 0x06000A85 RID: 2693 RVA: 0x000188EA File Offset: 0x00016AEA
		public override bool IsCellFinal(int sheetIndex, int rowIndex, int columnIndex)
		{
			return true;
		}
	}
}

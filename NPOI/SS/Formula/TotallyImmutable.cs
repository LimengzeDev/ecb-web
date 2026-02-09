using System;

namespace NPOI.SS.Formula
{
	// Token: 0x020004C8 RID: 1224
	public class TotallyImmutable : IStabilityClassifier
	{
		// Token: 0x06002A9A RID: 10906 RVA: 0x00089C9D File Offset: 0x00087E9D
		public override bool IsCellFinal(int sheetIndex, int rowIndex, int columnIndex)
		{
			return true;
		}
	}
}

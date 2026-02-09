using System;

namespace NPOI.SS.Formula
{
	// Token: 0x020004C7 RID: 1223
	public abstract class IStabilityClassifier
	{
		// Token: 0x06002A97 RID: 10903
		public abstract bool IsCellFinal(int sheetIndex, int rowIndex, int columnIndex);

		// Token: 0x040013EE RID: 5102
		private static IStabilityClassifier TOTALLY_IMMUTABLE = new TotallyImmutable();
	}
}

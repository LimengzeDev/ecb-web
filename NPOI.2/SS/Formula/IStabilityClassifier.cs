using System;

namespace NPOI.SS.Formula
{
	// Token: 0x0200012D RID: 301
	public abstract class IStabilityClassifier
	{
		// Token: 0x06000A83 RID: 2691
		public abstract bool IsCellFinal(int sheetIndex, int rowIndex, int columnIndex);

		// Token: 0x04000419 RID: 1049
		private IStabilityClassifier TOTALLY_IMMUTABLE = new TotallyImmutable();
	}
}

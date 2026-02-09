using System;

namespace NPOI.SS.Formula
{
	// Token: 0x020002E4 RID: 740
	public interface IEvaluationSheet
	{
		// Token: 0x06001C6A RID: 7274
		IEvaluationCell GetCell(int rowIndex, int columnIndex);
	}
}

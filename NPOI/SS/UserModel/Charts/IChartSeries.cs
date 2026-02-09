using System;
using NPOI.SS.Util;

namespace NPOI.SS.UserModel.Charts
{
	// Token: 0x020002F2 RID: 754
	public interface IChartSeries
	{
		// Token: 0x06001CB1 RID: 7345
		void SetTitle(string title);

		// Token: 0x06001CB2 RID: 7346
		void SetTitle(CellReference titleReference);

		// Token: 0x06001CB3 RID: 7347
		string GetTitleString();

		// Token: 0x06001CB4 RID: 7348
		CellReference GetTitleCellReference();

		// Token: 0x06001CB5 RID: 7349
		TitleType GetTitleType();
	}
}

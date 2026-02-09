using System;

namespace NPOI.SS.UserModel.Charts
{
	// Token: 0x020002FA RID: 762
	public interface ILineChartSeries<Tx, Ty> : IChartSeries
	{
		// Token: 0x06001CD0 RID: 7376
		IChartDataSource<Tx> GetCategoryAxisData();

		// Token: 0x06001CD1 RID: 7377
		IChartDataSource<Ty> GetValues();
	}
}

using System;

namespace NPOI.SS.UserModel.Charts
{
	// Token: 0x0200052A RID: 1322
	public interface IScatterChartSeries<Tx, Ty> : IChartSeries
	{
		// Token: 0x06002D31 RID: 11569
		IChartDataSource<Tx> GetXValues();

		// Token: 0x06002D32 RID: 11570
		IChartDataSource<Ty> GetYValues();
	}
}

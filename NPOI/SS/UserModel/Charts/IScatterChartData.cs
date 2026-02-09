using System;
using System.Collections.Generic;

namespace NPOI.SS.UserModel.Charts
{
	// Token: 0x02000529 RID: 1321
	public interface IScatterChartData<Tx, Ty> : IChartData
	{
		// Token: 0x06002D2F RID: 11567
		IScatterChartSeries<Tx, Ty> AddSeries(IChartDataSource<Tx> xs, IChartDataSource<Ty> ys);

		// Token: 0x06002D30 RID: 11568
		List<IScatterChartSeries<Tx, Ty>> GetSeries();
	}
}

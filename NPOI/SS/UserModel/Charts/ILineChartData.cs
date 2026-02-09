using System;
using System.Collections.Generic;

namespace NPOI.SS.UserModel.Charts
{
	// Token: 0x020002F9 RID: 761
	public interface ILineChartData<Tx, Ty> : IChartData
	{
		// Token: 0x06001CCE RID: 7374
		ILineChartSeries<Tx, Ty> AddSeries(IChartDataSource<Tx> categories, IChartDataSource<Ty> values);

		// Token: 0x06001CCF RID: 7375
		List<ILineChartSeries<Tx, Ty>> GetSeries();
	}
}

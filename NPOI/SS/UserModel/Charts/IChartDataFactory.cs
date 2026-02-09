using System;

namespace NPOI.SS.UserModel.Charts
{
	// Token: 0x02000523 RID: 1315
	public interface IChartDataFactory
	{
		// Token: 0x06002D17 RID: 11543
		IScatterChartData<Tx, Ty> CreateScatterChartData<Tx, Ty>();

		// Token: 0x06002D18 RID: 11544
		ILineChartData<Tx, Ty> CreateLineChartData<Tx, Ty>();
	}
}

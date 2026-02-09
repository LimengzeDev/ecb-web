using System;
using System.Collections.Generic;
using NPOI.SS.UserModel.Charts;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200051C RID: 1308
	public interface IChart : ManuallyPositionable
	{
		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x06002CF6 RID: 11510
		IChartDataFactory ChartDataFactory { get; }

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x06002CF7 RID: 11511
		IChartAxisFactory ChartAxisFactory { get; }

		// Token: 0x06002CF8 RID: 11512
		IChartLegend GetOrCreateLegend();

		// Token: 0x06002CF9 RID: 11513
		void DeleteLegend();

		// Token: 0x06002CFA RID: 11514
		List<IChartAxis> GetAxis();

		// Token: 0x06002CFB RID: 11515
		void Plot(IChartData data, params IChartAxis[] axis);
	}
}

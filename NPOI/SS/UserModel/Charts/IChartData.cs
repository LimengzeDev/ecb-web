using System;

namespace NPOI.SS.UserModel.Charts
{
	// Token: 0x020002F8 RID: 760
	public interface IChartData
	{
		// Token: 0x06001CCD RID: 7373
		void FillChart(IChart chart, params IChartAxis[] axis);
	}
}

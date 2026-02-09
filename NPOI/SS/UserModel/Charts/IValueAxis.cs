using System;

namespace NPOI.SS.UserModel.Charts
{
	// Token: 0x0200052B RID: 1323
	public interface IValueAxis : IChartAxis
	{
		// Token: 0x06002D33 RID: 11571
		AxisCrossBetween GetCrossBetween();

		// Token: 0x06002D34 RID: 11572
		void SetCrossBetween(AxisCrossBetween crossBetween);
	}
}

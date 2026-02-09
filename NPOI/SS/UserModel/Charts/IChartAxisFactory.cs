using System;

namespace NPOI.SS.UserModel.Charts
{
	// Token: 0x02000522 RID: 1314
	public interface IChartAxisFactory
	{
		// Token: 0x06002D15 RID: 11541
		IValueAxis CreateValueAxis(AxisPosition pos);

		// Token: 0x06002D16 RID: 11542
		IChartAxis CreateCategoryAxis(AxisPosition pos);
	}
}

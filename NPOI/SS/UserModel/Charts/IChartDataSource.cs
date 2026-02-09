using System;

namespace NPOI.SS.UserModel.Charts
{
	// Token: 0x020002F0 RID: 752
	public interface IChartDataSource<T>
	{
		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06001CAC RID: 7340
		int PointCount { get; }

		// Token: 0x06001CAD RID: 7341
		T GetPointAt(int index);

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06001CAE RID: 7342
		bool IsReference { get; }

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06001CAF RID: 7343
		bool IsNumeric { get; }

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06001CB0 RID: 7344
		string FormulaString { get; }
	}
}

using System;

namespace NPOI.SS.UserModel.Charts
{
	// Token: 0x02000524 RID: 1316
	public interface IChartLegend : ManuallyPositionable
	{
		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x06002D19 RID: 11545
		// (set) Token: 0x06002D1A RID: 11546
		LegendPosition Position { get; set; }

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x06002D1B RID: 11547
		// (set) Token: 0x06002D1C RID: 11548
		bool IsOverlay { get; set; }
	}
}

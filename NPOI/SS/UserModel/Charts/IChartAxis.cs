using System;

namespace NPOI.SS.UserModel.Charts
{
	// Token: 0x02000521 RID: 1313
	public interface IChartAxis
	{
		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x06002CFC RID: 11516
		long Id { get; }

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x06002CFD RID: 11517
		// (set) Token: 0x06002CFE RID: 11518
		AxisPosition Position { get; set; }

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x06002CFF RID: 11519
		// (set) Token: 0x06002D00 RID: 11520
		string NumberFormat { get; set; }

		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x06002D01 RID: 11521
		bool IsSetLogBase { get; }

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x06002D02 RID: 11522
		// (set) Token: 0x06002D03 RID: 11523
		double LogBase { get; set; }

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x06002D04 RID: 11524
		bool IsSetMinimum { get; }

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x06002D05 RID: 11525
		// (set) Token: 0x06002D06 RID: 11526
		double Minimum { get; set; }

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x06002D07 RID: 11527
		bool IsSetMaximum { get; }

		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x06002D08 RID: 11528
		// (set) Token: 0x06002D09 RID: 11529
		double Maximum { get; set; }

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x06002D0A RID: 11530
		// (set) Token: 0x06002D0B RID: 11531
		AxisOrientation Orientation { get; set; }

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x06002D0C RID: 11532
		// (set) Token: 0x06002D0D RID: 11533
		AxisCrosses Crosses { get; set; }

		// Token: 0x06002D0E RID: 11534
		void CrossAxis(IChartAxis axis);

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x06002D0F RID: 11535
		// (set) Token: 0x06002D10 RID: 11536
		bool IsVisible { get; set; }

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x06002D11 RID: 11537
		// (set) Token: 0x06002D12 RID: 11538
		AxisTickMark MajorTickMark { get; set; }

		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x06002D13 RID: 11539
		// (set) Token: 0x06002D14 RID: 11540
		AxisTickMark MinorTickMark { get; set; }
	}
}

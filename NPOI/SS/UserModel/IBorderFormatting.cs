using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000346 RID: 838
	public interface IBorderFormatting
	{
		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x06001FB5 RID: 8117
		// (set) Token: 0x06001FB6 RID: 8118
		BorderStyle BorderBottom { get; set; }

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x06001FB7 RID: 8119
		// (set) Token: 0x06001FB8 RID: 8120
		BorderStyle BorderDiagonal { get; set; }

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x06001FB9 RID: 8121
		// (set) Token: 0x06001FBA RID: 8122
		BorderStyle BorderLeft { get; set; }

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x06001FBB RID: 8123
		// (set) Token: 0x06001FBC RID: 8124
		BorderStyle BorderRight { get; set; }

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x06001FBD RID: 8125
		// (set) Token: 0x06001FBE RID: 8126
		BorderStyle BorderTop { get; set; }

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x06001FBF RID: 8127
		// (set) Token: 0x06001FC0 RID: 8128
		short BottomBorderColor { get; set; }

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06001FC1 RID: 8129
		// (set) Token: 0x06001FC2 RID: 8130
		short DiagonalBorderColor { get; set; }

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x06001FC3 RID: 8131
		// (set) Token: 0x06001FC4 RID: 8132
		short LeftBorderColor { get; set; }

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x06001FC5 RID: 8133
		// (set) Token: 0x06001FC6 RID: 8134
		short RightBorderColor { get; set; }

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x06001FC7 RID: 8135
		// (set) Token: 0x06001FC8 RID: 8136
		short TopBorderColor { get; set; }
	}
}

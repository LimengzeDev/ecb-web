using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000315 RID: 789
	public interface Hyperlink
	{
		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x06001D1A RID: 7450
		// (set) Token: 0x06001D1B RID: 7451
		string Address { get; set; }

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x06001D1C RID: 7452
		// (set) Token: 0x06001D1D RID: 7453
		string Label { get; set; }

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x06001D1E RID: 7454
		HyperlinkType Type { get; }

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x06001D1F RID: 7455
		// (set) Token: 0x06001D20 RID: 7456
		int FirstRow { get; set; }

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x06001D21 RID: 7457
		// (set) Token: 0x06001D22 RID: 7458
		int LastRow { get; set; }

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x06001D23 RID: 7459
		// (set) Token: 0x06001D24 RID: 7460
		int FirstColumn { get; set; }

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x06001D25 RID: 7461
		// (set) Token: 0x06001D26 RID: 7462
		int LastColumn { get; set; }

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06001D27 RID: 7463
		// (set) Token: 0x06001D28 RID: 7464
		string TextMark { get; set; }
	}
}

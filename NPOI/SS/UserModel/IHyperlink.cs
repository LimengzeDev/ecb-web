using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200036B RID: 875
	public interface IHyperlink
	{
		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x0600224D RID: 8781
		// (set) Token: 0x0600224E RID: 8782
		string Address { get; set; }

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x0600224F RID: 8783
		// (set) Token: 0x06002250 RID: 8784
		string Label { get; set; }

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x06002251 RID: 8785
		HyperlinkType Type { get; }

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x06002252 RID: 8786
		// (set) Token: 0x06002253 RID: 8787
		int FirstRow { get; set; }

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x06002254 RID: 8788
		// (set) Token: 0x06002255 RID: 8789
		int LastRow { get; set; }

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06002256 RID: 8790
		// (set) Token: 0x06002257 RID: 8791
		int FirstColumn { get; set; }

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x06002258 RID: 8792
		// (set) Token: 0x06002259 RID: 8793
		int LastColumn { get; set; }

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x0600225A RID: 8794
		// (set) Token: 0x0600225B RID: 8795
		string TextMark { get; set; }
	}
}

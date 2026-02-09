using System;

namespace NPOI.WP.UserModel
{
	// Token: 0x020005A3 RID: 1443
	public interface ICharacterRun
	{
		// Token: 0x17000D02 RID: 3330
		// (get) Token: 0x0600312F RID: 12591
		// (set) Token: 0x06003130 RID: 12592
		bool IsBold { get; set; }

		// Token: 0x17000D03 RID: 3331
		// (get) Token: 0x06003131 RID: 12593
		// (set) Token: 0x06003132 RID: 12594
		bool IsItalic { get; set; }

		// Token: 0x17000D04 RID: 3332
		// (get) Token: 0x06003133 RID: 12595
		// (set) Token: 0x06003134 RID: 12596
		bool IsSmallCaps { get; set; }

		// Token: 0x17000D05 RID: 3333
		// (get) Token: 0x06003135 RID: 12597
		// (set) Token: 0x06003136 RID: 12598
		bool IsCapitalized { get; set; }

		// Token: 0x17000D06 RID: 3334
		// (get) Token: 0x06003137 RID: 12599
		// (set) Token: 0x06003138 RID: 12600
		bool IsStrikeThrough { get; set; }

		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x06003139 RID: 12601
		// (set) Token: 0x0600313A RID: 12602
		bool IsDoubleStrikeThrough { get; set; }

		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x0600313B RID: 12603
		// (set) Token: 0x0600313C RID: 12604
		bool IsShadowed { get; set; }

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x0600313D RID: 12605
		// (set) Token: 0x0600313E RID: 12606
		bool IsEmbossed { get; set; }

		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x0600313F RID: 12607
		// (set) Token: 0x06003140 RID: 12608
		bool IsImprinted { get; set; }

		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x06003141 RID: 12609
		// (set) Token: 0x06003142 RID: 12610
		int FontSize { get; set; }

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x06003143 RID: 12611
		// (set) Token: 0x06003144 RID: 12612
		int CharacterSpacing { get; set; }

		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x06003145 RID: 12613
		// (set) Token: 0x06003146 RID: 12614
		int Kerning { get; set; }

		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x06003147 RID: 12615
		string FontName { get; }

		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x06003148 RID: 12616
		string Text { get; }
	}
}

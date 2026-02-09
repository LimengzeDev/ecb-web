using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000361 RID: 865
	public interface IFont
	{
		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x060021BD RID: 8637
		// (set) Token: 0x060021BE RID: 8638
		string FontName { get; set; }

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x060021BF RID: 8639
		// (set) Token: 0x060021C0 RID: 8640
		double FontHeight { get; set; }

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x060021C1 RID: 8641
		// (set) Token: 0x060021C2 RID: 8642
		short FontHeightInPoints { get; set; }

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x060021C3 RID: 8643
		// (set) Token: 0x060021C4 RID: 8644
		bool IsItalic { get; set; }

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x060021C5 RID: 8645
		// (set) Token: 0x060021C6 RID: 8646
		bool IsStrikeout { get; set; }

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x060021C7 RID: 8647
		// (set) Token: 0x060021C8 RID: 8648
		short Color { get; set; }

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x060021C9 RID: 8649
		// (set) Token: 0x060021CA RID: 8650
		FontSuperScript TypeOffset { get; set; }

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x060021CB RID: 8651
		// (set) Token: 0x060021CC RID: 8652
		FontUnderlineType Underline { get; set; }

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x060021CD RID: 8653
		// (set) Token: 0x060021CE RID: 8654
		short Charset { get; set; }

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x060021CF RID: 8655
		short Index { get; }

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x060021D0 RID: 8656
		// (set) Token: 0x060021D1 RID: 8657
		short Boldweight { get; set; }

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x060021D2 RID: 8658
		// (set) Token: 0x060021D3 RID: 8659
		bool IsBold { get; set; }
	}
}

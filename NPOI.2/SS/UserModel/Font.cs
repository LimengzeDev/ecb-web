using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200005A RID: 90
	public interface Font
	{
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060002B1 RID: 689
		// (set) Token: 0x060002B2 RID: 690
		string FontName { get; set; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060002B3 RID: 691
		// (set) Token: 0x060002B4 RID: 692
		short FontHeight { get; set; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060002B5 RID: 693
		// (set) Token: 0x060002B6 RID: 694
		short FontHeightInPoints { get; set; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060002B7 RID: 695
		// (set) Token: 0x060002B8 RID: 696
		bool IsItalic { get; set; }

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060002B9 RID: 697
		// (set) Token: 0x060002BA RID: 698
		bool IsStrikeout { get; set; }

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060002BB RID: 699
		// (set) Token: 0x060002BC RID: 700
		short Color { get; set; }

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060002BD RID: 701
		// (set) Token: 0x060002BE RID: 702
		short TypeOffset { get; set; }

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060002BF RID: 703
		// (set) Token: 0x060002C0 RID: 704
		byte Underline { get; set; }

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060002C1 RID: 705
		// (set) Token: 0x060002C2 RID: 706
		short Charset { get; set; }

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060002C3 RID: 707
		short Index { get; }

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060002C4 RID: 708
		// (set) Token: 0x060002C5 RID: 709
		short Boldweight { get; set; }
	}
}

using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000363 RID: 867
	public interface IFontFormatting
	{
		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x060021F0 RID: 8688
		// (set) Token: 0x060021F1 RID: 8689
		FontSuperScript EscapementType { get; set; }

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x060021F2 RID: 8690
		// (set) Token: 0x060021F3 RID: 8691
		short FontColorIndex { get; set; }

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x060021F4 RID: 8692
		// (set) Token: 0x060021F5 RID: 8693
		int FontHeight { get; set; }

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x060021F6 RID: 8694
		// (set) Token: 0x060021F7 RID: 8695
		FontUnderlineType UnderlineType { get; set; }

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x060021F8 RID: 8696
		bool IsBold { get; }

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x060021F9 RID: 8697
		bool IsItalic { get; }

		// Token: 0x060021FA RID: 8698
		void SetFontStyle(bool italic, bool bold);

		// Token: 0x060021FB RID: 8699
		void ResetFontStyle();
	}
}

using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200054B RID: 1355
	public interface ITextbox : IShape
	{
		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x06002D79 RID: 11641
		// (set) Token: 0x06002D7A RID: 11642
		IRichTextString String { get; set; }

		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x06002D7B RID: 11643
		// (set) Token: 0x06002D7C RID: 11644
		int MarginLeft { get; set; }

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x06002D7D RID: 11645
		// (set) Token: 0x06002D7E RID: 11646
		int MarginRight { get; set; }

		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x06002D7F RID: 11647
		// (set) Token: 0x06002D80 RID: 11648
		int MarginTop { get; set; }

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x06002D81 RID: 11649
		// (set) Token: 0x06002D82 RID: 11650
		int MarginBottom { get; set; }

		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x06002D83 RID: 11651
		// (set) Token: 0x06002D84 RID: 11652
		short HorizontalAlignment { get; set; }

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x06002D85 RID: 11653
		// (set) Token: 0x06002D86 RID: 11654
		short VerticalAlignment { get; set; }
	}
}

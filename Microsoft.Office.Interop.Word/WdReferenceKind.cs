using System;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200007D RID: 125
	public enum WdReferenceKind
	{
		// Token: 0x040006DA RID: 1754
		wdContentText = -1,
		// Token: 0x040006DB RID: 1755
		wdNumberRelativeContext = -2,
		// Token: 0x040006DC RID: 1756
		wdNumberNoContext = -3,
		// Token: 0x040006DD RID: 1757
		wdNumberFullContext = -4,
		// Token: 0x040006DE RID: 1758
		wdEntireCaption = 2,
		// Token: 0x040006DF RID: 1759
		wdOnlyLabelAndNumber,
		// Token: 0x040006E0 RID: 1760
		wdOnlyCaptionText,
		// Token: 0x040006E1 RID: 1761
		wdFootnoteNumber,
		// Token: 0x040006E2 RID: 1762
		wdEndnoteNumber,
		// Token: 0x040006E3 RID: 1763
		wdPageNumber,
		// Token: 0x040006E4 RID: 1764
		wdPosition = 15,
		// Token: 0x040006E5 RID: 1765
		wdFootnoteNumberFormatted,
		// Token: 0x040006E6 RID: 1766
		wdEndnoteNumberFormatted
	}
}

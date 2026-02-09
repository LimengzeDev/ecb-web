using System;

namespace System.ComponentModel
{
	// Token: 0x0200058D RID: 1421
	public enum MaskedTextResultHint
	{
		// Token: 0x040029F5 RID: 10741
		Unknown,
		// Token: 0x040029F6 RID: 10742
		CharacterEscaped,
		// Token: 0x040029F7 RID: 10743
		NoEffect,
		// Token: 0x040029F8 RID: 10744
		SideEffect,
		// Token: 0x040029F9 RID: 10745
		Success,
		// Token: 0x040029FA RID: 10746
		AsciiCharacterExpected = -1,
		// Token: 0x040029FB RID: 10747
		AlphanumericCharacterExpected = -2,
		// Token: 0x040029FC RID: 10748
		DigitExpected = -3,
		// Token: 0x040029FD RID: 10749
		LetterExpected = -4,
		// Token: 0x040029FE RID: 10750
		SignedDigitExpected = -5,
		// Token: 0x040029FF RID: 10751
		InvalidInput = -51,
		// Token: 0x04002A00 RID: 10752
		PromptCharNotAllowed = -52,
		// Token: 0x04002A01 RID: 10753
		UnavailableEditPosition = -53,
		// Token: 0x04002A02 RID: 10754
		NonEditPosition = -54,
		// Token: 0x04002A03 RID: 10755
		PositionOutOfRange = -55
	}
}

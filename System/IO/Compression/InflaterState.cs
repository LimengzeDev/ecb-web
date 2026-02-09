using System;

namespace System.IO.Compression
{
	// Token: 0x02000432 RID: 1074
	internal enum InflaterState
	{
		// Token: 0x040021F4 RID: 8692
		ReadingHeader,
		// Token: 0x040021F5 RID: 8693
		ReadingBFinal = 2,
		// Token: 0x040021F6 RID: 8694
		ReadingBType,
		// Token: 0x040021F7 RID: 8695
		ReadingNumLitCodes,
		// Token: 0x040021F8 RID: 8696
		ReadingNumDistCodes,
		// Token: 0x040021F9 RID: 8697
		ReadingNumCodeLengthCodes,
		// Token: 0x040021FA RID: 8698
		ReadingCodeLengthCodes,
		// Token: 0x040021FB RID: 8699
		ReadingTreeCodesBefore,
		// Token: 0x040021FC RID: 8700
		ReadingTreeCodesAfter,
		// Token: 0x040021FD RID: 8701
		DecodeTop,
		// Token: 0x040021FE RID: 8702
		HaveInitialLength,
		// Token: 0x040021FF RID: 8703
		HaveFullLength,
		// Token: 0x04002200 RID: 8704
		HaveDistCode,
		// Token: 0x04002201 RID: 8705
		UncompressedAligning = 15,
		// Token: 0x04002202 RID: 8706
		UncompressedByte1,
		// Token: 0x04002203 RID: 8707
		UncompressedByte2,
		// Token: 0x04002204 RID: 8708
		UncompressedByte3,
		// Token: 0x04002205 RID: 8709
		UncompressedByte4,
		// Token: 0x04002206 RID: 8710
		DecodingUncompressed,
		// Token: 0x04002207 RID: 8711
		StartReadingFooter,
		// Token: 0x04002208 RID: 8712
		ReadingFooter,
		// Token: 0x04002209 RID: 8713
		VerifyingFooter,
		// Token: 0x0400220A RID: 8714
		Done
	}
}

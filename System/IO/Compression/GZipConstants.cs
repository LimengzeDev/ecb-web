using System;

namespace System.IO.Compression
{
	// Token: 0x0200042E RID: 1070
	internal static class GZipConstants
	{
		// Token: 0x040021BF RID: 8639
		internal const int CompressionLevel_3 = 3;

		// Token: 0x040021C0 RID: 8640
		internal const int CompressionLevel_10 = 10;

		// Token: 0x040021C1 RID: 8641
		internal const long FileLengthModulo = 4294967296L;

		// Token: 0x040021C2 RID: 8642
		internal const byte ID1 = 31;

		// Token: 0x040021C3 RID: 8643
		internal const byte ID2 = 139;

		// Token: 0x040021C4 RID: 8644
		internal const byte Deflate = 8;

		// Token: 0x040021C5 RID: 8645
		internal const int Xfl_HeaderPos = 8;

		// Token: 0x040021C6 RID: 8646
		internal const byte Xfl_FastestAlgorithm = 4;

		// Token: 0x040021C7 RID: 8647
		internal const byte Xfl_MaxCompressionSlowestAlgorithm = 2;
	}
}

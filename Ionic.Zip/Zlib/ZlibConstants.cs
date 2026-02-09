using System;

namespace Ionic.Zlib
{
	// Token: 0x02000041 RID: 65
	public static class ZlibConstants
	{
		// Token: 0x040001B2 RID: 434
		public const int WindowBitsMax = 15;

		// Token: 0x040001B3 RID: 435
		public const int WindowBitsDefault = 15;

		// Token: 0x040001B4 RID: 436
		public const int Z_OK = 0;

		// Token: 0x040001B5 RID: 437
		public const int Z_STREAM_END = 1;

		// Token: 0x040001B6 RID: 438
		public const int Z_NEED_DICT = 2;

		// Token: 0x040001B7 RID: 439
		public const int Z_STREAM_ERROR = -2;

		// Token: 0x040001B8 RID: 440
		public const int Z_DATA_ERROR = -3;

		// Token: 0x040001B9 RID: 441
		public const int Z_BUF_ERROR = -5;

		// Token: 0x040001BA RID: 442
		public const int WorkingBufferSizeDefault = 16384;

		// Token: 0x040001BB RID: 443
		public const int WorkingBufferSizeMin = 1024;
	}
}

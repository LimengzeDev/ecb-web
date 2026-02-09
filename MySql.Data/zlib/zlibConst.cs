using System;

namespace zlib
{
	// Token: 0x02000003 RID: 3
	internal sealed class zlibConst
	{
		// Token: 0x06000006 RID: 6 RVA: 0x0000219F File Offset: 0x0000119F
		public static string version()
		{
			return "1.0.2";
		}

		// Token: 0x04000004 RID: 4
		private const string version_Renamed_Field = "1.0.2";

		// Token: 0x04000005 RID: 5
		public const int Z_NO_COMPRESSION = 0;

		// Token: 0x04000006 RID: 6
		public const int Z_BEST_SPEED = 1;

		// Token: 0x04000007 RID: 7
		public const int Z_BEST_COMPRESSION = 9;

		// Token: 0x04000008 RID: 8
		public const int Z_DEFAULT_COMPRESSION = -1;

		// Token: 0x04000009 RID: 9
		public const int Z_FILTERED = 1;

		// Token: 0x0400000A RID: 10
		public const int Z_HUFFMAN_ONLY = 2;

		// Token: 0x0400000B RID: 11
		public const int Z_DEFAULT_STRATEGY = 0;

		// Token: 0x0400000C RID: 12
		public const int Z_NO_FLUSH = 0;

		// Token: 0x0400000D RID: 13
		public const int Z_PARTIAL_FLUSH = 1;

		// Token: 0x0400000E RID: 14
		public const int Z_SYNC_FLUSH = 2;

		// Token: 0x0400000F RID: 15
		public const int Z_FULL_FLUSH = 3;

		// Token: 0x04000010 RID: 16
		public const int Z_FINISH = 4;

		// Token: 0x04000011 RID: 17
		public const int Z_OK = 0;

		// Token: 0x04000012 RID: 18
		public const int Z_STREAM_END = 1;

		// Token: 0x04000013 RID: 19
		public const int Z_NEED_DICT = 2;

		// Token: 0x04000014 RID: 20
		public const int Z_ERRNO = -1;

		// Token: 0x04000015 RID: 21
		public const int Z_STREAM_ERROR = -2;

		// Token: 0x04000016 RID: 22
		public const int Z_DATA_ERROR = -3;

		// Token: 0x04000017 RID: 23
		public const int Z_MEM_ERROR = -4;

		// Token: 0x04000018 RID: 24
		public const int Z_BUF_ERROR = -5;

		// Token: 0x04000019 RID: 25
		public const int Z_VERSION_ERROR = -6;
	}
}

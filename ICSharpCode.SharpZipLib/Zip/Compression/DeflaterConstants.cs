using System;

namespace ICSharpCode.SharpZipLib.Zip.Compression
{
	// Token: 0x0200003D RID: 61
	public class DeflaterConstants
	{
		// Token: 0x0400015A RID: 346
		public const bool DEBUGGING = false;

		// Token: 0x0400015B RID: 347
		public const int STORED_BLOCK = 0;

		// Token: 0x0400015C RID: 348
		public const int STATIC_TREES = 1;

		// Token: 0x0400015D RID: 349
		public const int DYN_TREES = 2;

		// Token: 0x0400015E RID: 350
		public const int PRESET_DICT = 32;

		// Token: 0x0400015F RID: 351
		public const int DEFAULT_MEM_LEVEL = 8;

		// Token: 0x04000160 RID: 352
		public const int MAX_MATCH = 258;

		// Token: 0x04000161 RID: 353
		public const int MIN_MATCH = 3;

		// Token: 0x04000162 RID: 354
		public const int MAX_WBITS = 15;

		// Token: 0x04000163 RID: 355
		public const int WSIZE = 32768;

		// Token: 0x04000164 RID: 356
		public const int WMASK = 32767;

		// Token: 0x04000165 RID: 357
		public const int HASH_BITS = 15;

		// Token: 0x04000166 RID: 358
		public const int HASH_SIZE = 32768;

		// Token: 0x04000167 RID: 359
		public const int HASH_MASK = 32767;

		// Token: 0x04000168 RID: 360
		public const int HASH_SHIFT = 5;

		// Token: 0x04000169 RID: 361
		public const int MIN_LOOKAHEAD = 262;

		// Token: 0x0400016A RID: 362
		public const int MAX_DIST = 32506;

		// Token: 0x0400016B RID: 363
		public const int PENDING_BUF_SIZE = 65536;

		// Token: 0x0400016C RID: 364
		public const int DEFLATE_STORED = 0;

		// Token: 0x0400016D RID: 365
		public const int DEFLATE_FAST = 1;

		// Token: 0x0400016E RID: 366
		public const int DEFLATE_SLOW = 2;

		// Token: 0x0400016F RID: 367
		public static int MAX_BLOCK_SIZE = Math.Min(65535, 65531);

		// Token: 0x04000170 RID: 368
		public static int[] GOOD_LENGTH = new int[]
		{
			0,
			4,
			4,
			4,
			4,
			8,
			8,
			8,
			32,
			32
		};

		// Token: 0x04000171 RID: 369
		public static int[] MAX_LAZY = new int[]
		{
			0,
			4,
			5,
			6,
			4,
			16,
			16,
			32,
			128,
			258
		};

		// Token: 0x04000172 RID: 370
		public static int[] NICE_LENGTH = new int[]
		{
			0,
			8,
			16,
			32,
			16,
			32,
			128,
			128,
			258,
			258
		};

		// Token: 0x04000173 RID: 371
		public static int[] MAX_CHAIN = new int[]
		{
			0,
			4,
			8,
			32,
			16,
			32,
			128,
			256,
			1024,
			4096
		};

		// Token: 0x04000174 RID: 372
		public static int[] COMPR_FUNC = new int[]
		{
			0,
			1,
			1,
			1,
			1,
			2,
			2,
			2,
			2,
			2
		};
	}
}

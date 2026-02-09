using System;

namespace NPOI.POIFS.Common
{
	// Token: 0x020002D8 RID: 728
	public class POIFSConstants
	{
		// Token: 0x04001025 RID: 4133
		public const int SMALLER_BIG_BLOCK_SIZE = 512;

		// Token: 0x04001026 RID: 4134
		public const int LARGER_BIG_BLOCK_SIZE = 4096;

		// Token: 0x04001027 RID: 4135
		public const int BIG_BLOCK_SIZE = 512;

		// Token: 0x04001028 RID: 4136
		public const int MINI_BLOCK_SIZE = 64;

		// Token: 0x04001029 RID: 4137
		public const int SMALL_BLOCK_SIZE = 64;

		// Token: 0x0400102A RID: 4138
		public const int PROPERTY_SIZE = 128;

		// Token: 0x0400102B RID: 4139
		public const int BIG_BLOCK_MINIMUM_DOCUMENT_SIZE = 4096;

		// Token: 0x0400102C RID: 4140
		public const int LARGEST_REGULAR_SECTOR_NUMBER = -5;

		// Token: 0x0400102D RID: 4141
		public const int FAT_SECTOR_BLOCK = -3;

		// Token: 0x0400102E RID: 4142
		public const int DIFAT_SECTOR_BLOCK = -4;

		// Token: 0x0400102F RID: 4143
		public const int END_OF_CHAIN = -2;

		// Token: 0x04001030 RID: 4144
		public const int UNUSED_BLOCK = -1;

		// Token: 0x04001031 RID: 4145
		public static readonly POIFSBigBlockSize SMALLER_BIG_BLOCK_SIZE_DETAILS = new POIFSBigBlockSize(512, 9);

		// Token: 0x04001032 RID: 4146
		public static readonly POIFSBigBlockSize LARGER_BIG_BLOCK_SIZE_DETAILS = new POIFSBigBlockSize(4096, 12);

		// Token: 0x04001033 RID: 4147
		public static readonly byte[] OOXML_FILE_HEADER = new byte[]
		{
			80,
			75,
			3,
			4
		};
	}
}

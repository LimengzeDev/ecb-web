using System;

namespace NPOI.POIFS.Common
{
	// Token: 0x020000BA RID: 186
	public class POIFSConstants
	{
		// Token: 0x040002AB RID: 683
		public const int BIG_BLOCK_SIZE = 512;

		// Token: 0x040002AC RID: 684
		public const int MINI_BLOCK_SIZE = 64;

		// Token: 0x040002AD RID: 685
		public const int LARGER_BIG_BLOCK_SIZE = 4096;

		// Token: 0x040002AE RID: 686
		public const int FATSECT = -3;

		// Token: 0x040002AF RID: 687
		public const int DIFSECT = -4;

		// Token: 0x040002B0 RID: 688
		public const int END_OF_CHAIN = -2;

		// Token: 0x040002B1 RID: 689
		public const int PROPERTY_SIZE = 128;

		// Token: 0x040002B2 RID: 690
		public const int UNUSED_BLOCK = -1;

		// Token: 0x040002B3 RID: 691
		public static byte[] OOXML_FILE_HEADER = new byte[]
		{
			80,
			75,
			3,
			4
		};
	}
}

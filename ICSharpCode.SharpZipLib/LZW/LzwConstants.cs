using System;

namespace ICSharpCode.SharpZipLib.LZW
{
	// Token: 0x0200002B RID: 43
	public sealed class LzwConstants
	{
		// Token: 0x06000146 RID: 326 RVA: 0x000094E4 File Offset: 0x000084E4
		private LzwConstants()
		{
		}

		// Token: 0x040000A8 RID: 168
		public const int MAGIC = 8093;

		// Token: 0x040000A9 RID: 169
		public const int MAX_BITS = 16;

		// Token: 0x040000AA RID: 170
		public const int BIT_MASK = 31;

		// Token: 0x040000AB RID: 171
		public const int EXTENDED_MASK = 32;

		// Token: 0x040000AC RID: 172
		public const int RESERVED_MASK = 96;

		// Token: 0x040000AD RID: 173
		public const int BLOCK_MODE_MASK = 128;

		// Token: 0x040000AE RID: 174
		public const int HDR_SIZE = 3;

		// Token: 0x040000AF RID: 175
		public const int INIT_BITS = 9;
	}
}

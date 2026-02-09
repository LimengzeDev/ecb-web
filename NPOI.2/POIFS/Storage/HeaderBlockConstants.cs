using System;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000164 RID: 356
	public class HeaderBlockConstants
	{
		// Token: 0x040004F9 RID: 1273
		public const long _signature = -2226271756974174256L;

		// Token: 0x040004FA RID: 1274
		public const int _bat_array_offset = 76;

		// Token: 0x040004FB RID: 1275
		public const int _max_bats_in_header = 109;

		// Token: 0x040004FC RID: 1276
		public const int _signature_offset = 0;

		// Token: 0x040004FD RID: 1277
		public const int _bat_count_offset = 44;

		// Token: 0x040004FE RID: 1278
		public const int _property_start_offset = 48;

		// Token: 0x040004FF RID: 1279
		public const int _sbat_start_offset = 60;

		// Token: 0x04000500 RID: 1280
		public const int _sbat_block_count_offset = 64;

		// Token: 0x04000501 RID: 1281
		public const int _xbat_start_offset = 68;

		// Token: 0x04000502 RID: 1282
		public const int _xbat_count_offset = 72;
	}
}

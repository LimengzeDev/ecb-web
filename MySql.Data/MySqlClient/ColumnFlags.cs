using System;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000031 RID: 49
	internal enum ColumnFlags
	{
		// Token: 0x040001DE RID: 478
		NOT_NULL = 1,
		// Token: 0x040001DF RID: 479
		PRIMARY_KEY,
		// Token: 0x040001E0 RID: 480
		UNIQUE_KEY = 4,
		// Token: 0x040001E1 RID: 481
		MULTIPLE_KEY = 8,
		// Token: 0x040001E2 RID: 482
		BLOB = 16,
		// Token: 0x040001E3 RID: 483
		UNSIGNED = 32,
		// Token: 0x040001E4 RID: 484
		ZERO_FILL = 64,
		// Token: 0x040001E5 RID: 485
		BINARY = 128,
		// Token: 0x040001E6 RID: 486
		ENUM = 256,
		// Token: 0x040001E7 RID: 487
		AUTO_INCREMENT = 512,
		// Token: 0x040001E8 RID: 488
		TIMESTAMP = 1024,
		// Token: 0x040001E9 RID: 489
		SET = 2048,
		// Token: 0x040001EA RID: 490
		NUMBER = 32768
	}
}

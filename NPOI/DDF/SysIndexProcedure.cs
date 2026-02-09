using System;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000007 RID: 7
	public class SysIndexProcedure
	{
		// Token: 0x06000036 RID: 54 RVA: 0x00002B8C File Offset: 0x00000D8C
		internal static SysIndexProcedure[] Values()
		{
			return new SysIndexProcedure[]
			{
				SysIndexProcedure.DARKEN_COLOR,
				SysIndexProcedure.LIGHTEN_COLOR,
				SysIndexProcedure.ADD_GRAY_LEVEL,
				SysIndexProcedure.SUB_GRAY_LEVEL,
				SysIndexProcedure.REVERSE_GRAY_LEVEL,
				SysIndexProcedure.THRESHOLD,
				SysIndexProcedure.INVERT_AFTER,
				SysIndexProcedure.INVERT_HIGHBIT_AFTER
			};
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002BE1 File Offset: 0x00000DE1
		internal SysIndexProcedure(int mask)
		{
			this.mask = new BitField(mask);
		}

		// Token: 0x04000012 RID: 18
		public static SysIndexProcedure DARKEN_COLOR = new SysIndexProcedure(1);

		// Token: 0x04000013 RID: 19
		public static SysIndexProcedure LIGHTEN_COLOR = new SysIndexProcedure(2);

		// Token: 0x04000014 RID: 20
		public static SysIndexProcedure ADD_GRAY_LEVEL = new SysIndexProcedure(3);

		// Token: 0x04000015 RID: 21
		public static SysIndexProcedure SUB_GRAY_LEVEL = new SysIndexProcedure(4);

		// Token: 0x04000016 RID: 22
		public static SysIndexProcedure REVERSE_GRAY_LEVEL = new SysIndexProcedure(5);

		// Token: 0x04000017 RID: 23
		public static SysIndexProcedure THRESHOLD = new SysIndexProcedure(6);

		// Token: 0x04000018 RID: 24
		public static SysIndexProcedure INVERT_AFTER = new SysIndexProcedure(32);

		// Token: 0x04000019 RID: 25
		public static SysIndexProcedure INVERT_HIGHBIT_AFTER = new SysIndexProcedure(64);

		// Token: 0x0400001A RID: 26
		internal BitField mask;
	}
}

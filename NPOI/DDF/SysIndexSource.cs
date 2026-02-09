using System;

namespace NPOI.DDF
{
	// Token: 0x02000006 RID: 6
	public class SysIndexSource
	{
		// Token: 0x06000033 RID: 51 RVA: 0x00002AA8 File Offset: 0x00000CA8
		internal static SysIndexSource[] Values()
		{
			return new SysIndexSource[]
			{
				SysIndexSource.FILL_COLOR,
				SysIndexSource.LINE_OR_FILL_COLOR,
				SysIndexSource.SHADOW_COLOR,
				SysIndexSource.CURRENT_OR_LAST_COLOR,
				SysIndexSource.FILL_BACKGROUND_COLOR,
				SysIndexSource.LINE_BACKGROUND_COLOR,
				SysIndexSource.FILL_OR_LINE_COLOR
			};
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002AF5 File Offset: 0x00000CF5
		internal SysIndexSource(int value)
		{
			this.value = value;
		}

		// Token: 0x04000009 RID: 9
		public static SysIndexSource FILL_COLOR = new SysIndexSource(240);

		// Token: 0x0400000A RID: 10
		public static SysIndexSource LINE_OR_FILL_COLOR = new SysIndexSource(241);

		// Token: 0x0400000B RID: 11
		public static SysIndexSource LINE_COLOR = new SysIndexSource(242);

		// Token: 0x0400000C RID: 12
		public static SysIndexSource SHADOW_COLOR = new SysIndexSource(243);

		// Token: 0x0400000D RID: 13
		public static SysIndexSource CURRENT_OR_LAST_COLOR = new SysIndexSource(244);

		// Token: 0x0400000E RID: 14
		public static SysIndexSource FILL_BACKGROUND_COLOR = new SysIndexSource(245);

		// Token: 0x0400000F RID: 15
		public static SysIndexSource LINE_BACKGROUND_COLOR = new SysIndexSource(246);

		// Token: 0x04000010 RID: 16
		public static SysIndexSource FILL_OR_LINE_COLOR = new SysIndexSource(247);

		// Token: 0x04000011 RID: 17
		internal int value;
	}
}

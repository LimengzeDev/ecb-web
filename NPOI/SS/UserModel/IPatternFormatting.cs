using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x020003AA RID: 938
	public interface IPatternFormatting
	{
		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x060023F6 RID: 9206
		// (set) Token: 0x060023F7 RID: 9207
		short FillBackgroundColor { get; set; }

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x060023F8 RID: 9208
		// (set) Token: 0x060023F9 RID: 9209
		short FillForegroundColor { get; set; }

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x060023FA RID: 9210
		// (set) Token: 0x060023FB RID: 9211
		short FillPattern { get; set; }
	}
}

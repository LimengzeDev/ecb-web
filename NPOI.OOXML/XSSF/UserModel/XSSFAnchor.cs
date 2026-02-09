using System;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000042 RID: 66
	public abstract class XSSFAnchor
	{
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000293 RID: 659
		// (set) Token: 0x06000294 RID: 660
		public abstract int Dx1 { get; set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000295 RID: 661
		// (set) Token: 0x06000296 RID: 662
		public abstract int Dy1 { get; set; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000297 RID: 663
		// (set) Token: 0x06000298 RID: 664
		public abstract int Dy2 { get; set; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000299 RID: 665
		// (set) Token: 0x0600029A RID: 666
		public abstract int Dx2 { get; set; }
	}
}

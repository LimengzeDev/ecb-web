using System;

namespace NPOI.POIFS.Properties
{
	// Token: 0x02000017 RID: 23
	public interface Child
	{
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000D3 RID: 211
		// (set) Token: 0x060000D4 RID: 212
		Child PreviousChild { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000D5 RID: 213
		// (set) Token: 0x060000D6 RID: 214
		Child NextChild { get; set; }
	}
}

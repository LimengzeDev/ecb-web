using System;

namespace NPOI.POIFS.Properties
{
	// Token: 0x02000317 RID: 791
	public interface Child
	{
		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06001E05 RID: 7685
		// (set) Token: 0x06001E06 RID: 7686
		Child PreviousChild { get; set; }

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06001E07 RID: 7687
		// (set) Token: 0x06001E08 RID: 7688
		Child NextChild { get; set; }
	}
}

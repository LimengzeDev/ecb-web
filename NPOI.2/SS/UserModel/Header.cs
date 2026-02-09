using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000066 RID: 102
	public interface Header : HeaderFooter
	{
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000330 RID: 816
		// (set) Token: 0x06000331 RID: 817
		string Left { get; set; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000332 RID: 818
		// (set) Token: 0x06000333 RID: 819
		string Center { get; set; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000334 RID: 820
		// (set) Token: 0x06000335 RID: 821
		string Right { get; set; }
	}
}

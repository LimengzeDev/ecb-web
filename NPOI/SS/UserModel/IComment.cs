using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000350 RID: 848
	public interface IComment
	{
		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x06002110 RID: 8464
		// (set) Token: 0x06002111 RID: 8465
		bool Visible { get; set; }

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x06002112 RID: 8466
		// (set) Token: 0x06002113 RID: 8467
		int Row { get; set; }

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x06002114 RID: 8468
		// (set) Token: 0x06002115 RID: 8469
		int Column { get; set; }

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06002116 RID: 8470
		// (set) Token: 0x06002117 RID: 8471
		string Author { get; set; }

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06002118 RID: 8472
		// (set) Token: 0x06002119 RID: 8473
		IRichTextString String { get; set; }

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x0600211A RID: 8474
		IClientAnchor ClientAnchor { get; }
	}
}

using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200034D RID: 845
	public interface IClientAnchor
	{
		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x060020CB RID: 8395
		// (set) Token: 0x060020CC RID: 8396
		int Col1 { get; set; }

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x060020CD RID: 8397
		// (set) Token: 0x060020CE RID: 8398
		int Col2 { get; set; }

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x060020CF RID: 8399
		// (set) Token: 0x060020D0 RID: 8400
		int Row1 { get; set; }

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x060020D1 RID: 8401
		// (set) Token: 0x060020D2 RID: 8402
		int Row2 { get; set; }

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x060020D3 RID: 8403
		// (set) Token: 0x060020D4 RID: 8404
		int Dx1 { get; set; }

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x060020D5 RID: 8405
		// (set) Token: 0x060020D6 RID: 8406
		int Dy1 { get; set; }

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x060020D7 RID: 8407
		// (set) Token: 0x060020D8 RID: 8408
		int Dy2 { get; set; }

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x060020D9 RID: 8409
		// (set) Token: 0x060020DA RID: 8410
		int Dx2 { get; set; }

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x060020DB RID: 8411
		// (set) Token: 0x060020DC RID: 8412
		AnchorType AnchorType { get; set; }
	}
}

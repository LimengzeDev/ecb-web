using System;

namespace NPOI.WP.UserModel
{
	// Token: 0x020005A4 RID: 1444
	public interface IParagraph
	{
		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x06003149 RID: 12617
		// (set) Token: 0x0600314A RID: 12618
		int IndentFromRight { get; set; }

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x0600314B RID: 12619
		// (set) Token: 0x0600314C RID: 12620
		int IndentFromLeft { get; set; }

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x0600314D RID: 12621
		// (set) Token: 0x0600314E RID: 12622
		int FirstLineIndent { get; set; }

		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x0600314F RID: 12623
		// (set) Token: 0x06003150 RID: 12624
		int FontAlignment { get; set; }

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x06003151 RID: 12625
		// (set) Token: 0x06003152 RID: 12626
		bool IsWordWrapped { get; set; }
	}
}

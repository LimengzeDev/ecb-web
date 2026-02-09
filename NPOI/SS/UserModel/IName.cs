using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200036D RID: 877
	public interface IName
	{
		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x0600226F RID: 8815
		string SheetName { get; }

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06002270 RID: 8816
		// (set) Token: 0x06002271 RID: 8817
		string NameName { get; set; }

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x06002272 RID: 8818
		// (set) Token: 0x06002273 RID: 8819
		string RefersToFormula { get; set; }

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x06002274 RID: 8820
		bool IsFunctionName { get; }

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x06002275 RID: 8821
		bool IsDeleted { get; }

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x06002276 RID: 8822
		// (set) Token: 0x06002277 RID: 8823
		int SheetIndex { get; set; }

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x06002278 RID: 8824
		// (set) Token: 0x06002279 RID: 8825
		string Comment { get; set; }

		// Token: 0x0600227A RID: 8826
		void SetFunction(bool value);
	}
}

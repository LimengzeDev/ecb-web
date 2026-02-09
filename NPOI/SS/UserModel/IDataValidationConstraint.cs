using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200010B RID: 267
	public interface IDataValidationConstraint
	{
		// Token: 0x0600069F RID: 1695
		int GetValidationType();

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060006A0 RID: 1696
		// (set) Token: 0x060006A1 RID: 1697
		int Operator { get; set; }

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060006A2 RID: 1698
		// (set) Token: 0x060006A3 RID: 1699
		string[] ExplicitListValues { get; set; }

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060006A4 RID: 1700
		// (set) Token: 0x060006A5 RID: 1701
		string Formula1 { get; set; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060006A6 RID: 1702
		// (set) Token: 0x060006A7 RID: 1703
		string Formula2 { get; set; }
	}
}

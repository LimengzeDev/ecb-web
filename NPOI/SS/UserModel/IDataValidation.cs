using System;
using NPOI.SS.Util;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000111 RID: 273
	public interface IDataValidation
	{
		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060006EB RID: 1771
		IDataValidationConstraint ValidationConstraint { get; }

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060006EC RID: 1772
		// (set) Token: 0x060006ED RID: 1773
		int ErrorStyle { get; set; }

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060006EE RID: 1774
		// (set) Token: 0x060006EF RID: 1775
		bool EmptyCellAllowed { get; set; }

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060006F0 RID: 1776
		// (set) Token: 0x060006F1 RID: 1777
		bool SuppressDropDownArrow { get; set; }

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060006F2 RID: 1778
		// (set) Token: 0x060006F3 RID: 1779
		bool ShowPromptBox { get; set; }

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060006F4 RID: 1780
		// (set) Token: 0x060006F5 RID: 1781
		bool ShowErrorBox { get; set; }

		// Token: 0x060006F6 RID: 1782
		void CreatePromptBox(string title, string text);

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060006F7 RID: 1783
		string PromptBoxTitle { get; }

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060006F8 RID: 1784
		string PromptBoxText { get; }

		// Token: 0x060006F9 RID: 1785
		void CreateErrorBox(string title, string text);

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060006FA RID: 1786
		string ErrorBoxTitle { get; }

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060006FB RID: 1787
		string ErrorBoxText { get; }

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060006FC RID: 1788
		CellRangeAddressList Regions { get; }
	}
}

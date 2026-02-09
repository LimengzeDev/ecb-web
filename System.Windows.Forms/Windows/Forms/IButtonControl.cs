using System;

namespace System.Windows.Forms
{
	// Token: 0x02000278 RID: 632
	public interface IButtonControl
	{
		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x06002640 RID: 9792
		// (set) Token: 0x06002641 RID: 9793
		DialogResult DialogResult { get; set; }

		// Token: 0x06002642 RID: 9794
		void NotifyDefault(bool value);

		// Token: 0x06002643 RID: 9795
		void PerformClick();
	}
}

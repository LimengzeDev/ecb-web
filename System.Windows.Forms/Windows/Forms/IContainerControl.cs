using System;

namespace System.Windows.Forms
{
	// Token: 0x0200027A RID: 634
	public interface IContainerControl
	{
		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x06002645 RID: 9797
		// (set) Token: 0x06002646 RID: 9798
		Control ActiveControl { get; set; }

		// Token: 0x06002647 RID: 9799
		bool ActivateControl(Control active);
	}
}

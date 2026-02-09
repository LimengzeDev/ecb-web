using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200051A RID: 1306
	internal sealed class WizardSideBarListControlItemEventArgs : EventArgs
	{
		// Token: 0x17001371 RID: 4977
		// (get) Token: 0x0600423C RID: 16956 RVA: 0x000D8517 File Offset: 0x000D6717
		// (set) Token: 0x0600423D RID: 16957 RVA: 0x000D851F File Offset: 0x000D671F
		public WizardSideBarListControlItem Item { get; private set; }

		// Token: 0x0600423E RID: 16958 RVA: 0x000D8528 File Offset: 0x000D6728
		public WizardSideBarListControlItemEventArgs(WizardSideBarListControlItem item)
		{
			this.Item = item;
		}
	}
}

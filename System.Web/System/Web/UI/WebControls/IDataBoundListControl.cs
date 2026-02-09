using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200043E RID: 1086
	public interface IDataBoundListControl : IDataBoundControl
	{
		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x0600348C RID: 13452
		DataKeyArray DataKeys { get; }

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x0600348D RID: 13453
		DataKey SelectedDataKey { get; }

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x0600348E RID: 13454
		// (set) Token: 0x0600348F RID: 13455
		int SelectedIndex { get; set; }

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x06003490 RID: 13456
		// (set) Token: 0x06003491 RID: 13457
		string[] ClientIDRowSuffix { get; set; }

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x06003492 RID: 13458
		// (set) Token: 0x06003493 RID: 13459
		bool EnablePersistedSelection { get; set; }
	}
}

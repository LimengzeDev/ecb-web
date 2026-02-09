using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200043D RID: 1085
	public interface IDataBoundItemControl : IDataBoundControl
	{
		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x0600348A RID: 13450
		DataKey DataKey { get; }

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x0600348B RID: 13451
		DataBoundControlMode Mode { get; }
	}
}

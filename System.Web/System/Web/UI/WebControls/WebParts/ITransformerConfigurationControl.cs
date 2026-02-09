using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000542 RID: 1346
	public interface ITransformerConfigurationControl
	{
		// Token: 0x1400010E RID: 270
		// (add) Token: 0x060044C6 RID: 17606
		// (remove) Token: 0x060044C7 RID: 17607
		event EventHandler Cancelled;

		// Token: 0x1400010F RID: 271
		// (add) Token: 0x060044C8 RID: 17608
		// (remove) Token: 0x060044C9 RID: 17609
		event EventHandler Succeeded;
	}
}

using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000439 RID: 1081
	public interface IButtonControl
	{
		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x0600346F RID: 13423
		// (set) Token: 0x06003470 RID: 13424
		bool CausesValidation { get; set; }

		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x06003471 RID: 13425
		// (set) Token: 0x06003472 RID: 13426
		string CommandArgument { get; set; }

		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x06003473 RID: 13427
		// (set) Token: 0x06003474 RID: 13428
		string CommandName { get; set; }

		// Token: 0x140000A6 RID: 166
		// (add) Token: 0x06003475 RID: 13429
		// (remove) Token: 0x06003476 RID: 13430
		event EventHandler Click;

		// Token: 0x140000A7 RID: 167
		// (add) Token: 0x06003477 RID: 13431
		// (remove) Token: 0x06003478 RID: 13432
		event CommandEventHandler Command;

		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x06003479 RID: 13433
		// (set) Token: 0x0600347A RID: 13434
		string PostBackUrl { get; set; }

		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x0600347B RID: 13435
		// (set) Token: 0x0600347C RID: 13436
		string Text { get; set; }

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x0600347D RID: 13437
		// (set) Token: 0x0600347E RID: 13438
		string ValidationGroup { get; set; }
	}
}

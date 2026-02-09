using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000022 RID: 34
	internal class InternalDropDownList : DropDownList
	{
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600021E RID: 542 RVA: 0x0000AB6C File Offset: 0x00009B6C
		internal StateBag VS
		{
			get
			{
				return this.ViewState;
			}
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000AB80 File Offset: 0x00009B80
		internal void TrackVS()
		{
			this.TrackViewState();
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000AB94 File Offset: 0x00009B94
		internal object SaveVS()
		{
			return this.SaveViewState();
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000ABA8 File Offset: 0x00009BA8
		internal void LoadVS(object state)
		{
			this.LoadViewState(state);
		}
	}
}

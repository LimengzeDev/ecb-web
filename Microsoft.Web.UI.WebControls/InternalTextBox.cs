using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000020 RID: 32
	internal class InternalTextBox : TextBox
	{
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0000967C File Offset: 0x0000867C
		internal StateBag VS
		{
			get
			{
				return this.ViewState;
			}
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00009690 File Offset: 0x00008690
		internal void TrackVS()
		{
			this.TrackViewState();
		}

		// Token: 0x060001DF RID: 479 RVA: 0x000096A4 File Offset: 0x000086A4
		internal object SaveVS()
		{
			return this.SaveViewState();
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x000096B8 File Offset: 0x000086B8
		internal void LoadVS(object state)
		{
			this.LoadViewState(state);
		}
	}
}

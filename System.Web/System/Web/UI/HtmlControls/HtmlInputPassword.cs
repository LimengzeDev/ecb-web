using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000351 RID: 849
	[DefaultEvent("ServerChange")]
	[ValidationProperty("Value")]
	[SupportsEventValidation]
	public class HtmlInputPassword : HtmlInputText, IPostBackDataHandler
	{
		// Token: 0x0600271E RID: 10014 RVA: 0x0007F857 File Offset: 0x0007DA57
		public HtmlInputPassword() : base("password")
		{
		}

		// Token: 0x0600271F RID: 10015 RVA: 0x0007F864 File Offset: 0x0007DA64
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			this.ViewState.Remove("value");
			base.RenderAttributes(writer);
		}

		// Token: 0x04001DCA RID: 7626
		private static readonly object EventServerChange = new object();
	}
}

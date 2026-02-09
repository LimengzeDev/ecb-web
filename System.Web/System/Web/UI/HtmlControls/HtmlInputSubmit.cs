using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000354 RID: 852
	[DefaultEvent("ServerClick")]
	[SupportsEventValidation]
	public class HtmlInputSubmit : HtmlInputButton, IPostBackEventHandler
	{
		// Token: 0x0600273C RID: 10044 RVA: 0x0007FB59 File Offset: 0x0007DD59
		public HtmlInputSubmit() : base("submit")
		{
		}

		// Token: 0x0600273D RID: 10045 RVA: 0x0007FB1C File Offset: 0x0007DD1C
		public HtmlInputSubmit(string type) : base(type)
		{
		}

		// Token: 0x0600273E RID: 10046 RVA: 0x0007FB66 File Offset: 0x0007DD66
		internal override void RenderAttributesInternal(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				Util.WriteOnClickAttribute(writer, this, true, false, this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0, this.ValidationGroup);
			}
		}
	}
}

using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200058B RID: 1419
	internal sealed class WebPartConnectionsDisconnectVerb : WebPartActionVerb
	{
		// Token: 0x17001531 RID: 5425
		// (get) Token: 0x060047D1 RID: 18385 RVA: 0x000EC6A4 File Offset: 0x000EA8A4
		// (set) Token: 0x060047D2 RID: 18386 RVA: 0x000EA71A File Offset: 0x000E891A
		[WebSysDefaultValue("WebPartConnectionsDisconnectVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartConnectionsDisconnectVerb_Description");
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x17001532 RID: 5426
		// (get) Token: 0x060047D3 RID: 18387 RVA: 0x000EC6D8 File Offset: 0x000EA8D8
		// (set) Token: 0x060047D4 RID: 18388 RVA: 0x000EA762 File Offset: 0x000E8962
		[WebSysDefaultValue("WebPartConnectionsDisconnectVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartConnectionsDisconnectVerb_Text");
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}
	}
}

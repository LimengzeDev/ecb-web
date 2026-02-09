using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000589 RID: 1417
	internal sealed class WebPartConnectionsConfigureVerb : WebPartActionVerb
	{
		// Token: 0x1700152D RID: 5421
		// (get) Token: 0x060047C7 RID: 18375 RVA: 0x000EC5D4 File Offset: 0x000EA7D4
		// (set) Token: 0x060047C8 RID: 18376 RVA: 0x000EA71A File Offset: 0x000E891A
		[WebSysDefaultValue("WebPartConnectionsConfigureVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartConnectionsConfigureVerb_Description");
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x1700152E RID: 5422
		// (get) Token: 0x060047C9 RID: 18377 RVA: 0x000EC608 File Offset: 0x000EA808
		// (set) Token: 0x060047CA RID: 18378 RVA: 0x000EA762 File Offset: 0x000E8962
		[WebSysDefaultValue("WebPartConnectionsConfigureVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartConnectionsConfigureVerb_Text");
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}
	}
}

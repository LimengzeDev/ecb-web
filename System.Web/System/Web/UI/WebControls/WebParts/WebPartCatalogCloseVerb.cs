using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200057F RID: 1407
	internal sealed class WebPartCatalogCloseVerb : WebPartActionVerb
	{
		// Token: 0x17001506 RID: 5382
		// (get) Token: 0x06004750 RID: 18256 RVA: 0x000EA780 File Offset: 0x000E8980
		// (set) Token: 0x06004751 RID: 18257 RVA: 0x000EA71A File Offset: 0x000E891A
		[WebSysDefaultValue("WebPartCatalogCloseVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartCatalogCloseVerb_Description");
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x17001507 RID: 5383
		// (get) Token: 0x06004752 RID: 18258 RVA: 0x000EA7B4 File Offset: 0x000E89B4
		// (set) Token: 0x06004753 RID: 18259 RVA: 0x000EA762 File Offset: 0x000E8962
		[WebSysDefaultValue("WebPartCatalogCloseVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartCatalogCloseVerb_Text");
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}
	}
}

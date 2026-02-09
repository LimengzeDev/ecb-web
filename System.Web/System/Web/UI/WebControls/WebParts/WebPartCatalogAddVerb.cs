using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200057E RID: 1406
	internal sealed class WebPartCatalogAddVerb : WebPartActionVerb
	{
		// Token: 0x17001504 RID: 5380
		// (get) Token: 0x0600474B RID: 18251 RVA: 0x000EA6E8 File Offset: 0x000E88E8
		// (set) Token: 0x0600474C RID: 18252 RVA: 0x000EA71A File Offset: 0x000E891A
		[WebSysDefaultValue("WebPartCatalogAddVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartCatalogAddVerb_Description");
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x17001505 RID: 5381
		// (get) Token: 0x0600474D RID: 18253 RVA: 0x000EA730 File Offset: 0x000E8930
		// (set) Token: 0x0600474E RID: 18254 RVA: 0x000EA762 File Offset: 0x000E8962
		[WebSysDefaultValue("WebPartCatalogAddVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartCatalogAddVerb_Text");
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}
	}
}

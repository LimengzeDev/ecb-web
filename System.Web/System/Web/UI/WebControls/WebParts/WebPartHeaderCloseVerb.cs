using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005A0 RID: 1440
	internal sealed class WebPartHeaderCloseVerb : WebPartActionVerb
	{
		// Token: 0x17001560 RID: 5472
		// (get) Token: 0x06004847 RID: 18503 RVA: 0x000ED040 File Offset: 0x000EB240
		// (set) Token: 0x06004848 RID: 18504 RVA: 0x000EA71A File Offset: 0x000E891A
		[WebSysDefaultValue("WebPartHeaderCloseVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartHeaderCloseVerb_Description");
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x17001561 RID: 5473
		// (get) Token: 0x06004849 RID: 18505 RVA: 0x000ED074 File Offset: 0x000EB274
		// (set) Token: 0x0600484A RID: 18506 RVA: 0x000EA762 File Offset: 0x000E8962
		[WebSysDefaultValue("WebPartHeaderCloseVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartHeaderCloseVerb_Text");
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}
	}
}

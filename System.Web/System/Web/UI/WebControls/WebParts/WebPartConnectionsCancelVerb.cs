using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000587 RID: 1415
	internal sealed class WebPartConnectionsCancelVerb : WebPartActionVerb
	{
		// Token: 0x17001529 RID: 5417
		// (get) Token: 0x060047BD RID: 18365 RVA: 0x000EC504 File Offset: 0x000EA704
		// (set) Token: 0x060047BE RID: 18366 RVA: 0x000EA71A File Offset: 0x000E891A
		[WebSysDefaultValue("WebPartConnectionsCancelVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartConnectionsCancelVerb_Description");
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x1700152A RID: 5418
		// (get) Token: 0x060047BF RID: 18367 RVA: 0x000EC538 File Offset: 0x000EA738
		// (set) Token: 0x060047C0 RID: 18368 RVA: 0x000EA762 File Offset: 0x000E8962
		[WebSysDefaultValue("WebPartConnectionsCancelVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartConnectionsCancelVerb_Text");
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}
	}
}

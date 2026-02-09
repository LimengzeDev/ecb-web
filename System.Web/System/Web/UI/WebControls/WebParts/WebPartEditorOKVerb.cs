using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200059A RID: 1434
	internal sealed class WebPartEditorOKVerb : WebPartActionVerb
	{
		// Token: 0x17001555 RID: 5461
		// (get) Token: 0x0600482E RID: 18478 RVA: 0x000ECE80 File Offset: 0x000EB080
		// (set) Token: 0x0600482F RID: 18479 RVA: 0x000EA71A File Offset: 0x000E891A
		[WebSysDefaultValue("WebPartEditorOKVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartEditorOKVerb_Description");
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x17001556 RID: 5462
		// (get) Token: 0x06004830 RID: 18480 RVA: 0x000ECEB4 File Offset: 0x000EB0B4
		// (set) Token: 0x06004831 RID: 18481 RVA: 0x000EA762 File Offset: 0x000E8962
		[WebSysDefaultValue("WebPartEditorOKVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartEditorOKVerb_Text");
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}
	}
}

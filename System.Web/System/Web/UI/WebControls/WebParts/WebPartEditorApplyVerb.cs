using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000598 RID: 1432
	internal sealed class WebPartEditorApplyVerb : WebPartActionVerb
	{
		// Token: 0x17001551 RID: 5457
		// (get) Token: 0x06004824 RID: 18468 RVA: 0x000ECDB0 File Offset: 0x000EAFB0
		// (set) Token: 0x06004825 RID: 18469 RVA: 0x000EA71A File Offset: 0x000E891A
		[WebSysDefaultValue("WebPartEditorApplyVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartEditorApplyVerb_Description");
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x17001552 RID: 5458
		// (get) Token: 0x06004826 RID: 18470 RVA: 0x000ECDE4 File Offset: 0x000EAFE4
		// (set) Token: 0x06004827 RID: 18471 RVA: 0x000EA762 File Offset: 0x000E8962
		[WebSysDefaultValue("WebPartEditorApplyVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartEditorApplyVerb_Text");
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}
	}
}

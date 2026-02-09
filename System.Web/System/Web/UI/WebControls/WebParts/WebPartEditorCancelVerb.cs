using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000599 RID: 1433
	internal sealed class WebPartEditorCancelVerb : WebPartActionVerb
	{
		// Token: 0x17001553 RID: 5459
		// (get) Token: 0x06004829 RID: 18473 RVA: 0x000ECE18 File Offset: 0x000EB018
		// (set) Token: 0x0600482A RID: 18474 RVA: 0x000EA71A File Offset: 0x000E891A
		[WebSysDefaultValue("WebPartEditorCancelVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartEditorCancelVerb_Description");
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x17001554 RID: 5460
		// (get) Token: 0x0600482B RID: 18475 RVA: 0x000ECE4C File Offset: 0x000EB04C
		// (set) Token: 0x0600482C RID: 18476 RVA: 0x000EA762 File Offset: 0x000E8962
		[WebSysDefaultValue("WebPartEditorCancelVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartEditorCancelVerb_Text");
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}
	}
}

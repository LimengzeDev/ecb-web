using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000588 RID: 1416
	internal sealed class WebPartConnectionsCloseVerb : WebPartActionVerb
	{
		// Token: 0x1700152B RID: 5419
		// (get) Token: 0x060047C2 RID: 18370 RVA: 0x000EC56C File Offset: 0x000EA76C
		// (set) Token: 0x060047C3 RID: 18371 RVA: 0x000EA71A File Offset: 0x000E891A
		[WebSysDefaultValue("WebPartConnectionsCloseVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartConnectionsCloseVerb_Description");
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x1700152C RID: 5420
		// (get) Token: 0x060047C4 RID: 18372 RVA: 0x000EC5A0 File Offset: 0x000EA7A0
		// (set) Token: 0x060047C5 RID: 18373 RVA: 0x000EA762 File Offset: 0x000E8962
		[WebSysDefaultValue("WebPartConnectionsCloseVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartConnectionsCloseVerb_Text");
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}
	}
}

using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200058A RID: 1418
	internal sealed class WebPartConnectionsConnectVerb : WebPartActionVerb
	{
		// Token: 0x1700152F RID: 5423
		// (get) Token: 0x060047CC RID: 18380 RVA: 0x000EC63C File Offset: 0x000EA83C
		// (set) Token: 0x060047CD RID: 18381 RVA: 0x000EA71A File Offset: 0x000E891A
		[WebSysDefaultValue("WebPartConnectionsConnectVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartConnectionsConnectVerb_Description");
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x17001530 RID: 5424
		// (get) Token: 0x060047CE RID: 18382 RVA: 0x000EC670 File Offset: 0x000EA870
		// (set) Token: 0x060047CF RID: 18383 RVA: 0x000EA762 File Offset: 0x000E8962
		[WebSysDefaultValue("WebPartConnectionsConnectVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartConnectionsConnectVerb_Text");
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}
	}
}

using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005A2 RID: 1442
	internal sealed class WebPartHelpVerb : WebPartActionVerb
	{
		// Token: 0x17001562 RID: 5474
		// (get) Token: 0x0600484C RID: 18508 RVA: 0x000ED0A6 File Offset: 0x000EB2A6
		private string DefaultDescription
		{
			get
			{
				if (this._defaultDescription == null)
				{
					this._defaultDescription = SR.GetString("WebPartHelpVerb_Description");
				}
				return this._defaultDescription;
			}
		}

		// Token: 0x17001563 RID: 5475
		// (get) Token: 0x0600484D RID: 18509 RVA: 0x000ED0C6 File Offset: 0x000EB2C6
		private string DefaultText
		{
			get
			{
				if (this._defaultText == null)
				{
					this._defaultText = SR.GetString("WebPartHelpVerb_Text");
				}
				return this._defaultText;
			}
		}

		// Token: 0x17001564 RID: 5476
		// (get) Token: 0x0600484E RID: 18510 RVA: 0x000ED0E8 File Offset: 0x000EB2E8
		// (set) Token: 0x0600484F RID: 18511 RVA: 0x000EA71A File Offset: 0x000E891A
		[WebSysDefaultValue("WebPartHelpVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return this.DefaultDescription;
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x17001565 RID: 5477
		// (get) Token: 0x06004850 RID: 18512 RVA: 0x000ED118 File Offset: 0x000EB318
		// (set) Token: 0x06004851 RID: 18513 RVA: 0x000EA762 File Offset: 0x000E8962
		[WebSysDefaultValue("WebPartHelpVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return this.DefaultText;
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}

		// Token: 0x0400272C RID: 10028
		private string _defaultDescription;

		// Token: 0x0400272D RID: 10029
		private string _defaultText;
	}
}

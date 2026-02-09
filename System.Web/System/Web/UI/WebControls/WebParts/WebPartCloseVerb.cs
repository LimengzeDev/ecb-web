using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000581 RID: 1409
	internal sealed class WebPartCloseVerb : WebPartActionVerb
	{
		// Token: 0x1700150C RID: 5388
		// (get) Token: 0x06004771 RID: 18289 RVA: 0x000EBA21 File Offset: 0x000E9C21
		private string DefaultDescription
		{
			get
			{
				if (this._defaultDescription == null)
				{
					this._defaultDescription = SR.GetString("WebPartCloseVerb_Description");
				}
				return this._defaultDescription;
			}
		}

		// Token: 0x1700150D RID: 5389
		// (get) Token: 0x06004772 RID: 18290 RVA: 0x000EBA41 File Offset: 0x000E9C41
		private string DefaultText
		{
			get
			{
				if (this._defaultText == null)
				{
					this._defaultText = SR.GetString("WebPartCloseVerb_Text");
				}
				return this._defaultText;
			}
		}

		// Token: 0x1700150E RID: 5390
		// (get) Token: 0x06004773 RID: 18291 RVA: 0x000EBA64 File Offset: 0x000E9C64
		// (set) Token: 0x06004774 RID: 18292 RVA: 0x000EA71A File Offset: 0x000E891A
		[WebSysDefaultValue("WebPartCloseVerb_Description")]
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

		// Token: 0x1700150F RID: 5391
		// (get) Token: 0x06004775 RID: 18293 RVA: 0x000EBA94 File Offset: 0x000E9C94
		// (set) Token: 0x06004776 RID: 18294 RVA: 0x000EA762 File Offset: 0x000E8962
		[WebSysDefaultValue("WebPartCloseVerb_Text")]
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

		// Token: 0x040026F6 RID: 9974
		private string _defaultDescription;

		// Token: 0x040026F7 RID: 9975
		private string _defaultText;
	}
}
